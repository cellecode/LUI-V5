import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Dialogo } from './dialogo';
import { Icone } from '../../icones';

const EXTENSOES: Record<string, string> = {
  'image/jpeg': 'jpg',
  'image/png': 'png',
  'image/webp': 'webp',
  'image/gif': 'gif',
  'image/svg+xml': 'svg',
  'application/pdf': 'pdf',
};

/** Converte uma data URL em Blob (para abrir em outra aba e baixar com segurança). */
function blobDe(dataUrl: string): Blob | null {
  const m = /^data:([^;,]+)?(;base64)?,(.*)$/s.exec(dataUrl);
  if (!m) return null;
  const tipo = m[1] || 'application/octet-stream';
  try {
    if (!m[2]) return new Blob([decodeURIComponent(m[3])], { type: tipo });
    const bin = atob(m[3]);
    const bytes = new Uint8Array(bin.length);
    for (let i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
    return new Blob([bytes], { type: tipo });
  } catch {
    return null;
  }
}

function tamanhoLegivel(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
  return `${(bytes / 1024 / 1024).toFixed(1).replace('.', ',')} MB`;
}

/**
 * Regra de upload: todo arquivo enviado aparece logo abaixo do campo de envio, com prévia
 * (imagem ou PDF) e botão para baixar — a dupla verificação de que o anexo foi mesmo salvo.
 */
@Component({
  selector: 'lui-anexo',
  imports: [Dialogo, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'block w-full' },
  template: `
    @if (src()) {
      <div
        class="mt-3 w-full rounded-xl border border-neon/30 bg-neon/5 p-3 text-left"
        role="group"
        [attr.aria-label]="titulo() + ': ' + nomeArquivo()"
      >
        <p
          class="flex items-center gap-1.5 text-[11px] font-black uppercase tracking-wider text-neon"
        >
          <lui-icone nome="CheckCircle" [tamanho]="14" /> {{ titulo() }}
        </p>

        <div class="mt-2 flex items-center gap-3">
          @if (ehImagem()) {
            <button
              type="button"
              class="shrink-0 overflow-hidden rounded-lg border border-neon/30 bg-white/5"
              title="Ver em tamanho real"
              (click)="vendo.set(true)"
            >
              <img
                [src]="src()"
                [alt]="'Prévia de ' + nomeArquivo()"
                class="size-16 object-cover"
              />
            </button>
          } @else {
            <span
              class="grid size-16 shrink-0 place-items-center rounded-lg border border-neon/30 bg-white/5 text-neon"
            >
              <lui-icone nome="FileText" [tamanho]="26" />
            </span>
          }

          <span class="min-w-0 flex-1">
            <span class="block truncate text-sm font-black text-white">{{ nomeArquivo() }}</span>
            <span class="block text-xs font-bold text-white/60">{{ detalhe() }}</span>
          </span>

          <span class="flex shrink-0 flex-col gap-1.5 sm:flex-row">
            <button
              type="button"
              class="inline-flex min-h-9 items-center justify-center gap-1.5 rounded-lg border border-white/15 px-3 text-xs font-extrabold text-white/70 transition-colors hover:border-neon/50 hover:text-neon"
              (click)="vendo.set(true)"
            >
              <lui-icone nome="Eye" [tamanho]="15" /> Ver
            </button>
            <a
              [href]="url() ?? src()"
              [attr.download]="nomeArquivo()"
              class="inline-flex min-h-9 items-center justify-center gap-1.5 rounded-lg border border-neon/40 bg-neon/10 px-3 text-xs font-extrabold text-neon transition-colors hover:bg-neon/20"
            >
              <lui-icone nome="Download" [tamanho]="15" /> Baixar
            </a>
          </span>
        </div>

        @if (ehPdf() && pdfSeguro(); as pdf) {
          <iframe
            [src]="pdf"
            [title]="'Prévia de ' + nomeArquivo()"
            class="mt-3 h-64 w-full rounded-lg border border-neon/20 bg-white"
          ></iframe>
        }
      </div>

      <!-- "Ver": o arquivo abre aqui mesmo, em um pop-up, sem sair da página. -->
      <lui-dialogo
        [aberto]="vendo()"
        [titulo]="nomeArquivo()"
        [largo]="true"
        (fechar)="vendo.set(false)"
      >
        @if (vendo()) {
          @if (ehImagem()) {
            <img
              [src]="src()"
              [alt]="nomeArquivo()"
              class="mx-auto max-h-[65dvh] w-auto max-w-full rounded-lg object-contain"
            />
          } @else if (ehPdf() && pdfSeguro(); as pdf) {
            <iframe
              [src]="pdf"
              [title]="nomeArquivo()"
              class="h-[65dvh] w-full rounded-lg border border-neon/20 bg-white"
            ></iframe>
          } @else {
            <p class="text-sm font-bold text-white/70">
              Não é possível mostrar este tipo de arquivo aqui. Use "Baixar" para abri-lo.
            </p>
          }
          <div class="mt-4 flex flex-wrap items-center justify-between gap-3">
            <span class="text-xs font-bold text-white/60">{{ detalhe() }}</span>
            <a
              [href]="url() ?? src()"
              [attr.download]="nomeArquivo()"
              class="btn btn-primario btn-sm"
            >
              <lui-icone nome="Download" [tamanho]="16" /> Baixar
            </a>
          </div>
        }
      </lui-dialogo>
    }
  `,
})
export class Anexo {
  private readonly sanitizer = inject(DomSanitizer);

  /** O arquivo anexado, como data URL (`data:image/...` ou `data:application/pdf`). */
  readonly src = input<string | null | undefined>(null);
  /** Nome para exibir e para o arquivo baixado (a extensão é completada se faltar). */
  readonly nome = input('arquivo');
  readonly titulo = input('Arquivo anexado');

  protected readonly tipo = computed(
    () => /^data:([^;,]+)/.exec(this.src() ?? '')?.[1] ?? 'application/octet-stream',
  );
  protected readonly ehImagem = computed(() => this.tipo().startsWith('image/'));
  protected readonly ehPdf = computed(() => this.tipo() === 'application/pdf');

  protected readonly nomeArquivo = computed(() => {
    const nome = this.nome().trim() || 'arquivo';
    const ext = EXTENSOES[this.tipo()];
    return ext && !/\.[a-z0-9]{2,4}$/i.test(nome) ? `${nome}.${ext}` : nome;
  });

  private readonly blob = computed(() => {
    const s = this.src();
    return s ? blobDe(s) : null;
  });

  protected readonly detalhe = computed(() => {
    const b = this.blob();
    const rotulo = this.ehPdf() ? 'PDF' : this.ehImagem() ? 'Imagem' : 'Arquivo';
    return b ? `${rotulo} · ${tamanhoLegivel(b.size)}` : rotulo;
  });

  /** Pop-up de visualização aberto. */
  protected readonly vendo = signal(false);

  /** URL temporária do arquivo (para baixar e para mostrar o PDF). */
  protected readonly url = signal<string | null>(null);
  protected readonly pdfSeguro = signal<SafeResourceUrl | null>(null);

  constructor() {
    effect((aoLimpar) => {
      const b = this.blob();
      if (!b) {
        this.url.set(null);
        this.pdfSeguro.set(null);
        return;
      }
      const u = URL.createObjectURL(b);
      this.url.set(u);
      // Só confiamos em URLs blob: criadas aqui mesmo, a partir do próprio arquivo anexado.
      this.pdfSeguro.set(this.ehPdf() ? this.sanitizer.bypassSecurityTrustResourceUrl(u) : null);
      aoLimpar(() => URL.revokeObjectURL(u));
    });
  }
}

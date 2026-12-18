import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { ICONES, NomeIcone, ehNomeIcone } from './catalogo';

type NoIcone = [string, Record<string, string | number | undefined>][];

/**
 * Único componente de ícone do app. Desenha o ícone do catálogo em SVG inline.
 * A cor vem do texto em volta (currentColor) ou do input `cor`.
 *
 * <lui-icone nome="Truck" />
 * <lui-icone nome="Trophy" [tamanho]="24" cor="#f0c020" preenchido brilho />
 */
@Component({
  selector: 'lui-icone',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'inline-flex shrink-0',
    'aria-hidden': 'true',
    '[style.color]': 'cor() || null',
    '[style.filter]': "brilho() ? 'drop-shadow(0 0 4px currentColor)' : null",
  },
  template: `<svg
    xmlns="http://www.w3.org/2000/svg"
    [attr.width]="tamanho()"
    [attr.height]="tamanho()"
    viewBox="0 0 24 24"
    [attr.fill]="preenchido() ? 'currentColor' : 'none'"
    stroke="currentColor"
    [attr.stroke-width]="espessura()"
    stroke-linecap="round"
    stroke-linejoin="round"
    [innerHTML]="conteudo()"
  ></svg>`,
})
export class Icone {
  private readonly sanitizer = inject(DomSanitizer);
  /** Nome do catálogo. Aceita texto (ex.: vindo da API); nome desconhecido não desenha nada. */
  readonly nome = input.required<NomeIcone | string>();
  readonly tamanho = input(20);
  readonly espessura = input(2);
  readonly preenchido = input(false, { transform: booleano });
  /** Cor do ícone; sem ela, usa a cor do texto. */
  readonly cor = input<string | null>(null);
  /** Brilho neon em volta do ícone. */
  readonly brilho = input(false, { transform: booleano });

  protected readonly conteudo = computed<SafeHtml>(() => {
    const nome = this.nome();
    const no = (ehNomeIcone(nome) ? ICONES[nome] : []) as unknown as NoIcone;
    const html = no
      .map(([tag, attrs]) => {
        const a = Object.entries(attrs)
          .filter(([, v]) => v !== undefined)
          .map(([k, v]) => `${k}="${String(v)}"`)
          .join(' ');
        return `<${tag} ${a}/>`;
      })
      .join('');
    // Conteúdo vem apenas do catálogo (constante), nunca de entrada do usuário.
    return this.sanitizer.bypassSecurityTrustHtml(html);
  });
}

/** Permite escrever só `preenchido` / `brilho` no template. */
function booleano(v: boolean | string | null | undefined): boolean {
  return v === '' || v === true || v === 'true';
}

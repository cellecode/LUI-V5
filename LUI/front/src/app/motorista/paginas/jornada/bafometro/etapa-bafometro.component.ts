import { Icone } from '../../../../icones';
import {
  Component,
  ElementRef,
  EventEmitter,
  Input,
  Output,
  ViewChild,
  inject,
  signal,
} from '@angular/core';
import { ToastService } from '../../../../core/ui/toast.service';
import { Anexo } from '../../../../shared/ui/anexo';
import { redimensionar } from '../../../../shared/util/imagem';

/** PDF guardado como está; acima disso não cabe com folga no armazenamento do aparelho. */
const PDF_MAX_BYTES = 2 * 1024 * 1024;

function lerComoDataUrl(arquivo: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const leitor = new FileReader();
    leitor.onload = () => resolve(String(leitor.result));
    leitor.onerror = () => reject(new Error('leitura'));
    leitor.readAsDataURL(arquivo);
  });
}

@Component({
  selector: 'app-step-bafometro',
  standalone: true,
  imports: [Icone, Anexo],
  templateUrl: './etapa-bafometro.component.html',
  styleUrl: './etapa-bafometro.component.scss',
})
export class EtapaBafometro {
  private readonly toast = inject(ToastService);

  @Input() bafometroNome: string | null = null;
  /** O comprovante anexado (data URL), mostrado abaixo para conferir e baixar. */
  @Input() bafometroArquivo: string | null = null;
  @Output() bafometroChange = new EventEmitter<{ nome: string; arquivo: string }>();

  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

  protected readonly anexando = signal(false);

  async onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    input.value = '';
    if (!file) return;

    const ehPdf = file.type === 'application/pdf' || /\.pdf$/i.test(file.name);
    if (!ehPdf && !file.type.startsWith('image/')) {
      this.toast.erro('Envie uma foto ou um PDF do comprovante.');
      return;
    }
    if (ehPdf && file.size > PDF_MAX_BYTES) {
      this.toast.erro('O PDF deve ter no máximo 2 MB. Se preferir, envie uma foto do comprovante.');
      return;
    }

    this.anexando.set(true);
    try {
      const arquivo = ehPdf ? await lerComoDataUrl(file) : await redimensionar(file, 1600, 0.85);
      // A foto é convertida para JPEG ao ser reduzida: o nome acompanha o formato baixado.
      const nome = ehPdf ? file.name : file.name.replace(/\.[^.]+$/, '') + '.jpg';
      this.bafometroChange.emit({ nome, arquivo });
    } catch {
      this.toast.erro('Não foi possível ler o arquivo. Tente outro.');
    } finally {
      this.anexando.set(false);
    }
  }

  triggerFileInput() {
    this.fileInput.nativeElement.click();
  }
}

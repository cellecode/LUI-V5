import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { EmpresaService, formatarCnpj } from '../../core/data/empresa.service';
import { FotoViagem, RespostaChecklist, Viagem } from '../../core/models';
import { inconformidadesDaViagem } from './inconformidades';
import { Dialogo } from '../ui/dialogo';
import { Icone } from '../../icones';
import { ehAnexoPdf, nomeParaBaixar } from './anexos';

interface OpcaoResposta {
  valor: RespostaChecklist;
  rotulo: string;
  icone: string;
  cor: string;
}

/**
 * Documento da viagem: todas as respostas do checklist (com a opção marcada)
 * e todas as fotos anexadas pelo motorista. Pode ser impresso ou salvo em PDF.
 */
@Component({
  selector: 'lui-documento-checklist',
  imports: [DatePipe, Dialogo, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './documento-checklist.html',
})
export class DocumentoChecklist {
  readonly viagem = input.required<Viagem>();

  /** Dados da empresa no cabeçalho (definidos pelo administrador). */
  protected readonly empresa = inject(EmpresaService).dados;
  protected readonly formatarCnpj = formatarCnpj;

  constructor() {
    void inject(EmpresaService).carregar(true);
  }

  protected readonly opcoes: OpcaoResposta[] = [
    { valor: 'conforme', rotulo: 'Conforme', icone: 'Check', cor: '#047857' },
    { valor: 'nao-conforme', rotulo: 'Não conforme', icone: 'X', cor: '#dc2626' },
    { valor: 'nao-se-aplica', rotulo: 'Não se aplica', icone: 'Minus', cor: '#64748b' },
  ];

  protected readonly totais = computed(() => {
    const itens = this.viagem().checklist.flatMap((s) => s.itens);
    return {
      total: itens.length,
      conforme: itens.filter((i) => i.resposta === 'conforme').length,
      naoConforme: itens.filter((i) => i.resposta === 'nao-conforme').length,
      naoSeAplica: itens.filter((i) => i.resposta === 'nao-se-aplica').length,
    };
  });

  /** Itens "Não conforme" separados em ida (saída) e volta (retorno), com a explicação. */
  protected readonly inconformidades = computed(() => inconformidadesDaViagem(this.viagem()));

  /** Índice da foto aberta em tamanho grande. */
  protected readonly ehPdf = ehAnexoPdf;
  protected readonly nomeParaBaixar = nomeParaBaixar;
  protected readonly fotoAberta = signal<number | null>(null);
  protected readonly foto = computed<FotoViagem | null>(() => {
    const i = this.fotoAberta();
    return i === null ? null : (this.viagem().fotos[i] ?? null);
  });

  protected navegarFoto(passo: number): void {
    const i = this.fotoAberta();
    const total = this.viagem().fotos.length;
    if (i === null || total === 0) return;
    this.fotoAberta.set((i + passo + total) % total);
  }

  protected teclaFoto(evento: KeyboardEvent): void {
    if (evento.key === 'ArrowRight') this.navegarFoto(1);
    if (evento.key === 'ArrowLeft') this.navegarFoto(-1);
  }

  protected imprimir(): void {
    window.print();
  }
}

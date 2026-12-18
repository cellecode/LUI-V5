import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmpresaService } from '../../../core/data/empresa.service';
import { RequerimentosService } from '../../../core/data/requerimentos.service';
import { ToastService } from '../../../core/ui/toast.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';
import {
  baixarRequerimentoPdf,
  numeroRequerimento,
  requerimentoDaViagem,
} from '../../../shared/viagem/requerimento';

/** Documento do requerimento na tela, igual ao PDF. */
@Component({
  selector: 'lui-requerimento-detalhe',
  imports: [RouterLink, DatePipe, CabecalhoPagina, EstadoErro, EstadoVazio, Esqueleto, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './requerimento-detalhe.html',
})
export class RequerimentoDetalhe {
  protected readonly servico = inject(RequerimentosService);
  private readonly empresa = inject(EmpresaService);
  private readonly toast = inject(ToastService);

  readonly id = input.required<string>();

  protected readonly baixando = signal(false);
  protected readonly numero = numeroRequerimento;
  protected readonly dadosEmpresa = this.empresa.dados;

  protected readonly requerimento = computed(() => {
    const v = this.servico.itens().find((x) => x.id === this.id());
    return v ? requerimentoDaViagem(v) : null;
  });

  constructor() {
    this.servico.carregar();
    void this.empresa.carregar();
  }

  protected async baixar(): Promise<void> {
    const r = this.requerimento();
    if (!r) return;
    this.baixando.set(true);
    try {
      await baixarRequerimentoPdf(r.viagem, await this.empresa.carregar(true));
    } catch {
      this.toast.erro('Não foi possível gerar o PDF do requerimento.');
    } finally {
      this.baixando.set(false);
    }
  }
}

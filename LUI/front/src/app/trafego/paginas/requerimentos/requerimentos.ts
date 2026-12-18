import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmpresaService } from '../../../core/data/empresa.service';
import { RequerimentosService } from '../../../core/data/requerimentos.service';
import { Viagem } from '../../../core/models';
import { ToastService } from '../../../core/ui/toast.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';
import { normalizar } from '../../../shared/util/datas';
import {
  Requerimento,
  baixarRequerimentoPdf,
  numeroRequerimento,
  requerimentoDaViagem,
} from '../../../shared/viagem/requerimento';

@Component({
  selector: 'lui-requerimentos',
  imports: [RouterLink, DatePipe, CabecalhoPagina, EstadoErro, EstadoVazio, Esqueleto, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './requerimentos.html',
})
export class Requerimentos {
  protected readonly servico = inject(RequerimentosService);
  private readonly empresa = inject(EmpresaService);
  private readonly toast = inject(ToastService);

  protected readonly busca = signal('');
  protected readonly baixandoId = signal<string | null>(null);
  protected readonly numero = numeroRequerimento;

  protected readonly requerimentos = computed(() =>
    this.servico.itens().map((v) => requerimentoDaViagem(v)),
  );

  protected readonly filtrados = computed(() => {
    const termo = normalizar(this.busca());
    if (!termo) return this.requerimentos();
    return this.requerimentos().filter((r) => normalizar(this.textoBusca(r)).includes(termo));
  });

  constructor() {
    this.servico.carregar();
  }

  private textoBusca(r: Requerimento): string {
    const v = r.viagem;
    const d = new Date(v.fim);
    const data = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
    return [
      numeroRequerimento(v),
      data,
      v.placa,
      v.tipoVeiculo,
      v.motorista,
      v.matriculaMotorista ?? '',
      v.rota,
      r.tipos.join(' '),
      r.descricao,
      r.itens.map((i) => i.pergunta).join(' '),
    ].join(' ');
  }

  protected async baixar(v: Viagem): Promise<void> {
    this.baixandoId.set(v.id);
    try {
      await baixarRequerimentoPdf(v, await this.empresa.carregar(true));
    } catch {
      this.toast.erro('Não foi possível gerar o PDF do requerimento.');
    } finally {
      this.baixandoId.set(null);
    }
  }
}

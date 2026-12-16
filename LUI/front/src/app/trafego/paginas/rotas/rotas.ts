import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { RotasService } from '../../../core/data/rotas.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../shared/ui/icone';
import { normalizar } from '../../../shared/util/datas';

/** Lista de rotas de coleta (rota /rotas). */
@Component({
  selector: 'lui-rotas',
  imports: [RouterLink, DatePipe, CabecalhoPagina, EstadoErro, EstadoVazio, Esqueleto, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './rotas.html',
})
export class Rotas {
  protected readonly rotas = inject(RotasService);
  protected readonly busca = signal('');

  protected readonly filtradas = computed(() => {
    const termo = normalizar(this.busca());
    return this.rotas
      .itens()
      .filter(
        (r) =>
          !termo ||
          normalizar(`${r.nome} ${r.setor} ${r.pontos.map((p) => `${p.nome} ${p.endereco}`).join(' ')}`).includes(
            termo,
          ),
      );
  });

  constructor() {
    this.rotas.carregar();
  }
}

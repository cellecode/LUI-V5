import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { COR_MEDALHA, REGRAS_PONTOS, faixaTop, nomeDoMes } from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { PosicaoRanking, SetorRanking } from '../../../core/models';
import { Avatar } from '../../../shared/ui/avatar';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../icones';

/**
 * "Destaques do mês": os dois rankings (motoristas e tráfego) lado a lado, no mesmo visual
 * do ranking que os funcionários veem.
 */
@Component({
  selector: 'lui-destaques',
  imports: [Avatar, CabecalhoPagina, EstadoErro, EstadoVazio, Esqueleto, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './destaques.html',
})
export class Destaques {
  protected readonly ranking = inject(RankingService);

  protected readonly setores: { id: SetorRanking; titulo: string; vazio: string }[] = [
    {
      id: 'motoristas',
      titulo: 'Motoristas',
      vazio: 'Os motoristas aparecem aqui depois do primeiro acesso.',
    },
    {
      id: 'trafego',
      titulo: 'Tráfego',
      vazio: 'Os agentes aparecem aqui depois do primeiro acesso.',
    },
  ];
  protected readonly regras = REGRAS_PONTOS;
  protected readonly mes = computed(() =>
    nomeDoMes(
      this.ranking.rankings().motoristas?.mes ?? this.ranking.rankings().trafego?.mes ?? '',
    ),
  );

  protected readonly carregando = computed(() =>
    this.setores.some((s) => this.ranking.estado()[s.id] === 'carregando'),
  );

  constructor() {
    this.atualizar();
  }

  protected atualizar(): void {
    for (const s of this.setores) this.ranking.carregar(s.id);
  }

  protected faixa(p: PosicaoRanking) {
    return faixaTop(p.posicao, p.pontos);
  }

  protected cor(p: PosicaoRanking): string {
    const f = this.faixa(p);
    return f?.medalha ? COR_MEDALHA[f.medalha] : 'var(--tm-info-2)';
  }
}

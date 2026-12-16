import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import {
  COR_MEDALHA,
  REGRAS_PONTOS,
  faixaTop,
  nomeDoMes,
} from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { PosicaoRanking } from '../../../core/models';
import { Avatar } from '../../../shared/ui/avatar';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Icone } from '../../../shared/ui/icone';

/** Ranking "Melhores do mês" do setor de tráfego (o agente só vê o do próprio setor). */
@Component({
  selector: 'lui-ranking-trafego',
  imports: [Avatar, CabecalhoPagina, EstadoErro, EstadoVazio, Esqueleto, Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './ranking.html',
})
export class RankingTrafego {
  protected readonly ranking = inject(RankingService);

  protected readonly regras = REGRAS_PONTOS.trafego;
  protected readonly estado = computed(() => this.ranking.estado().trafego);
  protected readonly dados = computed(() => this.ranking.rankings().trafego);
  protected readonly mes = computed(() => nomeDoMes(this.dados()?.mes ?? ''));
  protected readonly eu = computed(() => this.dados()?.itens.find((i) => i.eu) ?? null);

  constructor() {
    this.ranking.carregar('trafego');
  }

  protected faixa(p: PosicaoRanking) {
    return faixaTop(p.posicao, p.pontos);
  }

  protected cor(p: PosicaoRanking): string {
    const f = this.faixa(p);
    return f?.medalha ? COR_MEDALHA[f.medalha] : '#60a5fa';
  }
}

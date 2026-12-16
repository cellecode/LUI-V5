import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import {
  COR_MEDALHA,
  REGRAS_PONTOS,
  faixaTop,
  nomeDoMes,
} from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { PosicaoRanking } from '../../../core/models';
import { IconeMotorista } from '../../componentes/icone/icone.component';

/**
 * Ranking "Melhores do mês" dos motoristas: primeiro as regras de pontuação,
 * depois todos os motoristas cadastrados com a posição de cada um.
 */
@Component({
  selector: 'lui-ranking-motorista',
  standalone: true,
  imports: [IconeMotorista],
  templateUrl: './ranking.html',
  styleUrl: './ranking.scss',
})
export class RankingMotorista {
  private readonly router = inject(Router);
  protected readonly ranking = inject(RankingService);

  protected readonly regras = REGRAS_PONTOS.motoristas;
  protected readonly estado = computed(() => this.ranking.estado().motoristas);
  protected readonly dados = computed(() => this.ranking.rankings().motoristas);
  protected readonly mes = computed(() => nomeDoMes(this.dados()?.mes ?? ''));
  protected readonly eu = computed(() => this.dados()?.itens.find((i) => i.eu) ?? null);

  constructor() {
    this.ranking.carregar('motoristas');
  }

  protected faixa(p: PosicaoRanking) {
    return faixaTop(p.posicao, p.pontos);
  }

  protected corDe(p: PosicaoRanking): string {
    const f = this.faixa(p);
    return f?.medalha ? COR_MEDALHA[f.medalha] : '#3b9cff';
  }

  protected iniciais(nome: string): string {
    return nome
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((p) => p[0])
      .join('')
      .toUpperCase();
  }

  protected voltar(): void {
    this.router.navigate(['/motorista']);
  }
}

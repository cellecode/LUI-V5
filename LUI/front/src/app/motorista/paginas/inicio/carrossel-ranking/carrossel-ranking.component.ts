import { Component, computed, effect, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { COR_MEDALHA } from '../../../../core/data/pontuacao';
import { RankingService } from '../../../../core/data/ranking.service';
import { IconeMotorista } from '../../../componentes/icone/icone.component';

interface Lider {
  matricula: string;
  posicao: number;
  nome: string;
  foto: string | null;
  iniciais: string;
  cor: string;
  medalha: string;
  pontos: string;
}

const MEDALHAS = [
  { cor: COR_MEDALHA.ouro, rotulo: 'Ouro' },
  { cor: COR_MEDALHA.prata, rotulo: 'Prata' },
  { cor: COR_MEDALHA.bronze, rotulo: 'Bronze' },
];

const iniciaisDe = (nome: string) =>
  nome
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((p) => p[0])
    .join('')
    .toUpperCase();

/** Carrossel do ranking do mês: a posição do motorista e o pódio real (top 3). */
@Component({
  selector: 'lui-ranking-carousel',
  standalone: true,
  imports: [IconeMotorista, RouterLink],
  templateUrl: './carrossel-ranking.component.html',
  styleUrl: './carrossel-ranking.component.scss',
})
export class CarrosselRanking {
  private readonly ranking = inject(RankingService);

  private readonly dados = computed(() => this.ranking.rankings().motoristas);

  /** Os três primeiros que já pontuaram no mês, com nome e foto do cadastro. */
  readonly lideres = computed<Lider[]>(() =>
    (this.dados()?.itens ?? [])
      .filter((p) => p.pontos > 0)
      .slice(0, 3)
      .map((p, i) => ({
        matricula: p.matricula,
        posicao: p.posicao,
        nome: p.nome,
        foto: p.foto,
        iniciais: iniciaisDe(p.nome),
        cor: MEDALHAS[i].cor,
        medalha: MEDALHAS[i].rotulo,
        pontos: `${p.pontos.toLocaleString('pt-BR')} pts`,
      })),
  );

  /** Texto do primeiro cartão: a posição do próprio motorista. */
  readonly minhaPosicao = computed(() => {
    if (this.ranking.estado().motoristas === 'carregando' && !this.dados()) return 'Carregando ranking…';
    const eu = this.dados()?.itens.find((i) => i.eu);
    if (eu && eu.pontos > 0) return `Você está em ${eu.posicao}º lugar · ${eu.pontos} pts`;
    return 'Você ainda não pontuou este mês';
  });

  // slide 0 = sua posição + 1 slide por líder
  readonly slides = computed(() => Array.from({ length: this.lideres().length + 1 }, (_, i) => i));
  readonly index = signal(0);

  constructor() {
    this.ranking.carregar('motoristas');
    // Se o pódio diminuir (novo mês), não deixa o carrossel parado num slide que sumiu.
    effect(() => {
      if (this.index() >= this.slides().length) this.index.set(0);
    });
  }

  prev() {
    const n = this.slides().length;
    this.index.update((i) => (i - 1 + n) % n);
  }

  next() {
    const n = this.slides().length;
    this.index.update((i) => (i + 1) % n);
  }

  goTo(i: number) {
    this.index.set(i);
  }
}

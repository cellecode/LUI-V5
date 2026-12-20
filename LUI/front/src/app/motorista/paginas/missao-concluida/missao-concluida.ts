import { Icone } from '../../../icones';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { JornadaService } from '../../../core/data/jornada.service';

interface Particle {
  id: number;
  x: number;
  y: number;
  color: string;
  delay: number;
  duration: number;
}

interface StatCard {
  label: string;
  value: string;
  color: string;
}

function gerarParticulas(qtd: number): Particle[] {
  return Array.from({ length: qtd }, (_, i) => ({
    id: i,
    x: Math.random() * 100,
    y: Math.random() * 100,
    color: i % 3 === 0 ? 'var(--tm-neon)' : i % 3 === 1 ? 'var(--tm-ouro-m)' : 'var(--tm-texto)',
    delay: Math.random() * 2,
    duration: 2 + Math.random() * 2,
  }));
}

@Component({
  selector: 'app-mission-complete',
  standalone: true,
  imports: [Icone, CommonModule],
  templateUrl: './missao-concluida.html',
  styleUrl: './missao-concluida.scss',
})
export class MissaoConcluida implements OnInit {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  private readonly resumo = inject(JornadaService).resumo;

  readonly particles = gerarParticulas(18);
  readonly stars = [1, 2, 3, 4, 5];

  readonly visible = signal(false);
  readonly showStats = signal(false);

  readonly nomeAgente = computed(() => this.auth.usuario()?.nome.split(' ')[0] ?? '');
  readonly xpGanho = computed(() => this.resumo()?.xpGanho ?? 0);
  readonly xpTotal = computed(() => {
    const r = this.resumo();
    // Finalizada sem internet: o total do servidor ainda não chegou.
    return r?.pendenteEnvio ? r.xpTotal : (this.auth.usuario()?.xp ?? 0);
  });
  readonly ganhos = computed(() => this.resumo()?.ganhos ?? []);
  readonly pendenteEnvio = computed(() => this.resumo()?.pendenteEnvio ?? false);
  readonly avaliacao = 5;

  readonly stats = computed<StatCard[]>(() => {
    const r = this.resumo();
    return [
      {
        label: 'Pontos Coletados',
        value: `${r?.pontos ?? 0}/${r?.totalPontos ?? 0}`,
        color: 'var(--tm-neon)',
      },
      { label: 'Tempo de Jornada', value: r?.duracao ?? '—', color: 'var(--tm-ouro-m)' },
      {
        label: 'Defeitos Registrados',
        value: String(r?.defeitos ?? 0),
        color: r?.defeitos ? 'var(--tm-perigo-m)' : 'var(--tm-neon)',
      },
    ];
  });

  ngOnInit() {
    // Sem resumo (abriu o endereço direto ou recarregou): volta para o início.
    if (!this.resumo()) {
      this.router.navigate(['/motorista']);
      return;
    }
    setTimeout(() => this.visible.set(true), 100);
    setTimeout(() => this.showStats.set(true), 800);
  }

  goHome() {
    this.router.navigate(['/motorista']);
  }
}

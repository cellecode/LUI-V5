import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { JornadaService } from '../../../core/data/jornada.service';
import { MinhaEscalaService } from '../../../core/data/minha-escala.service';
import { COR_MEDALHA, faixaTop } from '../../../core/data/pontuacao';
import { BotaoTema } from '../../../shared/ui/botao-tema';
import { RankingService } from '../../../core/data/ranking.service';

// Componentes compartilhados (reutilizáveis em outras páginas)
import { Icone, NomeIcone } from '../../../icones';
import { MenuInferior } from '../../componentes/menu-inferior/menu-inferior.component';
import { AlertaAcidenteModal } from '../../componentes/alerta-acidente-modal/alerta-acidente-modal.component';
import { AlertaAtrasoModal } from '../../componentes/alerta-atraso-modal/alerta-atraso-modal.component';

// Componentes exclusivos da Home
import { CartaoRapido } from './cartao-rapido/cartao-rapido.component';
import { CarrosselRanking } from './carrossel-ranking/carrossel-ranking.component';
import { EscalaModal } from './escala-modal/escala-modal.component';

@Component({
  selector: 'lui-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    Icone,
    MenuInferior,
    AlertaAcidenteModal,
    AlertaAtrasoModal,
    CartaoRapido,
    CarrosselRanking,
    EscalaModal,
    BotaoTema,
  ],
  templateUrl: './inicio.html',
  styleUrl: './inicio.scss',
})
export class InicioMotorista {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  private readonly jornada = inject(JornadaService);
  private readonly ranking = inject(RankingService);

  private readonly minhaEscala = inject(MinhaEscalaService);
  /** Caminhão, rota e horário da escala publicada pelo tráfego (null: sem escala). */
  readonly missao = this.minhaEscala.missao;
  readonly emAndamento = this.jornada.emAndamento;

  readonly nome = computed(() => this.auth.usuario()?.nome.split(' ')[0] ?? '');
  readonly iniciais = computed(() =>
    (this.auth.usuario()?.nome ?? '')
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((p) => p[0])
      .join('')
      .toUpperCase(),
  );
  readonly cargo = computed(() => this.auth.usuario()?.cargo ?? '');

  /** Selo do ranking do mês: Top 100 → Top 1 (troféu bronze, prata e ouro no top 3). */
  readonly selo = computed(() => {
    const eu = this.ranking.rankings().motoristas?.itens.find((i) => i.eu);
    const faixa = faixaTop(eu?.posicao ?? null, eu?.pontos ?? 0);
    const azul = 'var(--tm-info-m)';
    if (faixa)
      return {
        rotulo: faixa.rotulo,
        icone: (faixa.medalha ? 'Trophy' : 'Star') as NomeIcone,
        cor: faixa.medalha ? COR_MEDALHA[faixa.medalha] : azul,
      };
    if (eu && eu.pontos > 0)
      return { rotulo: `${eu.posicao}º no ranking`, icone: 'Star' as NomeIcone, cor: azul };
    return { rotulo: 'Ranking do mês', icone: 'Star' as NomeIcone, cor: azul };
  });

  constructor() {
    this.ranking.carregar('motoristas');
    this.minhaEscala.carregar();
  }

  // Navegação inferior
  activeTab = signal('inicio');

  // Modais
  escalaOpen = signal(false);
  acidenteOpen = signal(false);
  atrasoOpen = signal(false);

  openEscala() {
    this.escalaOpen.set(true);
  }

  closeEscala() {
    this.escalaOpen.set(false);
  }

  onLogout() {
    void this.auth.logout();
  }

  onStartJourney() {
    this.router.navigate(['/motorista/journey-flow']);
  }

  onNavChange(tabId: string) {
    this.activeTab.set(tabId);

    if (tabId === 'acidente') {
      this.acidenteOpen.set(true);
    } else if (tabId === 'atraso') {
      this.atrasoOpen.set(true);
    } else if (tabId === 'chat') {
      this.router.navigate(['/motorista/chat']);
    } else if (tabId === 'perfil') {
      this.router.navigate(['/motorista/perfil']);
    }
    // 'inicio': já estamos na Home, nada a fazer.
  }

  confirmarAcidente() {
    void this.jornada.enviarAlerta('acidente');
    this.acidenteOpen.set(false);
    this.activeTab.set('inicio');
  }

  cancelarAcidente() {
    this.acidenteOpen.set(false);
    this.activeTab.set('inicio');
  }

  confirmarAtraso() {
    void this.jornada.enviarAlerta('atraso');
    this.atrasoOpen.set(false);
    this.activeTab.set('inicio');
  }

  cancelarAtraso() {
    this.atrasoOpen.set(false);
    this.activeTab.set('inicio');
  }
}

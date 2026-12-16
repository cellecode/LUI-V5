import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';
import {
  LucideGauge,
  LucideTriangleAlert,
  LucideTruck,
} from '@lucide/angular';
import { numeroBr } from '../../dados-admin';
import { Grafico } from '../../grafico/grafico';
import { configProdutividade } from '../../grafico/configs';
import { IndicadoresService, mesCurto, mesLongo } from '../../indicadores.service';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { NavegadorMes } from '../../ui/navegador-mes';
import { LuiBadge } from '../../ui/ui';

type IconeMetrica = 'truck' | 'alert' | 'gauge';

@Component({
  selector: 'lui-visao-geral',
  imports: [
    CabecalhoSecao,
    Grafico,
    LuiBadge,
    NavegadorMes,
    LucideGauge,
    LucideTriangleAlert,
    LucideTruck,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './visao-geral.html',
})
export class VisaoGeral {
  private readonly auth = inject(AuthService);
  /** Indicadores mensais calculados pelo back-end (GET /indicadores/produtividade). */
  protected readonly ind = inject(IndicadoresService);
  /** Saudação personalizada, como na página inicial do tráfego. */
  protected readonly nome = computed(() => this.auth.usuario()?.nome ?? '');
  protected readonly cargo = computed(() => this.auth.usuario()?.cargo ?? 'Administrador');

  private readonly dados = this.ind.produtividade;
  protected readonly indiceMes = signal(0);
  protected readonly ultimo = computed(() => this.dados().length - 1);
  protected readonly vazio = computed(() => this.dados().length === 0);

  protected readonly selecionado = computed(() => this.dados()[this.indiceMes()] ?? null);
  protected readonly rotuloMes = computed(() => {
    const s = this.selecionado();
    return s ? mesLongo(s.mes) : 'Sem dados';
  });
  private readonly janela = computed(() =>
    this.dados().slice(Math.max(0, this.indiceMes() - 5), this.indiceMes() + 1),
  );
  protected readonly config = computed(() =>
    configProdutividade(
      this.janela().map((d) => ({ month: mesCurto(d.mes), tons: d.toneladas, hours: d.horas })),
    ),
  );

  protected readonly metricas = computed<
    { rotulo: string; valor: string; detalhe: string; icone: IconeMetrica; cor: string }[]
  >(() => {
    const atual = this.selecionado();
    const anterior = this.dados()[this.indiceMes() - 1];
    const variacao =
      atual && anterior && anterior.toneladas > 0
        ? Math.round(((atual.toneladas - anterior.toneladas) / anterior.toneladas) * 100)
        : null;
    return [
      {
        rotulo: 'Toneladas coletadas',
        valor: atual ? `${numeroBr(atual.toneladas)} t` : '—',
        detalhe:
          variacao === null
            ? 'Sem mês anterior para comparar'
            : `${variacao >= 0 ? '+' : ''}${variacao}% vs. mês anterior`,
        icone: 'truck',
        cor: '#059669',
      },
      {
        rotulo: 'Avarias no mês',
        valor: atual ? String(atual.avarias) : '—',
        detalhe: atual ? `R$ ${numeroBr(atual.custo)} em manutenção` : 'Registre em "Avarias e custos"',
        icone: 'alert',
        cor: '#ef4444',
      },
      {
        rotulo: 'Frotas ativas',
        valor: atual ? `${atual.frotaAtiva} / ${atual.frotaTotal}` : '—',
        detalhe: atual
          ? `${atual.frotaTotal - atual.frotaAtiva} veículo(s) em manutenção`
          : 'Calculado a partir das viagens e da frota',
        icone: 'gauge',
        cor: '#39ff14',
      },
    ];
  });

  constructor() {
    this.ind.carregarProdutividade();
    // Ao receber os dados, abre no mês mais recente.
    effect(() => this.indiceMes.set(Math.max(0, this.dados().length - 1)));
  }

  protected mudarMes(passo: number): void {
    this.indiceMes.update((valor) => valor + passo);
  }
}

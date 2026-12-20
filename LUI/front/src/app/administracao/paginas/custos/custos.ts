import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { numeroBr } from '../../dados-admin';
import { configCustos } from '../../grafico/configs';
import { Grafico } from '../../grafico/grafico';
import { IndicadoresService, mesCurto, mesLongo } from '../../indicadores.service';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { NavegadorMes } from '../../ui/navegador-mes';
import { TabelaCustos } from '../../registros/tabela-custos';

/** Avarias × custo: dados registrados na página "Custos e horas extras". */
@Component({
  selector: 'lui-custos',
  imports: [CabecalhoSecao, Grafico, NavegadorMes, TabelaCustos],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './custos.html',
})
export class Custos {
  protected readonly ind = inject(IndicadoresService);

  /** Meses registrados, em ordem. */
  private readonly registros = this.ind.custos;
  protected readonly ultimo = computed(() => this.registros().length - 1);
  /** Mês selecionado: o gráfico mostra até seis meses registrados que terminam nele. */
  protected readonly indiceMes = signal(-1);
  protected readonly selecionado = computed(() => this.registros()[this.indiceMes()] ?? null);
  protected readonly rotuloMes = computed(() => {
    const s = this.selecionado();
    return s ? mesLongo(s.mes) : 'Sem registros';
  });

  private readonly janela = computed(() =>
    this.registros()
      .slice(Math.max(0, this.indiceMes() - 5), this.indiceMes() + 1)
      .map((r) => ({ mes: mesCurto(r.mes), avarias: r.avarias, custo: r.custo })),
  );
  protected readonly config = computed(() => configCustos(this.janela()));

  protected readonly resumo = computed(() => {
    const dados = this.janela();
    const custoTotal = dados.reduce((soma, item) => soma + item.custo, 0);
    const totalAvarias = dados.reduce((soma, item) => soma + item.avarias, 0);
    const atual = this.selecionado();
    const anterior = this.registros()[this.indiceMes() - 1];
    const variacao =
      atual && anterior?.custo ? ((atual.custo - anterior.custo) / anterior.custo) * 100 : null;
    return [
      { rotulo: 'Custo acumulado', valor: `R$ ${numeroBr(custoTotal)}`, cor: 'var(--tm-perigo)' },
      { rotulo: 'Total de avarias', valor: String(totalAvarias), cor: 'var(--tm-ambar-3)' },
      {
        rotulo: 'Custo médio / avaria',
        valor: totalAvarias ? `R$ ${numeroBr(Math.round(custoTotal / totalAvarias))}` : '—',
        cor: 'var(--tm-esmeralda)',
      },
      {
        rotulo: 'Variação mensal',
        valor:
          variacao === null
            ? '—'
            : `${variacao >= 0 ? '+' : ''}${variacao.toLocaleString('pt-BR', { maximumFractionDigits: 1 })}%`,
        cor: 'var(--tm-info)',
      },
    ];
  });

  constructor() {
    void this.ind.carregar();
    // Ao carregar (ou registrar/excluir um mês), mostra o mês mais recente.
    effect(() => this.indiceMes.set(this.registros().length - 1));
  }

  protected mudarMes(passo: number): void {
    this.indiceMes.update((valor) => Math.min(this.ultimo(), Math.max(0, valor + passo)));
  }
}

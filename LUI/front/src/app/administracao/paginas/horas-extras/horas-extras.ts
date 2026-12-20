import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { numeroBr } from '../../dados-admin';
import { configHorasExtras } from '../../grafico/configs';
import { Grafico } from '../../grafico/grafico';
import { IndicadoresService, mesLongo, nomeDoMes } from '../../indicadores.service';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { NavegadorMes } from '../../ui/navegador-mes';
import { TabelaHoras } from '../../registros/tabela-horas';

/** Mês anterior no calendário: "2026-01" → "2025-12". */
function mesAnterior(mes: string): string {
  const [a, m] = mes.split('-').map(Number);
  return m === 1 ? `${a - 1}-12` : `${a}-${String(m - 1).padStart(2, '0')}`;
}

/** Horas extras por setor: dados registrados na página "Custos e horas extras". */
@Component({
  selector: 'lui-horas-extras',
  imports: [CabecalhoSecao, Grafico, NavegadorMes, TabelaHoras],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './horas-extras.html',
})
export class HorasExtras {
  protected readonly ind = inject(IndicadoresService);

  private readonly registros = this.ind.horasExtras;
  protected readonly ultimo = computed(() => this.registros().length - 1);
  /** Mês selecionado (entre os registrados), comparado com o mês anterior do calendário. */
  protected readonly indiceMes = signal(-1);
  protected readonly selecionado = computed(() => this.registros()[this.indiceMes()] ?? null);
  protected readonly anterior = computed(() => {
    const s = this.selecionado();
    if (!s) return null;
    const mes = mesAnterior(s.mes);
    return { mes, registro: this.registros().find((r) => r.mes === mes) ?? null };
  });

  protected readonly rotuloMes = computed(() => {
    const s = this.selecionado();
    return s ? mesLongo(s.mes) : 'Sem registros';
  });
  protected readonly rotuloAnterior = computed(() => {
    const a = this.anterior();
    if (!a) return '';
    return a.registro ? mesLongo(a.mes) : `${mesLongo(a.mes)} (sem registro)`;
  });

  private readonly dados = computed(() => {
    const atual = this.selecionado()?.setores ?? {};
    const anterior = this.anterior()?.registro?.setores ?? {};
    const setores = [...new Set([...Object.keys(atual), ...Object.keys(anterior)])];
    return setores.map((setor) => ({
      setor,
      anterior: anterior[setor] ?? 0,
      atual: atual[setor] ?? 0,
    }));
  });

  protected readonly config = computed(() => {
    const s = this.selecionado();
    const a = this.anterior();
    return configHorasExtras(this.dados(), {
      anterior: a ? nomeDoMes(a.mes) + (a.registro ? '' : ' (sem registro)') : 'Mês anterior',
      atual: s ? nomeDoMes(s.mes) : 'Mês atual',
    });
  });

  protected readonly resumo = computed(() => {
    const dados = this.dados();
    const totalAtual = dados.reduce((soma, item) => soma + item.atual, 0);
    const totalAnterior = dados.reduce((soma, item) => soma + item.anterior, 0);
    const maior = [...dados].sort((a, b) => b.atual - a.atual)[0];
    const temAnterior = !!this.anterior()?.registro && totalAnterior > 0;
    const variacao = temAnterior
      ? Math.round(((totalAtual - totalAnterior) / totalAnterior) * 100)
      : null;
    return [
      { rotulo: 'Total neste mês', valor: `${numeroBr(totalAtual)}h`, cor: 'var(--tm-esmeralda)' },
      {
        rotulo: 'Mês anterior',
        valor: this.anterior()?.registro ? `${numeroBr(totalAnterior)}h` : '—',
        cor: 'var(--tm-info)',
      },
      {
        rotulo: 'Variação',
        valor: variacao === null ? '—' : `${variacao >= 0 ? '+' : ''}${variacao}%`,
        cor: 'var(--tm-ambar-3)',
      },
      { rotulo: 'Maior demanda', valor: maior?.atual ? maior.setor : '—', cor: 'var(--tm-perigo)' },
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

import { Chart, ChartConfiguration, ChartOptions, Plugin, TooltipItem } from 'chart.js';
import { numeroBr } from '../dados-admin';
import { corDoTema } from './cores';

/** Um ponto do gráfico de produtividade (rótulo do mês, toneladas e horas). */
export interface PontoProdutividade {
  month: string;
  tons: number;
  hours: number;
}

const FONTE = 'Nunito, sans-serif';
// Cores do tema (src/styles/tema.css); o componente Grafico as resolve antes de desenhar.
const COR_GRADE = 'color-mix(in srgb, var(--tm-esmeralda) 10%, transparent)';
/** Texto da legenda e do tooltip: a cor da série no escuro, a tinta do texto no claro. */
const textoDaSerie = (canvas: HTMLCanvasElement, cor: string) =>
  corDoTema(canvas, `var(--tm-g-legenda, ${cor})`);

/** Fundo claro atrás da coluna sob o cursor (o `cursor` do Tooltip do Recharts). */
const cursorColuna: Plugin = {
  id: 'cursorColuna',
  beforeDatasetsDraw(chart) {
    const ativos = chart.tooltip?.getActiveElements() ?? [];
    if (!ativos.length) return;
    const x = chart.scales['x'];
    const largura = x.width / (chart.data.labels?.length || 1);
    const centro = ativos[0].element.x;
    const { ctx, chartArea } = chart;
    ctx.save();
    ctx.fillStyle = corDoTema(chart.canvas, 'color-mix(in srgb, var(--tm-mint) 6%, transparent)');
    ctx.fillRect(centro - largura / 2, chartArea.top, largura, chartArea.bottom - chartArea.top);
    ctx.restore();
  },
};

/** Escala "bonita" de 5 marcas (0 a 4 passos), como o eixo automático do Recharts. */
function escalaBonita(maximo: number): { max: number; stepSize: number } {
  // Sem valores (ou tudo zero): eixo de 0 a 4 em vez de um cálculo inválido.
  if (!Number.isFinite(maximo) || maximo <= 0) return { max: 4, stepSize: 1 };
  const bruto = maximo / 4;
  const ordem = Math.pow(10, Math.floor(Math.log10(bruto)));
  const unidade = ordem / 2;
  const passo = Math.ceil(bruto / unidade) * unidade;
  return { max: passo * 4, stepSize: passo };
}

function opcoesBase(
  rotuloValor: (item: TooltipItem<'bar' | 'line'>) => string,
  maximos: { y: number; y1?: number },
): ChartOptions {
  const duplo = maximos.y1 !== undefined;
  const eixoY = (posicao: 'left' | 'right') => ({
    position: posicao,
    beginAtZero: true,
    max: escalaBonita(posicao === 'left' ? maximos.y : (maximos.y1 ?? 0)).max,
    border: { display: false },
    grid: posicao === 'left' ? { color: COR_GRADE, lineWidth: 1 } : { drawOnChartArea: false },
    ticks: {
      stepSize: escalaBonita(posicao === 'left' ? maximos.y : (maximos.y1 ?? 0)).stepSize,
      color: 'var(--tm-cinza)',
      font: { family: FONTE, size: 11 },
      padding: 8,
      callback: (valor: string | number) => String(valor),
    },
    afterFit(escala: { width: number }) {
      escala.width = 60;
    },
  });

  return {
    responsive: true,
    maintainAspectRatio: false,
    layout: { padding: { top: 0, right: 5, bottom: 0, left: 5 } },
    interaction: { mode: 'index', intersect: false },
    hover: { mode: 'nearest', intersect: true },
    animation: { duration: 650 },
    scales: {
      x: {
        border: { display: false },
        grid: { display: false },
        ticks: {
          color: 'var(--tm-cinza-2)',
          font: { family: FONTE, size: 12, weight: 700 },
          padding: 0,
        },
      },
      y: eixoY('left'),
      ...(duplo ? { y1: eixoY('right') } : {}),
    },
    plugins: {
      legend: {
        position: 'bottom',
        labels: {
          usePointStyle: true,
          boxWidth: 14,
          boxHeight: 14,
          padding: 10,
          font: { family: FONTE, size: 12, weight: 700 },
          generateLabels(grafico: Chart) {
            return grafico.data.datasets.map((conjunto, i) => {
              const cor = (conjunto as { legendaCor?: string }).legendaCor ?? '#000';
              return {
                text: conjunto.label ?? '',
                fillStyle: cor,
                strokeStyle: cor,
                fontColor: textoDaSerie(grafico.canvas, cor),
                lineWidth: conjunto.type === 'line' ? 3 : 0,
                pointStyle: conjunto.type === 'line' ? 'line' : 'rect',
                datasetIndex: i,
                hidden: !grafico.isDatasetVisible(i),
              };
            });
          },
        },
      },
      tooltip: {
        mode: 'index',
        intersect: false,
        displayColors: false,
        backgroundColor: 'var(--tm-superficie-b)',
        borderColor: 'color-mix(in srgb, var(--tm-esmeralda) 18%, transparent)',
        borderWidth: 1,
        cornerRadius: 12,
        padding: 10,
        titleColor: 'var(--tm-texto)',
        titleFont: { family: FONTE, size: 14, weight: 700 },
        bodyFont: { family: FONTE, size: 14, weight: 700 },
        bodySpacing: 4,
        callbacks: {
          label: rotuloValor,
          labelTextColor: (item) =>
            textoDaSerie(
              item.chart.canvas,
              (item.dataset as { legendaCor?: string }).legendaCor ?? 'var(--tm-texto)',
            ),
        },
      },
    },
  };
}

function barra(
  rotulo: string,
  dados: number[],
  cor: string,
  ativa: { fill: string; stroke: string },
) {
  return {
    type: 'bar' as const,
    label: rotulo,
    data: dados,
    legendaCor: cor,
    backgroundColor: cor,
    hoverBackgroundColor: ativa.fill,
    hoverBorderColor: ativa.stroke,
    hoverBorderWidth: 2,
    borderRadius: { topLeft: 7, topRight: 7, bottomLeft: 0, bottomRight: 0 },
    borderSkipped: false,
    categoryPercentage: 0.85,
    barPercentage: 0.96,
  };
}

/** Visão geral: toneladas × horas dos últimos 6 meses. */
export function configProdutividade(dados: PontoProdutividade[]): ChartConfiguration {
  return {
    type: 'bar',
    plugins: [cursorColuna],
    data: {
      labels: dados.map((d) => d.month),
      datasets: [
        barra(
          'Toneladas',
          dados.map((d) => d.tons),
          'var(--tm-g-barra-1)',
          { fill: 'var(--tm-g-barra-1-ativa)', stroke: 'var(--tm-g-borda-ativa)' },
        ),
        barra(
          'Horas',
          dados.map((d) => d.hours),
          'var(--tm-g-barra-2)',
          { fill: 'var(--tm-g-barra-2-ativa)', stroke: 'var(--tm-g-borda-ativa-2)' },
        ),
      ],
    },
    options: opcoesBase(
      (item) => {
        const valor = numeroBr(Number(item.raw));
        return `${item.dataset.label} : ${valor} ${item.dataset.label === 'Toneladas' ? 't' : 'h'}`;
      },
      { y: Math.max(...dados.flatMap((d) => [d.tons, d.hours])) },
    ),
  };
}

/** Avarias (barras) × custo (linha, eixo à direita). */
export function configCustos(
  dados: { mes: string; avarias: number; custo: number }[],
): ChartConfiguration {
  const opcoes = opcoesBase(
    (item) =>
      item.dataset.label === 'Custo (R$)'
        ? `${item.dataset.label} : R$ ${numeroBr(Number(item.raw))}`
        : `${item.dataset.label} : ${item.raw}`,
    {
      y: Math.max(...dados.map((d) => d.avarias)),
      y1: Math.max(...dados.map((d) => d.custo)),
    },
  );
  return {
    type: 'bar',
    plugins: [cursorColuna],
    data: {
      labels: dados.map((d) => d.mes),
      datasets: [
        {
          ...barra(
            'Avarias',
            dados.map((d) => d.avarias),
            'var(--tm-g-avarias)',
            {
              fill: 'var(--tm-g-avarias)',
              stroke: 'var(--tm-g-avarias)',
            },
          ),
          hoverBorderWidth: 0,
          yAxisID: 'y',
          order: 1,
        },
        {
          type: 'line',
          label: 'Custo (R$)',
          data: dados.map((d) => d.custo),
          legendaCor: 'var(--tm-g-custo)',
          borderColor: 'var(--tm-g-custo)',
          backgroundColor: 'var(--tm-g-custo)',
          borderWidth: 3,
          tension: 0,
          pointRadius: 4,
          pointBackgroundColor: 'var(--tm-g-custo)',
          pointBorderColor: 'var(--tm-g-custo)',
          pointBorderWidth: 1,
          pointHoverRadius: 4,
          pointHoverBorderColor: 'var(--tm-g-ponto-borda)',
          pointHoverBorderWidth: 2,
          yAxisID: 'y1',
          order: 0,
        },
      ] as never,
    },
    options: opcoes,
  };
}

/** Horas extras: mês anterior × mês atual por setor. */
export function configHorasExtras(
  dados: { setor: string; anterior: number; atual: number }[],
  rotulos: { anterior: string; atual: string } = { anterior: 'Mês anterior', atual: 'Mês atual' },
): ChartConfiguration {
  const opcoes = opcoesBase((item) => `${item.dataset.label} : ${numeroBr(Number(item.raw))}h`, {
    y: Math.max(...dados.flatMap((d) => [d.anterior, d.atual])),
  });
  (opcoes.scales!['x'] as { ticks: { font: { size: number } } }).ticks.font.size = 11;
  return {
    type: 'bar',
    plugins: [cursorColuna],
    data: {
      labels: dados.map((d) => d.setor),
      datasets: [
        barra(
          rotulos.anterior,
          dados.map((d) => d.anterior),
          'var(--tm-g-barra-3)',
          {
            fill: 'var(--tm-g-barra-3-ativa)',
            stroke: 'var(--tm-g-barra-2)',
          },
        ),
        barra(
          rotulos.atual,
          dados.map((d) => d.atual),
          'var(--tm-g-barra-1)',
          {
            fill: 'var(--tm-g-barra-1-ativa)',
            stroke: 'var(--tm-g-borda-ativa)',
          },
        ),
      ],
    },
    options: opcoes,
  };
}

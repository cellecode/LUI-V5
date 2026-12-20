import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  effect,
  inject,
  input,
  viewChild,
} from '@angular/core';
import {
  BarController,
  BarElement,
  CategoryScale,
  Chart,
  ChartConfiguration,
  Legend,
  LineController,
  LineElement,
  LinearScale,
  PointElement,
  Tooltip,
} from 'chart.js';
import { TemaService } from '../../core/ui/tema.service';
import { resolverCores } from './cores';

Chart.register(
  BarController,
  BarElement,
  CategoryScale,
  Legend,
  LineController,
  LineElement,
  LinearScale,
  PointElement,
  Tooltip,
);

/**
 * Gráfico Chart.js ajustado ao tamanho do contêiner (no original em React era o Recharts).
 * Recebe a configuração pronta (`configs.ts`) e atualiza os dados sem recriar o gráfico.
 */
@Component({
  selector: 'lui-grafico',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<canvas #tela role="img" [attr.aria-label]="descricao()"></canvas>`,
  host: { style: 'display: block; position: relative; width: 100%; height: 100%' },
})
export class Grafico {
  readonly config = input.required<ChartConfiguration>();
  readonly descricao = input('Gráfico');

  private readonly tela = viewChild.required<ElementRef<HTMLCanvasElement>>('tela');
  private grafico: Chart | null = null;

  constructor() {
    const tema = inject(TemaService);
    afterNextRender(() => this.criar());
    // Troca de tema: as cores do canvas são calculadas na criação, então o gráfico é refeito.
    let temaAnterior = tema.temaNaTela();
    effect(() => {
      const atual = tema.temaNaTela();
      if (atual === temaAnterior || !this.grafico) return;
      temaAnterior = atual;
      // Espera o atributo data-tema chegar ao <html> antes de ler as cores.
      requestAnimationFrame(() => this.criar());
    });
    effect(() => {
      const config = this.config();
      const grafico = this.grafico;
      if (!grafico) return;
      const resolvida = resolverCores(this.tela().nativeElement, config);
      grafico.data.labels = resolvida.data.labels;
      grafico.data.datasets.forEach((conjunto, i) => {
        const novo = resolvida.data.datasets[i];
        if (!novo) return;
        conjunto.data = novo.data;
        conjunto.label = novo.label;
      });
      // A escala (máximo e passo) depende dos dados do mês escolhido.
      if (resolvida.options?.scales) grafico.options.scales = resolvida.options.scales;
      grafico.update();
    });
    inject(DestroyRef).onDestroy(() => this.grafico?.destroy());
  }

  private criar(): void {
    this.grafico?.destroy();
    const tela = this.tela().nativeElement;
    this.grafico = new Chart(tela, resolverCores(tela, this.config()));
  }
}

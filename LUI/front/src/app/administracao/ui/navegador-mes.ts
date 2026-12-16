import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { LucideChevronLeft, LucideChevronRight } from '@lucide/angular';

/** Navegação entre meses dos gráficos: só as setas e o nome do mês, sem caixa por trás. */
@Component({
  selector: 'lui-navegador-mes',
  imports: [LucideChevronLeft, LucideChevronRight],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="admin-month-nav" role="group" aria-label="Navegação entre meses">
      <button
        type="button"
        class="admin-month-arrow"
        aria-label="Mês anterior"
        [disabled]="!podeVoltar()"
        (click)="anterior.emit()"
      >
        <svg lucideChevronLeft [size]="22"></svg>
      </button>
      <span class="admin-month-label" aria-live="polite">{{ rotulo() }}</span>
      <button
        type="button"
        class="admin-month-arrow"
        aria-label="Mês seguinte"
        [disabled]="!podeAvancar()"
        (click)="proximo.emit()"
      >
        <svg lucideChevronRight [size]="22"></svg>
      </button>
    </div>
  `,
  host: { style: 'display: contents' },
})
export class NavegadorMes {
  readonly rotulo = input.required<string>();
  readonly podeVoltar = input(true);
  readonly podeAvancar = input(true);
  readonly anterior = output<void>();
  readonly proximo = output<void>();
}

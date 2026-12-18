import { Icone } from '../../icones';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** Navegação entre meses dos gráficos: só as setas e o nome do mês, sem caixa por trás. */
@Component({
  selector: 'lui-navegador-mes',
  imports: [Icone],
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
        <lui-icone nome="ChevronLeft" [tamanho]="22" />
      </button>
      <span class="admin-month-label" aria-live="polite">{{ rotulo() }}</span>
      <button
        type="button"
        class="admin-month-arrow"
        aria-label="Mês seguinte"
        [disabled]="!podeAvancar()"
        (click)="proximo.emit()"
      >
        <lui-icone nome="ChevronRight" [tamanho]="22" />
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

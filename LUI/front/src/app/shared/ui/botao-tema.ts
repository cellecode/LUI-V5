import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { TemaService } from '../../core/ui/tema.service';
import { Icone } from '../../icones';

/**
 * Botão que troca entre o tema escuro (neon) e o tema claro.
 * `rotulo` mostra o texto ao lado do ícone (útil nos menus laterais).
 */
@Component({
  selector: 'lui-botao-tema',
  imports: [Icone],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { style: 'display: contents' },
  template: `
    <button
      type="button"
      [class]="classe()"
      [attr.aria-label]="rotulo() ? null : textoAcao()"
      [title]="textoAcao()"
      (click)="tema.alternar()"
    >
      <lui-icone [nome]="tema.claro() ? 'Moon' : 'Sun'" [tamanho]="tamanho()" />
      @if (rotulo()) {
        <span>{{ tema.claro() ? 'Tema escuro' : 'Tema claro' }}</span>
      }
    </button>
  `,
})
export class BotaoTema {
  protected readonly tema = inject(TemaService);
  readonly classe = input('btn btn-fantasma btn-icone');
  readonly rotulo = input(false);
  readonly tamanho = input(20);

  protected textoAcao(): string {
    return this.tema.claro() ? 'Usar tema escuro' : 'Usar tema claro';
  }
}

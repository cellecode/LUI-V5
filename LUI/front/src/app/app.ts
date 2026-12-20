import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Confirmacao } from './shared/ui/confirmacao';
import { Toasts } from './shared/ui/toasts';
import { AvisoOffline } from './shared/ui/aviso-offline';
import { TemaService } from './core/ui/tema.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Toasts, Confirmacao, AvisoOffline],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <router-outlet />
    <lui-toasts />
    <lui-confirmacao />
    <lui-aviso-offline />
  `,
})
export class App {
  /** Liga o tema escolhido (claro ou escuro) desde a primeira tela. */
  private readonly tema = inject(TemaService);
}

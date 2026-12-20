import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ChatMotoristaService } from '../core/data/chat-motorista.service';
import { JornadaService } from '../core/data/jornada.service';
import { MinhaEscalaService } from '../core/data/minha-escala.service';

/**
 * Casca do app do motorista. Não desenha nada: cada tela mantém o visual original do app
 * (cabeçalho, barra inferior e modais ficam nas próprias páginas). Aqui só carregam os dados
 * compartilhados com o tráfego e rodam as atualizações em segundo plano.
 */
@Component({
  selector: 'lui-shell-motorista',
  imports: [RouterOutlet],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    style:
      "display: block; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif",
  },
  template: '<main><router-outlet /></main>',
})
export class ShellMotorista {
  private readonly jornada = inject(JornadaService);
  private readonly chat = inject(ChatMotoristaService);
  private readonly minhaEscala = inject(MinhaEscalaService);

  constructor() {
    void this.jornada.carregar();
    this.chat.carregar(true);
    // Recebe respostas do tráfego e alertas resolvidos por ele.
    const intervalo = setInterval(() => {
      this.chat.carregar(true);
      this.jornada.atualizarOperacao();
    }, 8_000);
    // Mudanças que o tráfego faz na escala aparecem sem o motorista recarregar a tela.
    const intervaloEscala = setInterval(() => this.minhaEscala.carregar(), 30_000);
    inject(DestroyRef).onDestroy(() => {
      clearInterval(intervalo);
      clearInterval(intervaloEscala);
    });
  }
}

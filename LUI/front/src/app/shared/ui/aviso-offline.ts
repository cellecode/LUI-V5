import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';
import { FilaOfflineService } from '../../core/offline/fila-offline.service';

/**
 * Aviso fixo no topo quando o aparelho está sem internet (ou ainda enviando o que
 * foi feito offline). Fica no componente raiz, então vale para os três perfis.
 */
@Component({
  selector: 'lui-aviso-offline',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (texto(); as t) {
      <div class="aviso" role="status" aria-live="polite" [class.aviso--enviando]="fila.online()">
        <span class="ponto" aria-hidden="true"></span>{{ t }}
      </div>
    }
  `,
  styles: `
    .aviso {
      position: fixed;
      top: max(0.5rem, env(safe-area-inset-top));
      left: 50%;
      transform: translateX(-50%);
      z-index: 1000;
      display: flex;
      align-items: center;
      gap: 0.5rem;
      max-width: calc(100vw - 1rem);
      padding: 0.4rem 0.9rem;
      border-radius: 9999px;
      font:
        700 0.75rem/1.3 -apple-system,
        BlinkMacSystemFont,
        'Segoe UI',
        Roboto,
        sans-serif;
      color: #fff7ed;
      background: rgba(124, 45, 18, 0.95);
      border: 1px solid rgba(251, 146, 60, 0.6);
      box-shadow: 0 6px 20px rgba(0, 0, 0, 0.35);
      pointer-events: none;
    }
    .aviso--enviando {
      color: #eff6ff;
      background: rgba(30, 58, 138, 0.95);
      border-color: rgba(96, 165, 250, 0.6);
    }
    .ponto {
      width: 0.5rem;
      height: 0.5rem;
      border-radius: 9999px;
      background: currentColor;
      flex-shrink: 0;
    }
  `,
})
export class AvisoOffline {
  protected readonly fila = inject(FilaOfflineService);
  private readonly auth = inject(AuthService);

  protected readonly texto = computed(() => {
    if (!this.auth.autenticado()) return null;
    const n = this.fila.quantidade();
    const pendentes = n === 1 ? '1 ação aguardando envio' : `${n} ações aguardando envio`;
    if (!this.fila.online())
      return n ? `Sem internet · ${pendentes}` : 'Sem internet · salvando no aparelho';
    if (n) return `Enviando… ${pendentes}`;
    return null;
  });
}

import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { DestroyRef, Injectable, computed, effect, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth/auth.service';
import { mensagemDeErro } from '../data/erros';
import { ToastService } from '../ui/toast.service';

export type MetodoPendente = 'POST' | 'PATCH' | 'PUT' | 'DELETE';

/** Ação feita sem internet, guardada no aparelho até poder ser enviada. */
export interface PedidoPendente {
  id: string;
  metodo: MetodoPendente;
  /** Caminho a partir da API, ex.: "jornadas/o-123/finalizar". */
  caminho: string;
  corpo: unknown;
  /** Texto curto para avisos ("Check-in", "Mensagem no chat"…). */
  descricao: string;
  /** Quem trata a resposta quando ela chegar (ver `aoEnviar`). */
  tipo?: string;
  /** Pedidos com a mesma chave se substituem (só o último interessa, ex.: progresso). */
  substituir?: string;
  criadoEm: string;
}

export type ResultadoEnvio<T> = { enviado: true; resposta: T } | { enviado: false };

const semConexao = (e: unknown) => e instanceof HttpErrorResponse && e.status === 0;

/**
 * Modo offline: o que o usuário faz sem internet fica numa fila no localStorage
 * (uma fila por matrícula) e é enviado na mesma ordem quando a conexão volta.
 *
 * Enquanto houver pedidos na fila, os novos também entram nela, para que a API
 * receba tudo na ordem em que aconteceu (ex.: check-in antes do fim da jornada).
 */
@Injectable({ providedIn: 'root' })
export class FilaOfflineService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly tratadores = new Map<
    string,
    (resposta: unknown, pedido: PedidoPendente) => void
  >();

  readonly online = signal(typeof navigator === 'undefined' ? true : navigator.onLine);
  readonly pendentes = signal<PedidoPendente[]>([]);
  readonly sincronizando = signal(false);
  readonly quantidade = computed(() => this.pendentes().length);

  private matricula = '';

  constructor() {
    const aoVoltar = () => {
      this.online.set(true);
      void this.sincronizar();
    };
    const aoCair = () => {
      this.online.set(false);
      if (this.auth.autenticado())
        this.toast.info(
          'Sem internet. O que você fizer fica salvo no aparelho e é enviado quando a conexão voltar.',
        );
    };
    window.addEventListener('online', aoVoltar);
    window.addEventListener('offline', aoCair);
    inject(DestroyRef).onDestroy(() => {
      window.removeEventListener('online', aoVoltar);
      window.removeEventListener('offline', aoCair);
    });

    // Cada usuário tem a própria fila: nada é enviado com o login de outra pessoa.
    effect(() => {
      const matricula = this.auth.usuario()?.matricula ?? '';
      if (matricula === this.matricula) return;
      this.matricula = matricula;
      this.pendentes.set(matricula ? this.ler() : []);
      if (matricula) setTimeout(() => void this.sincronizar(), 1500);
    });
  }

  /** Registra quem trata a resposta de um tipo de pedido enviado mais tarde. */
  aoEnviar<T>(tipo: string, tratar: (resposta: T, pedido: PedidoPendente) => void): void {
    this.tratadores.set(tipo, tratar as (resposta: unknown, pedido: PedidoPendente) => void);
  }

  /**
   * Envia agora se houver conexão; sem conexão, guarda na fila e devolve `enviado: false`.
   * Erros da API (validação, permissão…) continuam sendo lançados.
   */
  async enviar<T>(pedido: Omit<PedidoPendente, 'id' | 'criadoEm'>): Promise<ResultadoEnvio<T>> {
    if (!this.online() || this.pendentes().length) {
      this.enfileirar(pedido);
      return { enviado: false };
    }
    try {
      const resposta = await this.requisitar<T>(pedido);
      return { enviado: true, resposta };
    } catch (e) {
      if (!semConexao(e)) throw e;
      this.online.set(false);
      this.enfileirar(pedido);
      return { enviado: false };
    }
  }

  /** Envia a fila, em ordem. Para no primeiro pedido que falhar por falta de conexão. */
  async sincronizar(): Promise<void> {
    if (this.sincronizando() || !this.online() || !this.matricula) return;
    if (!this.pendentes().length) return;
    this.sincronizando.set(true);
    const matricula = this.matricula;
    let enviados = 0;
    try {
      while (this.pendentes().length && this.matricula === matricula) {
        const pedido = this.pendentes()[0]!;
        try {
          const resposta = await this.requisitar<unknown>(pedido);
          this.remover(pedido.id);
          enviados++;
          if (pedido.tipo) this.tratadores.get(pedido.tipo)?.(resposta, pedido);
        } catch (e) {
          if (semConexao(e)) {
            this.online.set(navigator.onLine);
            break;
          }
          // A API recusou (ex.: dado inválido): não adianta tentar de novo.
          this.remover(pedido.id);
          this.toast.erro(
            `${pedido.descricao}: ${mensagemDeErro(e, 'dado inválido: não foi possível enviar.')}`,
          );
        }
      }
    } finally {
      this.sincronizando.set(false);
    }
    if (enviados)
      this.toast.sucesso(
        enviados === 1
          ? 'Conexão de volta: 1 ação feita sem internet foi enviada.'
          : `Conexão de volta: ${enviados} ações feitas sem internet foram enviadas.`,
      );
  }

  private requisitar<T>(p: Pick<PedidoPendente, 'metodo' | 'caminho' | 'corpo'>): Promise<T> {
    return firstValueFrom(
      this.http.request<T>(p.metodo, `${environment.apiUrl}/${p.caminho}`, {
        body: p.metodo === 'DELETE' ? undefined : p.corpo,
      }),
    );
  }

  private enfileirar(pedido: Omit<PedidoPendente, 'id' | 'criadoEm'>): void {
    const novo: PedidoPendente = {
      ...pedido,
      id: crypto.randomUUID(),
      criadoEm: new Date().toISOString(),
    };
    this.pendentes.update((lista) => [
      ...lista.filter((p) => !pedido.substituir || p.substituir !== pedido.substituir),
      novo,
    ]);
    this.gravar();
  }

  private remover(id: string): void {
    this.pendentes.update((lista) => lista.filter((p) => p.id !== id));
    this.gravar();
  }

  private get chave(): string {
    return `lui.fila-offline.${this.matricula}`;
  }

  private ler(): PedidoPendente[] {
    try {
      const bruto = localStorage.getItem(this.chave);
      return bruto ? (JSON.parse(bruto) as PedidoPendente[]) : [];
    } catch {
      return [];
    }
  }

  private gravar(): void {
    if (!this.matricula) return;
    try {
      const lista = this.pendentes();
      if (lista.length) localStorage.setItem(this.chave, JSON.stringify(lista));
      else localStorage.removeItem(this.chave);
    } catch {
      this.toast.erro(
        'Armazenamento do aparelho cheio: não foi possível guardar a ação para enviar depois.',
      );
    }
  }
}

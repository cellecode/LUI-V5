import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import { firstValueFrom } from 'rxjs';
import {
  CanalEnvio,
  NovaTarefaAdministracao,
  PrioridadeTarefaAdministracao,
  StatusTarefaAdministracao,
  TarefaAdministracao,
} from '../models';
import { FilaOfflineService } from '../offline/fila-offline.service';
import { ToastService } from '../ui/toast.service';
import { EstadoCarga } from './colecao.store';
import { mensagemDeErro } from './erros';

/**
 * Kanban de tarefas entre tráfego e administração. O administrador cria a tarefa
 * (POST) e pode mudar a prioridade (PATCH `{ prioridade }`); o tráfego altera status e
 * "enviado via" (PATCH `{ status, enviadoVia }`).
 */
@Injectable({ providedIn: 'root' })
export class TarefasAdministracaoService {
  private readonly http = inject(HttpClient);
  private readonly toast = inject(ToastService);
  private readonly fila = inject(FilaOfflineService);
  private readonly url = `${environment.apiUrl}/tarefas-administracao`;

  readonly itens = signal<TarefaAdministracao[]>([]);
  readonly estado = signal<EstadoCarga>('ocioso');
  readonly erro = signal<string | null>(null);

  carregar(): void {
    if (this.estado() !== 'pronto') this.estado.set('carregando');
    this.http.get<TarefaAdministracao[]>(this.url).subscribe({
      next: (lista) => {
        this.itens.set(lista);
        this.estado.set('pronto');
      },
      error: (e: unknown) => {
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar as tarefas.'));
        this.estado.set('erro');
      },
    });
  }

  /** Administrador envia uma nova tarefa ao tráfego. Devolve `true` se deu certo. */
  async criar(dados: NovaTarefaAdministracao): Promise<boolean> {
    try {
      const nova = await firstValueFrom(this.http.post<TarefaAdministracao>(this.url, dados));
      this.itens.update((lista) => [...lista, nova]);
      this.toast.sucesso('Tarefa enviada ao Tráfego.');
      return true;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível enviar a tarefa.'));
      return false;
    }
  }

  async atualizar(
    id: string,
    dados: {
      status?: StatusTarefaAdministracao;
      enviadoVia?: CanalEnvio | null;
      prioridade?: PrioridadeTarefaAdministracao;
    },
  ): Promise<void> {
    const anterior = this.itens();
    // Atualização otimista: o cartão muda na hora e volta se a API recusar.
    this.itens.update((lista) => lista.map((t) => (t.id === id ? { ...t, ...dados } : t)));
    try {
      const r = await this.fila.enviar<TarefaAdministracao>({
        metodo: 'PATCH',
        caminho: `tarefas-administracao/${id}`,
        corpo: dados,
        descricao: 'Tarefa da administração alterada sem internet',
      });
      if (!r.enviado) {
        this.toast.info(
          'Sem internet: alteração salva no aparelho e enviada quando a conexão voltar.',
        );
        return;
      }
      const salva = r.resposta;
      this.itens.update((lista) => lista.map((t) => (t.id === id ? salva : t)));
    } catch (e) {
      this.itens.set(anterior);
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }
}

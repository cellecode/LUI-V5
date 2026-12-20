import { HttpClient } from '@angular/common/http';
import { computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { FilaOfflineService } from '../offline/fila-offline.service';
import { ToastService } from '../ui/toast.service';
import { mensagemDeErro } from './erros';
import { RegistroEstadoService } from './registro-estado.service';

export type EstadoCarga = 'ocioso' | 'carregando' | 'pronto' | 'erro';

/**
 * Store base para coleções vindas da API:
 * estado de carregamento, erro, cache em signal e atualizações otimistas.
 */
export abstract class ColecaoStore<T extends { id: string | number }> {
  protected readonly http = inject(HttpClient);
  protected readonly toast = inject(ToastService);
  protected readonly fila = inject(FilaOfflineService);
  protected abstract readonly recurso: string;

  readonly itens = signal<T[]>([]);
  readonly estado = signal<EstadoCarga>('ocioso');
  readonly erro = signal<string | null>(null);
  /** Momento da última carga bem-sucedida. */
  readonly sincronizadoEm = signal<Date | null>(null);
  readonly carregando = computed(() => this.estado() === 'carregando');

  constructor() {
    inject(RegistroEstadoService).registrar(() => this.limpar());
  }

  protected get url(): string {
    return `${environment.apiUrl}/${this.recurso}`;
  }

  /** Carrega a lista. Se já houver dados, atualiza em segundo plano. */
  carregar(): void {
    if (this.estado() === 'carregando') return;
    const emSegundoPlano = this.estado() === 'pronto';
    if (!emSegundoPlano) this.estado.set('carregando');
    this.erro.set(null);
    this.http.get<T[]>(this.url).subscribe({
      next: (lista) => {
        this.itens.set(lista);
        this.estado.set('pronto');
        this.sincronizadoEm.set(new Date());
      },
      error: (e: unknown) => {
        if (emSegundoPlano) return;
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar os dados.'));
        this.estado.set('erro');
      },
    });
  }

  limpar(): void {
    this.itens.set([]);
    this.estado.set('ocioso');
    this.erro.set(null);
    this.sincronizadoEm.set(null);
  }

  protected async criarNaApi<C>(dados: C, sucesso?: string): Promise<T> {
    try {
      const item = await firstValueFrom(this.http.post<T>(this.url, dados));
      this.itens.update((lista) => [...lista, item]);
      if (sucesso) this.toast.sucesso(sucesso);
      return item;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }

  /** Aplica a mudança na hora e desfaz se a API recusar. */
  protected async atualizarOtimista(
    id: T['id'],
    mudancas: Partial<T>,
    sucesso?: string,
  ): Promise<T> {
    const anterior = this.itens();
    this.itens.update((lista) => lista.map((x) => (x.id === id ? { ...x, ...mudancas } : x)));
    try {
      // Sem internet a mudança fica na tela e vai para a fila offline.
      const r = await this.fila.enviar<T>({
        metodo: 'PATCH',
        caminho: `${this.recurso}/${id}`,
        corpo: mudancas,
        descricao: 'Alteração feita sem internet',
      });
      if (!r.enviado) {
        this.toast.info(
          'Sem internet: alteração salva no aparelho e enviada quando a conexão voltar.',
        );
        return this.itens().find((x) => x.id === id)!;
      }
      const salvo = r.resposta;
      this.itens.update((lista) => lista.map((x) => (x.id === id ? salvo : x)));
      if (sucesso) this.toast.sucesso(sucesso);
      return salvo;
    } catch (e) {
      this.itens.set(anterior);
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }

  protected async removerOtimista(id: T['id'], sucesso?: string): Promise<void> {
    const anterior = this.itens();
    this.itens.update((lista) => lista.filter((x) => x.id !== id));
    try {
      const r = await this.fila.enviar({
        metodo: 'DELETE',
        caminho: `${this.recurso}/${id}`,
        corpo: null,
        descricao: 'Exclusão feita sem internet',
      });
      if (!r.enviado)
        this.toast.info(
          'Sem internet: exclusão salva no aparelho e enviada quando a conexão voltar.',
        );
      else if (sucesso) this.toast.sucesso(sucesso);
    } catch (e) {
      this.itens.set(anterior);
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }
}

import { Injectable } from '@angular/core';
import { Observable, firstValueFrom } from 'rxjs';
import { DadosRota, Rota } from '../models';
import { ColecaoStore } from './colecao.store';
import { mensagemDeErro } from './erros';

@Injectable({ providedIn: 'root' })
export class RotasService extends ColecaoStore<Rota> {
  protected readonly recurso = 'rotas';

  obter(id: string): Observable<Rota> {
    return this.http.get<Rota>(`${this.url}/${id}`);
  }

  async salvar(id: string | null, dados: DadosRota): Promise<Rota> {
    try {
      const rota = await firstValueFrom(
        id
          ? this.http.put<Rota>(`${this.url}/${id}`, dados)
          : this.http.post<Rota>(this.url, dados),
      );
      this.itens.update((lista) =>
        [...lista.filter((r) => String(r.id) !== String(rota.id)), rota].sort((a, b) =>
          a.nome.localeCompare(b.nome, 'pt-BR'),
        ),
      );
      this.toast.sucesso(id ? 'Rota atualizada.' : 'Rota criada.');
      return rota;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }

  remover(id: string): Promise<void> {
    // O id da rota na URL é texto; o da lista vem da API como número.
    const item = this.itens().find((r) => String(r.id) === String(id));
    return this.removerOtimista(item?.id ?? id, 'Rota excluída.');
  }
}

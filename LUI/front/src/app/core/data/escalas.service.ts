import { Injectable } from '@angular/core';
import { Observable, firstValueFrom } from 'rxjs';
import { Condutor, DadosEscala, Escala } from '../models';
import { ColecaoStore } from './colecao.store';
import { mensagemDeErro } from './erros';

@Injectable({ providedIn: 'root' })
export class EscalasService extends ColecaoStore<Escala> {
  protected readonly recurso = 'escalas';

  obter(id: number | string): Observable<Escala> {
    return this.http.get<Escala>(`${this.url}/${id}`);
  }

  /** Motoristas ativos para o campo "Condutor" do formulário. */
  condutores(): Observable<Condutor[]> {
    return this.http.get<Condutor[]>(`${this.url}/condutores`);
  }

  async salvar(id: number | null, dados: DadosEscala): Promise<Escala> {
    try {
      const escala = await firstValueFrom(
        id
          ? this.http.put<Escala>(`${this.url}/${id}`, dados)
          : this.http.post<Escala>(this.url, dados),
      );
      this.itens.update((lista) =>
        [...lista.filter((e) => e.id !== escala.id), escala].sort((a, b) =>
          b.data.localeCompare(a.data),
        ),
      );
      this.toast.sucesso(dados.status === 'publicada' ? 'Escala publicada.' : 'Rascunho salvo.');
      return escala;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e));
      throw e;
    }
  }

  remover(id: number): Promise<void> {
    return this.removerOtimista(id, 'Escala excluída.');
  }
}

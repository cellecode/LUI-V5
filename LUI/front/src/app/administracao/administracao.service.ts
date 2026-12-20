import { HttpClient } from '@angular/common/http';
import { Injectable, WritableSignal, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../environments/environment';
import { EstadoCarga } from '../core/data/colecao.store';
import { mensagemDeErro } from '../core/data/erros';
import { RegistroEstadoService } from '../core/data/registro-estado.service';
import { AlertaAcidente, Funcionario, NovoFuncionario } from '../core/models';
import { ToastService } from '../core/ui/toast.service';

/**
 * Estado da área de administração, sempre vindo da API:
 *
 * | Método | Rota | Uso |
 * | --- | --- | --- |
 * | GET / POST | `/funcionarios` | lista e cadastro de funcionários |
 * | PATCH | `/funcionarios/:id` | `{ ativo }` libera ou bloqueia o acesso |
 * | GET | `/acidentes` | acidentes informados pelos motoristas |
 * | PATCH | `/acidentes/:id` | `{ ciente }` confirma ciência |
 *
 * As tarefas enviadas ao tráfego ficam em `TarefasAdministracaoService`.
 */
@Injectable({ providedIn: 'root' })
export class AdministracaoService {
  private readonly http = inject(HttpClient);
  private readonly toast = inject(ToastService);
  private readonly url = environment.apiUrl;

  readonly funcionarios = signal<Funcionario[]>([]);
  readonly estadoFuncionarios = signal<EstadoCarga>('ocioso');
  readonly acidentes = signal<AlertaAcidente[]>([]);
  readonly estadoAcidentes = signal<EstadoCarga>('ocioso');
  readonly erro = signal<string | null>(null);

  readonly acidentesPendentes = computed(() => this.acidentes().filter((a) => !a.ciente).length);

  constructor() {
    // Ao sair da conta, nada fica em memória para o próximo usuário.
    inject(RegistroEstadoService).registrar(() => {
      this.funcionarios.set([]);
      this.acidentes.set([]);
      this.estadoFuncionarios.set('ocioso');
      this.estadoAcidentes.set('ocioso');
    });
  }

  carregarFuncionarios(): void {
    if (this.estadoFuncionarios() !== 'pronto') this.estadoFuncionarios.set('carregando');
    this.http.get<Funcionario[]>(`${this.url}/funcionarios`).subscribe({
      next: (lista) => {
        this.funcionarios.set(lista);
        this.estadoFuncionarios.set('pronto');
      },
      error: (e: unknown) => {
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar os funcionários.'));
        this.estadoFuncionarios.set('erro');
      },
    });
  }

  carregarAcidentes(): void {
    if (this.estadoAcidentes() !== 'pronto') this.estadoAcidentes.set('carregando');
    this.http.get<AlertaAcidente[]>(`${this.url}/acidentes`).subscribe({
      next: (lista) => {
        this.acidentes.set(lista);
        this.estadoAcidentes.set('pronto');
      },
      error: (e: unknown) => {
        this.erro.set(mensagemDeErro(e, 'Não foi possível carregar os alertas.'));
        this.estadoAcidentes.set('erro');
      },
    });
  }

  /** Cadastra o funcionário na API. Devolve `true` se deu certo. */
  async adicionarFuncionario(dados: NovoFuncionario): Promise<boolean> {
    try {
      const novo = await firstValueFrom(
        this.http.post<Funcionario>(`${this.url}/funcionarios`, dados),
      );
      this.funcionarios.update((itens) => [...itens, novo]);
      this.toast.sucesso(`${novo.nome} cadastrado(a).`);
      return true;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível cadastrar o funcionário.'));
      return false;
    }
  }

  async alternarAcesso(id: number): Promise<void> {
    const atual = this.funcionarios().find((f) => f.id === id);
    if (!atual) return;
    await this.patch(this.funcionarios, `funcionarios/${id}`, id, { ativo: !atual.ativo });
  }

  async alternarCiencia(id: string): Promise<void> {
    const atual = this.acidentes().find((a) => a.id === id);
    if (!atual) return;
    await this.patch(this.acidentes, `acidentes/${id}`, id, { ciente: !atual.ciente });
  }

  /** Atualização otimista: muda na hora e desfaz se a API recusar. */
  private async patch<T extends { id: number | string }>(
    lista: WritableSignal<T[]>,
    caminho: string,
    id: T['id'],
    mudancas: Partial<T>,
  ): Promise<void> {
    const anterior = lista();
    lista.update((itens) => itens.map((x) => (x.id === id ? { ...x, ...mudancas } : x)));
    try {
      const salvo = await firstValueFrom(this.http.patch<T>(`${this.url}/${caminho}`, mudancas));
      lista.update((itens) => itens.map((x) => (x.id === id ? salvo : x)));
    } catch (e) {
      lista.set(anterior);
      this.toast.erro(mensagemDeErro(e));
    }
  }
}

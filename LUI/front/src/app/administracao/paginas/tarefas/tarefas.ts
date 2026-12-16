import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import {
  LucideArrowDownToLine,
  LucideArrowUpRight,
  LucideCalendarDays,
  LucidePlus,
  LucideSend,
  LucideX,
} from '@lucide/angular';
import { TarefasAdministracaoService } from '../../../core/data/tarefas-administracao.service';
import { CanalEnvio } from '../../../core/models';
import {
  COLUNAS_RECEBIDAS,
  COR_PRIORIDADE,
  ORDEM_PRIORIDADE,
  Prioridade,
  StatusTarefaRecebida,
  dataBr,
} from '../../dados-admin';
import { CabecalhoSecao } from '../../ui/cabecalho-secao';
import { LuiButton, LuiInput, LuiLabel, LuiTextarea } from '../../ui/ui';

@Component({
  selector: 'lui-tarefas',
  imports: [
    CabecalhoSecao,
    LuiButton,
    LuiInput,
    LuiLabel,
    LuiTextarea,
    LucideArrowDownToLine,
    LucideArrowUpRight,
    LucideCalendarDays,
    LucidePlus,
    LucideSend,
    LucideX,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tarefas.html',
})
export class Tarefas {
  /**
   * Tarefas trocadas com o tráfego (GET /tarefas-administracao). As mesmas tarefas aparecem
   * nos dois quadros: por prioridade (saída, editável aqui) e por andamento (entrada,
   * atualizado pelo tráfego).
   */
  protected readonly recebidas = inject(TarefasAdministracaoService);
  protected readonly enviando = signal(false);
  protected readonly ordenadas = computed(() =>
    [...this.recebidas.itens()].sort(
      (a, b) => ORDEM_PRIORIDADE.indexOf(a.prioridade) - ORDEM_PRIORIDADE.indexOf(b.prioridade),
    ),
  );

  constructor() {
    this.recebidas.carregar();
  }

  protected canal(via: CanalEnvio | null): string {
    return via === 'email' ? 'E-mail' : via === 'whatsapp' ? 'WhatsApp' : 'Não informado';
  }

  protected readonly colunasEnviadas = ORDEM_PRIORIDADE;
  protected readonly colunasRecebidas = COLUNAS_RECEBIDAS;
  protected readonly cor = COR_PRIORIDADE;
  /** Mesmas cores do status nas "Prioridades do gestor": cinza, azul e verde. */
  protected readonly corStatus: Record<StatusTarefaRecebida, string> = {
    Solicitadas: '#94a3b8',
    'Em andamento': '#60a5fa',
    Concluídas: '#34d399',
  };

  protected readonly mostrarForm = signal(false);
  protected readonly arrastandoId = signal<string | null>(null);
  protected readonly form = signal({
    name: '',
    deadline: '',
    notes: '',
    priority: 'Urgente' as Prioridade,
  });

  protected alternarForm(): void {
    this.mostrarForm.update((valor) => !valor);
  }

  protected definirCampo(chave: 'name' | 'deadline' | 'notes', evento: Event): void {
    const valor = (evento.target as HTMLInputElement | HTMLTextAreaElement).value;
    this.form.update((atual) => ({ ...atual, [chave]: valor }));
  }

  protected definirPrioridade(priority: Prioridade): void {
    this.form.update((atual) => ({ ...atual, priority }));
  }

  protected async enviar(): Promise<void> {
    const { name, deadline, notes, priority } = this.form();
    if (!name.trim() || !deadline || this.enviando()) return;
    this.enviando.set(true);
    const ok = await this.recebidas.criar({
      nome: name.trim(),
      prazo: dataBr(deadline),
      observacao: notes.trim(),
      prioridade: priority,
    });
    this.enviando.set(false);
    if (!ok) return;
    this.form.set({ name: '', deadline: '', notes: '', priority: 'Urgente' });
    this.mostrarForm.set(false);
  }

  protected contarEnviadas(coluna: Prioridade): number {
    return this.recebidas.itens().filter((t) => t.prioridade === coluna).length;
  }

  protected contarRecebidas(coluna: StatusTarefaRecebida): number {
    return this.recebidas.itens().filter((t) => t.status === coluna).length;
  }

  protected soltarEnviada(coluna: Prioridade): void {
    const id = this.arrastandoId();
    const tarefa = this.recebidas.itens().find((t) => t.id === id);
    if (tarefa && tarefa.prioridade !== coluna)
      this.recebidas.atualizar(tarefa.id, { prioridade: coluna }).catch(() => undefined);
    this.arrastandoId.set(null);
  }
}

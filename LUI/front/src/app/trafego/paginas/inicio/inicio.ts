import { CdkDrag, CdkDragDrop, CdkDropList, CdkDropListGroup } from '@angular/cdk/drag-drop';
import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { COR_MEDALHA, faixaTop } from '../../../core/data/pontuacao';
import { RankingService } from '../../../core/data/ranking.service';
import { PrioridadesService, TarefasService } from '../../../core/data/tarefas.service';
import {
  CanalEnvio,
  NivelPrioridade,
  Prioridade,
  StatusEnvioPrioridade,
  StatusTarefa,
  Tarefa,
} from '../../../core/models';
import { ConfirmacaoService } from '../../../core/ui/confirmacao.service';
import { ToastService } from '../../../core/ui/toast.service';
import { CabecalhoPagina } from '../../../shared/ui/cabecalho-pagina';
import { Dialogo } from '../../../shared/ui/dialogo';
import { EstadoErro, EstadoVazio, Esqueleto } from '../../../shared/ui/estados';
import { Autofoco } from '../../../shared/ui/autofoco';
import { Icone, NomeIcone } from '../../../icones';
import { CdkMenu, CdkMenuItem, CdkMenuTrigger } from '@angular/cdk/menu';
import { dataLocal, hojeISO, situacaoPrazo } from '../../../shared/util/datas';

interface ColunaTarefa {
  status: StatusTarefa;
  titulo: string;
  cor: string;
  fundo: string;
}

@Component({
  selector: 'lui-dashboard',
  imports: [
    RouterLink,
    ReactiveFormsModule,
    DatePipe,
    CdkDropListGroup,
    CdkDropList,
    CdkDrag,
    CabecalhoPagina,
    Dialogo,
    EstadoErro,
    EstadoVazio,
    Esqueleto,
    Icone,
    Autofoco,
    CdkMenu,
    CdkMenuItem,
    CdkMenuTrigger,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './inicio.html',
})
export class InicioTrafego {
  protected readonly auth = inject(AuthService);
  protected readonly tarefas = inject(TarefasService);
  protected readonly prioridades = inject(PrioridadesService);
  private readonly confirmacao = inject(ConfirmacaoService);
  private readonly toast = inject(ToastService);
  private readonly ranking = inject(RankingService);

  /** Selo do ranking do mês: Top 100 → Top 1 (troféu ouro, prata e bronze no top 3). */
  protected readonly selo = computed((): { rotulo: string; icone: NomeIcone; cor: string } => {
    const eu = this.ranking.rankings().trafego?.itens.find((i) => i.eu);
    const faixa = faixaTop(eu?.posicao ?? null, eu?.pontos ?? 0);
    const azul = 'var(--tm-info-2)';
    if (faixa)
      return {
        rotulo: faixa.rotulo,
        icone: faixa.medalha ? 'Trophy' : 'Star',
        cor: faixa.medalha ? COR_MEDALHA[faixa.medalha] : azul,
      };
    if (eu && eu.pontos > 0)
      return { rotulo: `${eu.posicao}º no ranking`, icone: 'Star', cor: azul };
    return { rotulo: 'Ranking do mês', icone: 'Star', cor: azul };
  });

  protected readonly colunas: ColunaTarefa[] = [
    {
      status: 'pendente',
      titulo: 'Pendente',
      cor: 'var(--tm-ambar-2)',
      fundo: 'color-mix(in srgb, var(--tm-ambar-2) 6%, transparent)',
    },
    {
      status: 'progresso',
      titulo: 'Em andamento',
      cor: 'var(--tm-info)',
      fundo: 'color-mix(in srgb, var(--tm-info) 6%, transparent)',
    },
    {
      status: 'concluido',
      titulo: 'Concluído',
      cor: 'var(--tm-verde)',
      fundo: 'color-mix(in srgb, var(--tm-verde) 6%, transparent)',
    },
  ];
  protected readonly niveis: { nivel: NivelPrioridade; titulo: string; cor: string }[] = [
    { nivel: 'imediato', titulo: 'Imediato', cor: 'var(--tm-perigo)' },
    { nivel: 'urgente', titulo: 'Urgente', cor: 'var(--tm-laranja)' },
    { nivel: 'secundario', titulo: 'Secundário', cor: 'var(--tm-ciano)' },
  ];

  protected readonly porStatus = computed(() => {
    const grupos: Record<StatusTarefa, Tarefa[]> = { pendente: [], progresso: [], concluido: [] };
    for (const t of [...this.tarefas.itens()].sort((a, b) => a.prazo.localeCompare(b.prazo)))
      grupos[t.status].push(t);
    return grupos;
  });

  protected readonly atalhos = [
    { rota: '/frota', rotulo: 'Status da frota', icone: 'Truck' },
    { rota: '/historico', rotulo: 'Histórico', icone: 'Route' },
    { rota: '/escalas', rotulo: 'Escala operacional', icone: 'CalendarDays' },
  ];

  // ─── Formulário de tarefa (criar/editar) ───
  protected readonly dialogoAberto = signal(false);
  protected readonly editando = signal<Tarefa | null>(null);
  protected readonly salvando = signal(false);
  protected readonly form = inject(NonNullableFormBuilder).group({
    titulo: ['', [Validators.required, Validators.maxLength(120)]],
    responsavel: ['', [Validators.required, Validators.maxLength(60)]],
    prazo: [hojeISO(), Validators.required],
  });

  constructor() {
    this.tarefas.carregar();
    this.prioridades.carregar();
    this.ranking.carregar('trafego');
  }

  protected situacao = situacaoPrazo;
  protected dataLocal = dataLocal;

  // ─── Responsável das prioridades (editável pelo setor) ───
  protected readonly prioridadeEmEdicao = signal<number | null>(null);
  protected readonly salvandoResponsavel = signal(false);

  /** Nomes já usados, sugeridos no campo de responsável. */
  protected readonly sugestoesResponsavel = computed(() =>
    [
      ...new Set([
        ...this.tarefas.itens().map((t) => t.responsavel),
        ...this.prioridades.itens().map((p) => p.responsavel),
      ]),
    ]
      .filter(Boolean)
      .sort((a, b) => a.localeCompare(b, 'pt-BR')),
  );

  protected editarResponsavel(p: Prioridade): void {
    this.prioridadeEmEdicao.set(p.id);
  }

  protected async salvarResponsavel(p: Prioridade, valor: string): Promise<void> {
    const responsavel = valor.trim();
    if (!responsavel || responsavel === p.responsavel) {
      this.prioridadeEmEdicao.set(null);
      return;
    }
    this.salvandoResponsavel.set(true);
    try {
      await this.prioridades.definirResponsavel(p.id, responsavel);
      this.prioridadeEmEdicao.set(null);
    } catch {
      // erro exibido em toast; mantém o campo aberto
    } finally {
      this.salvandoResponsavel.set(false);
    }
  }

  // ─── Entregue via e status das prioridades ───
  protected readonly canais: { valor: CanalEnvio; rotulo: string }[] = [
    { valor: 'email', rotulo: 'E-mail' },
    { valor: 'whatsapp', rotulo: 'WhatsApp' },
  ];

  protected readonly statusEnvio: {
    valor: StatusEnvioPrioridade;
    rotulo: string;
    acao: string;
    cor: string;
    icone: NomeIcone;
  }[] = [
    {
      valor: 'pendente',
      rotulo: 'Pendente',
      acao: 'Marcar como pendente',
      cor: 'var(--tm-cinza)',
      icone: 'Clock',
    },
    {
      valor: 'em-andamento',
      rotulo: 'Em andamento',
      acao: 'Marcar como em andamento',
      cor: 'var(--tm-info)',
      icone: 'RefreshCw',
    },
    {
      valor: 'concluido',
      rotulo: 'Concluído',
      acao: 'Marcar como concluído',
      cor: 'var(--tm-verde)',
      icone: 'CheckCircle',
    },
  ];

  protected statusDe(p: Prioridade) {
    return this.statusEnvio.find((s) => s.valor === (p.statusEnvio ?? 'pendente'))!;
  }

  protected mudarEntregueVia(p: Prioridade, evento: Event): void {
    const select = evento.target as HTMLSelectElement;
    const via = (select.value || null) as CanalEnvio | null;
    if (via === (p.entregueVia ?? null)) return;
    if (!via && p.statusEnvio === 'concluido') {
      this.toast.erro('Uma prioridade concluída precisa de "Entregue via". Mude o status antes.');
      select.value = p.entregueVia ?? '';
      return;
    }
    void this.prioridades.definirEntregueVia(p.id, via).catch(() => {
      select.value = p.entregueVia ?? '';
    });
  }

  protected definirStatus(p: Prioridade, novo: StatusEnvioPrioridade): void {
    if (novo === (p.statusEnvio ?? 'pendente')) return;
    if (novo === 'concluido' && !p.entregueVia) {
      this.toast.erro(
        `Escolha em "Entregue via" (e-mail ou WhatsApp) antes de concluir “${p.titulo}”.`,
      );
      return;
    }
    void this.prioridades.definirStatusEnvio(p.id, novo).catch(() => undefined);
  }

  protected prioridadesDo(nivel: NivelPrioridade) {
    return this.prioridades.itens().filter((p) => p.nivel === nivel);
  }

  protected soltar(evento: CdkDragDrop<StatusTarefa, StatusTarefa, Tarefa>): void {
    if (evento.previousContainer === evento.container) return;
    if (evento.item.data.status === 'concluido') return;
    void this.tarefas.mover(evento.item.data.id, evento.container.data).catch(() => undefined);
  }

  protected mover(tarefa: Tarefa, evento: Event): void {
    const select = evento.target as HTMLSelectElement;
    // Tarefa concluída não muda mais de status.
    if (tarefa.status === 'concluido') {
      select.value = tarefa.status;
      return;
    }
    const status = select.value as StatusTarefa;
    void this.tarefas.mover(tarefa.id, status).catch(() => undefined);
  }

  protected abrirNova(): void {
    this.editando.set(null);
    this.form.reset({ titulo: '', responsavel: '', prazo: hojeISO() });
    this.dialogoAberto.set(true);
  }

  protected abrirEdicao(tarefa: Tarefa): void {
    this.editando.set(tarefa);
    this.form.reset({
      titulo: tarefa.titulo,
      responsavel: tarefa.responsavel,
      prazo: tarefa.prazo,
    });
    this.dialogoAberto.set(true);
  }

  protected async salvar(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.salvando.set(true);
    try {
      const dados = this.form.getRawValue();
      const alvo = this.editando();
      if (alvo) await this.tarefas.editar(alvo.id, dados);
      else await this.tarefas.criar(dados);
      this.dialogoAberto.set(false);
    } catch {
      // erro já exibido em toast; mantém o diálogo aberto para correção
    } finally {
      this.salvando.set(false);
    }
  }

  protected async excluir(tarefa: Tarefa): Promise<void> {
    const ok = await this.confirmacao.perguntar({
      titulo: 'Excluir tarefa?',
      mensagem: `“${tarefa.titulo}” será removida da demanda do dia.`,
      confirmar: 'Excluir',
      perigo: true,
    });
    if (ok) await this.tarefas.remover(tarefa.id).catch(() => undefined);
  }

  protected invalido(campo: 'titulo' | 'responsavel' | 'prazo'): boolean {
    const c = this.form.controls[campo];
    return c.invalid && c.touched;
  }
}

import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../auth/auth.service';
import { FilaOfflineService } from '../offline/fila-offline.service';
import {
  FimJornada,
  NovaJornada,
  Operacao,
  PontosGanhos,
  StatusChecklistItem,
  TipoAlerta,
  TipoDefeito,
  Usuario,
  Viagem,
} from '../models';
import { ToastService } from '../ui/toast.service';
import { mensagemDeErro } from './erros';
import { itensDaEtapa } from './checklist-viagem';
import { limparAgentes } from './escala-motorista';
import { MinhaEscalaService } from './minha-escala.service';
import { pontosDaJornada } from './pontuacao';
import { RegistroEstadoService } from './registro-estado.service';

export type { PontoColeta } from '../models';

export const TIPOS_DEFEITO: { id: TipoDefeito; label: string }[] = [
  { id: 'mecanica', label: 'Mecânica' },
  { id: 'eletrica', label: 'Elétrica' },
  { id: 'hidraulico', label: 'Hidráulico' },
  { id: 'lataria', label: 'Lataria' },
  { id: 'outro', label: 'Outro' },
];

export const ETAPAS = ['Check-in', 'Bafômetro', 'Checklist', 'Coleta', 'Retorno', 'Manutenção'];
/** Índices das etapas usadas nas regras de navegação. */
export const ETAPA_COLETA = 3;
export const ETAPA_RETORNO = 4;

export interface EstadoPonto {
  coletado: boolean;
  /** data URL reduzida da foto da caçamba */
  foto: string | null;
  observacao: string;
}

export interface EstadoJornada {
  etapa: number;
  /** Nome do comprovante do bafômetro. */
  bafometro: string | null;
  /** O próprio comprovante (data URL), para o motorista conferir e baixar o que anexou. */
  bafometroArquivo: string | null;
  entrada: Record<string, StatusChecklistItem>;
  pontos: Record<number, EstadoPonto>;
  retorno: Record<string, StatusChecklistItem>;
  /** Observação opcional no fim do checklist de saída. */
  obsEntrada: string;
  tiposDefeito: TipoDefeito[];
  descricaoDefeito: string;
  /** Peso coletado na viagem, em kg, informado no checklist de retorno. */
  pesoColetadoKg: number | null;
}

export interface ResumoJornada {
  xpGanho: number;
  xpTotal: number;
  pontos: number;
  /** Total de pontos de coleta da rota. */
  totalPontos: number;
  duracao: string;
  defeitos: number;
  /** Pontos do ranking ganhos nesta jornada, regra por regra. */
  ganhos: PontosGanhos[];
  /** Finalizada sem internet: será enviada ao tráfego quando a conexão voltar. */
  pendenteEnvio: boolean;
}

interface RespostaFinalizar {
  operacao: Operacao;
  usuario: Usuario;
  pontos: PontosGanhos[];
}

/** yyyy-mm-dd no horário local (a equipe salva vale só no dia). */
const hojeLocal = () => {
  const d = new Date();
  const p = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
};

const vazio = (): EstadoJornada => ({
  etapa: 0,
  bafometro: null,
  bafometroArquivo: null,
  entrada: {},
  pontos: {},
  retorno: {},
  obsEntrada: '',
  tiposDefeito: [],
  descricaoDefeito: '',
  pesoColetadoKg: null,
});

/** Maior peso aceito numa viagem (kg); igual ao limite da API. */
export const PESO_MAXIMO_KG = 100_000;

/** Peso válido para finalizar: número maior que zero e dentro do limite. */
export const pesoValido = (kg: number | null | undefined): kg is number =>
  typeof kg === 'number' && Number.isFinite(kg) && kg > 0 && kg <= PESO_MAXIMO_KG;

const respondidos = (lista: 'entrada' | 'retorno', r: Record<string, StatusChecklistItem>) =>
  itensDaEtapa(lista).every((i) => r[i.id] != null);

function duracao(inicioIso: string | undefined): string {
  if (!inicioIso) return '—';
  const min = Math.max(1, Math.round((Date.now() - new Date(inicioIso).getTime()) / 60000));
  return min >= 60
    ? `${Math.floor(min / 60)}h ${String(min % 60).padStart(2, '0')}m`
    : `${min} min`;
}

/**
 * Jornada do motorista: check-in, checklists, coleta e encerramento.
 * O progresso é enviado ao tráfego (Operação) a cada ponto coletado; ao finalizar, o tráfego
 * recebe a viagem no histórico e, se houver defeito, ela aparece em Requerimentos de manutenção.
 */
@Injectable({ providedIn: 'root' })
export class JornadaService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly fila = inject(FilaOfflineService);
  private readonly minhaEscala = inject(MinhaEscalaService);

  /**
   * Equipe da coleta: nomes dos agentes que estão com o motorista, digitados por ele no
   * check-in. A equipe muda todo dia: vale só para a viagem atual, vai para o histórico ao
   * finalizar e então é zerada (uma equipe salva em outro dia também é descartada).
   */
  readonly equipe = signal<string[]>([]);
  private readonly url = environment.apiUrl;

  readonly operacao = signal<Operacao | null>(null);
  readonly estado = signal<EstadoJornada>(vazio());
  readonly carregando = signal(false);
  readonly enviando = signal(false);
  readonly resumo = signal<ResumoJornada | null>(null);
  /** Viagens concluídas pelo próprio motorista (mais recentes primeiro). */
  readonly historico = signal<Viagem[]>([]);
  private pronto = false;

  readonly emAndamento = computed(() => this.operacao() !== null);
  /**
   * Pontos de coleta da rota, enviados pelo servidor junto com a jornada
   * (`Operacao.pontosColeta`). Caminhão, rota e horários vêm da escala publicada.
   */
  readonly pontosRota = computed(() => this.operacao()?.pontosColeta ?? []);
  readonly pontosColetados = computed(
    () => this.pontosRota().filter((p) => this.estado().pontos[p.id]?.coletado).length,
  );
  readonly defeitos = computed(() => {
    const e = this.estado();
    const lista: { id: string; label: string; origem: 'entrada' | 'retorno' }[] = [];
    const vistos = new Set<string>();
    for (const origem of ['entrada', 'retorno'] as const) {
      for (const item of itensDaEtapa(origem)) {
        if (e[origem][item.id] === 'defeito' && !vistos.has(item.id)) {
          vistos.add(item.id);
          lista.push({ id: item.id, label: item.pergunta, origem });
        }
      }
    }
    return lista;
  });
  readonly podeAvancar = computed(() => {
    const e = this.estado();
    switch (e.etapa) {
      case 0:
        return this.emAndamento();
      case 1:
        return e.bafometro !== null;
      case 2:
        return respondidos('entrada', e.entrada);
      case 3:
        return this.pontosColetados() === this.pontosRota().length;
      case 4:
        return respondidos('retorno', e.retorno) && pesoValido(e.pesoColetadoKg);
      default:
        // Manutenção: sem bloqueio (como no app do motorista original).
        return true;
    }
  });

  constructor() {
    inject(RegistroEstadoService).registrar(() => {
      this.operacao.set(null);
      this.estado.set(vazio());
      this.resumo.set(null);
      this.historico.set([]);
      this.pronto = false;
    });
    // Cada motorista tem a própria equipe guardada no aparelho.
    effect(() => {
      const matricula = this.auth.usuario()?.matricula;
      this.equipe.set(matricula ? this.lerEquipe(matricula) : []);
    });
    // Guarda o andamento da jornada para não perder o preenchimento ao recarregar a página.
    effect(() => {
      const estado = this.estado();
      const op = this.operacao();
      if (this.pronto && op) this.guardar(estado, op);
    });

    // Respostas de ações feitas sem internet, recebidas quando a conexão volta.
    this.fila.aoEnviar<Operacao>('jornada-checkin', (op) => this.receberOperacao(op));
    this.fila.aoEnviar<Operacao>('jornada-progresso', (op) => this.receberOperacao(op));
    this.fila.aoEnviar<RespostaFinalizar>('jornada-finalizar', (r) => {
      this.auth.atualizarUsuario(r.usuario);
      this.carregarHistorico();
    });
    this.fila.aoEnviar<{ operacao: Operacao | null }>('jornada-alerta', (r) => {
      if (r.operacao) this.receberOperacao(r.operacao);
    });
  }

  /** Atualiza a jornada aberta com a versão do servidor (se ainda for a mesma). */
  private receberOperacao(op: Operacao): void {
    const atual = this.operacao();
    if (atual && atual.id === op.id && op.status !== 'concluido') this.operacao.set(op);
  }

  /** O motorista registra (ou corrige) os agentes da equipe; vale para a viagem atual. */
  definirEquipe(nomes: string[]): void {
    const equipe = limparAgentes(nomes);
    this.equipe.set(equipe);
    try {
      if (equipe.length)
        localStorage.setItem(
          this.chaveEquipe,
          JSON.stringify({ data: hojeLocal(), nomes: equipe }),
        );
      else localStorage.removeItem(this.chaveEquipe);
    } catch {
      // Sem espaço: a equipe segue só em memória até o fim da jornada.
    }
  }

  private get chaveEquipe(): string {
    return `lui.jornada.equipe.${this.auth.usuario()?.matricula ?? ''}`;
  }

  private lerEquipe(matricula: string): string[] {
    try {
      const salvo = JSON.parse(
        localStorage.getItem(`lui.jornada.equipe.${matricula}`) ?? 'null',
      ) as {
        data?: string;
        nomes?: unknown;
      } | null;
      return salvo?.data === hojeLocal() ? limparAgentes(salvo.nomes) : [];
    } catch {
      return [];
    }
  }

  private get chaveSalva(): string {
    return `lui.jornada.${this.auth.usuario()?.matricula ?? ''}`;
  }

  /** Operação aberta guardada junto, para continuar a jornada sem internet. */
  private get chaveOperacao(): string {
    return `lui.jornada.op.${this.auth.usuario()?.matricula ?? ''}`;
  }

  private guardar(estado: EstadoJornada, op: Operacao): void {
    try {
      localStorage.setItem(this.chaveSalva, JSON.stringify(estado));
      localStorage.setItem(this.chaveOperacao, JSON.stringify(op));
    } catch {
      // Armazenamento cheio: a jornada segue só em memória.
    }
  }

  private esquecerSalvo(): void {
    localStorage.removeItem(this.chaveSalva);
    localStorage.removeItem(this.chaveOperacao);
  }

  private lerSalvo(): EstadoJornada | null {
    try {
      const bruto = localStorage.getItem(this.chaveSalva);
      return bruto ? { ...vazio(), ...(JSON.parse(bruto) as EstadoJornada) } : null;
    } catch {
      return null;
    }
  }

  private lerOperacaoSalva(): Operacao | null {
    try {
      const bruto = localStorage.getItem(this.chaveOperacao);
      return bruto ? (JSON.parse(bruto) as Operacao) : null;
    } catch {
      return null;
    }
  }

  /** Busca a jornada aberta no servidor e restaura o preenchimento salvo. */
  async carregar(): Promise<void> {
    this.carregando.set(true);
    try {
      // Com ações na fila, o servidor ainda não sabe de tudo: vale o que está no aparelho.
      const offline = !this.fila.online() || this.fila.quantidade() > 0;
      const op = offline
        ? this.lerOperacaoSalva()
        : await firstValueFrom(this.http.get<Operacao | null>(`${this.url}/minha-jornada`));
      this.operacao.set(op);
      if (op) this.estado.set(this.lerSalvo() ?? { ...vazio(), etapa: 1 });
      else {
        this.estado.set(vazio());
        this.esquecerSalvo();
      }
      this.pronto = true;
    } catch (e) {
      const salva = this.lerOperacaoSalva();
      if (e instanceof HttpErrorResponse && e.status === 0 && salva) {
        this.operacao.set(salva);
        this.estado.set(this.lerSalvo() ?? { ...vazio(), etapa: 1 });
        this.pronto = true;
      } else {
        this.toast.erro(mensagemDeErro(e, 'Não foi possível carregar sua jornada.'));
      }
    } finally {
      this.carregando.set(false);
    }
  }

  carregarHistorico(): void {
    this.http.get<Viagem[]>(`${this.url}/minhas-viagens`).subscribe({
      next: (lista) => this.historico.set(lista),
      error: () => undefined,
    });
  }

  /** Viagem completa (checklist e fotos) — a API só devolve se for do próprio motorista. */
  obterViagem(id: string): Promise<Viagem> {
    return firstValueFrom(
      this.http.get<Viagem>(`${this.url}/minhas-viagens/${encodeURIComponent(id)}`),
    );
  }

  /** Atualização silenciosa (ex.: o tráfego resolveu um alerta). */
  atualizarOperacao(): void {
    if (!this.fila.online() || this.fila.quantidade() > 0) return;
    this.http.get<Operacao | null>(`${this.url}/minha-jornada`).subscribe({
      next: (op) => {
        if (op && this.operacao()) this.operacao.set(op);
      },
      error: () => undefined,
    });
  }

  async fazerCheckin(): Promise<void> {
    if (this.emAndamento() || this.enviando()) return;
    this.enviando.set(true);
    try {
      // Veículo, rota e horários vêm da linha do motorista na escala publicada pelo tráfego.
      const daEscala = this.minhaEscala.novaJornada();
      if (!daEscala) {
        this.toast.erro('Você ainda não está em uma escala publicada. Fale com o tráfego.');
        return;
      }
      // Id e horário gerados no aparelho: o check-in vale mesmo se for enviado depois.
      const corpo: NovaJornada = {
        ...daEscala,
        id: `o-${crypto.randomUUID()}`,
        iniciadaEm: new Date().toISOString(),
      };
      const r = await this.fila.enviar<Operacao>({
        metodo: 'POST',
        caminho: 'jornadas',
        corpo,
        descricao: 'Check-in',
        tipo: 'jornada-checkin',
      });
      const u = this.auth.usuario();
      const op: Operacao = r.enviado
        ? r.resposta
        : {
            id: corpo.id!,
            placa: corpo.placa,
            tipoVeiculo: corpo.tipoVeiculo,
            motorista: u?.nome ?? '',
            rota: corpo.rota,
            horario: corpo.horario,
            horarioRetorno: corpo.horarioRetorno,
            status: 'checkin',
            alerta: null,
            progresso: 0,
            matriculaMotorista: u?.matricula,
            iniciadaEm: corpo.iniciadaEm,
          };
      if (!r.enviado)
        this.toast.info(
          'Sem internet: check-in salvo no aparelho. O tráfego recebe quando a conexão voltar.',
        );
      this.operacao.set(op);
      this.estado.set(vazio());
      this.pronto = true;
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível fazer o check-in.'));
    } finally {
      this.enviando.set(false);
    }
  }

  private mudar(parcial: Partial<EstadoJornada>): void {
    this.estado.update((e) => ({ ...e, ...parcial }));
  }

  avancar(): void {
    this.mudar({ etapa: Math.min(this.estado().etapa + 1, ETAPAS.length - 1) });
  }

  /**
   * Depois que a coleta (com as fotos da caçamba) foi concluída, a jornada não volta
   * mais para as etapas anteriores ao checklist de retorno.
   */
  readonly etapaMinima = computed(() => (this.estado().etapa >= ETAPA_RETORNO ? ETAPA_RETORNO : 0));

  voltar(): void {
    this.mudar({ etapa: Math.max(this.estado().etapa - 1, this.etapaMinima()) });
  }

  /**
   * Chamado quando o motorista sai da jornada pelo atalho "Início": se a coleta já foi
   * concluída, a jornada fica parada no checklist de retorno para quando ele voltar.
   */
  sairParaInicio(): void {
    if (this.estado().etapa === ETAPA_COLETA && this.podeAvancar()) this.avancar();
  }

  definirBafometro(nome: string, arquivo: string | null): void {
    this.mudar({ bafometro: nome, bafometroArquivo: arquivo });
  }

  responder(lista: 'entrada' | 'retorno', id: string, valor: StatusChecklistItem): void {
    this.mudar({ [lista]: { ...this.estado()[lista], [id]: valor } });
  }

  definirFoto(pontoId: number, foto: string): void {
    this.mudarPonto(pontoId, { foto });
  }

  definirObservacao(pontoId: number, observacao: string): void {
    this.mudarPonto(pontoId, { observacao });
  }

  alternarColeta(pontoId: number): void {
    const atual = this.estado().pontos[pontoId];
    this.mudarPonto(pontoId, { coletado: !atual?.coletado });
    this.sincronizarProgresso();
  }

  /** Substitui o checklist inteiro (os passos emitem o objeto completo). */
  definirChecklist(
    lista: 'entrada' | 'retorno',
    valor: Record<string, StatusChecklistItem | null>,
  ): void {
    const limpo: Record<string, StatusChecklistItem> = {};
    for (const [id, v] of Object.entries(valor)) if (v) limpo[id] = v;
    this.mudar({ [lista]: limpo });
  }

  definirObservacaoSaida(texto: string): void {
    this.mudar({ obsEntrada: texto });
  }

  /** Recebe o conjunto de pontos coletados e informa o progresso ao tráfego. */
  definirColetados(ids: Set<number>): void {
    const pontos = { ...this.estado().pontos };
    for (const p of this.pontosRota()) {
      const atual = pontos[p.id] ?? { coletado: false, foto: null, observacao: '' };
      pontos[p.id] = { ...atual, coletado: ids.has(p.id) };
    }
    this.mudar({ pontos });
    this.sincronizarProgresso();
  }

  definirFotos(fotos: Record<number, string>): void {
    for (const [id, foto] of Object.entries(fotos)) {
      if (this.estado().pontos[+id]?.foto !== foto) this.definirFoto(+id, foto);
    }
  }

  definirObservacoes(obs: Record<number, string>): void {
    for (const [id, texto] of Object.entries(obs)) {
      if ((this.estado().pontos[+id]?.observacao ?? '') !== texto)
        this.definirObservacao(+id, texto);
    }
  }

  /** Marca ou desmarca um tipo de defeito (o motorista pode escolher vários). */
  alternarTipoDefeito(tipo: TipoDefeito): void {
    const atuais = this.estado().tiposDefeito ?? [];
    this.mudar({
      tiposDefeito: atuais.includes(tipo) ? atuais.filter((t) => t !== tipo) : [...atuais, tipo],
    });
  }

  definirPesoColetado(kg: number | null): void {
    this.mudar({ pesoColetadoKg: kg });
  }

  definirDescricaoDefeito(descricao: string): void {
    this.mudar({ descricaoDefeito: descricao });
  }

  private mudarPonto(id: number, parcial: Partial<EstadoPonto>): void {
    const atual = this.estado().pontos[id] ?? { coletado: false, foto: null, observacao: '' };
    this.mudar({ pontos: { ...this.estado().pontos, [id]: { ...atual, ...parcial } } });
  }

  /** Informa ao tráfego quantos pontos já foram coletados. */
  private sincronizarProgresso(): void {
    const op = this.operacao();
    if (!op) return;
    const total = this.pontosRota().length;
    const progresso = total ? Math.round((this.pontosColetados() / total) * 100) : 0;
    this.fila
      .enviar<Operacao>({
        metodo: 'PATCH',
        caminho: `jornadas/${op.id}`,
        corpo: { progresso },
        descricao: 'Progresso da coleta',
        tipo: 'jornada-progresso',
        substituir: `progresso:${op.id}`,
      })
      .then((r) => {
        if (r.enviado) this.receberOperacao(r.resposta);
        else
          this.operacao.update((atual) =>
            atual && atual.id === op.id
              ? { ...atual, progresso, status: progresso > 0 ? 'emrota' : atual.status }
              : atual,
          );
      })
      .catch(() => this.toast.erro('Não foi possível atualizar o progresso para o tráfego.'));
  }

  async finalizar(): Promise<boolean> {
    const op = this.operacao();
    if (!op || this.enviando()) return false;
    const e = this.estado();
    const corpo: FimJornada = {
      checklistEntrada: e.entrada,
      checklistRetorno: e.retorno,
      observacaoEntrada: (e.obsEntrada ?? '').trim(),
      pontos: this.pontosRota().map((p) => ({
        nome: p.nome,
        rua: p.rua,
        observacao: e.pontos[p.id]?.observacao ?? '',
        foto: e.pontos[p.id]?.foto ?? '',
      })),
      tiposDefeito: e.tiposDefeito ?? [],
      descricaoDefeito: e.descricaoDefeito,
      pesoColetadoKg: pesoValido(e.pesoColetadoKg) ? e.pesoColetadoKg : null,
      comprovanteBafometro: e.bafometro ?? '',
      comprovanteBafometroArquivo: e.bafometroArquivo ?? '',
      agentes: this.equipe(),
      finalizadaEm: new Date().toISOString(),
    };
    this.enviando.set(true);
    try {
      const r = await this.fila.enviar<RespostaFinalizar>({
        metodo: 'POST',
        caminho: `jornadas/${op.id}/finalizar`,
        corpo,
        descricao: 'Fim da jornada',
        tipo: 'jornada-finalizar',
      });
      // Sem internet, os pontos são calculados aqui com as mesmas regras da API.
      const ganhos = r.enviado
        ? r.resposta.pontos
        : pontosDaJornada({
            iniciadaEm: op.iniciadaEm ?? corpo.finalizadaEm!,
            finalizadaEm: corpo.finalizadaEm!,
            horario: op.horario,
            horarioRetorno: op.horarioRetorno,
            entrada: e.entrada,
            retorno: e.retorno,
          });
      const total = ganhos.reduce((s, g) => s + g.pontos, 0);
      const xpAnterior = this.auth.usuario()?.xp ?? 0;
      this.resumo.set({
        xpGanho: total,
        xpTotal:
          r.enviado && r.resposta.usuario.xp > xpAnterior
            ? r.resposta.usuario.xp
            : xpAnterior + total,
        pontos: this.pontosColetados(),
        totalPontos: this.pontosRota().length,
        duracao: duracao(op.iniciadaEm),
        defeitos: this.defeitos().length,
        ganhos,
        pendenteEnvio: !r.enviado,
      });
      if (r.enviado) this.auth.atualizarUsuario(r.resposta.usuario);
      else
        this.toast.info(
          'Sem internet: jornada finalizada e salva no aparelho. Ela é enviada quando a conexão voltar.',
        );
      this.esquecerSalvo();
      this.definirEquipe([]); // a próxima viagem começa com a equipe em branco
      this.operacao.set(null);
      this.estado.set(vazio());
      return true;
    } catch (err) {
      this.toast.erro(mensagemDeErro(err, 'Não foi possível finalizar a jornada.'));
      return false;
    } finally {
      this.enviando.set(false);
    }
  }

  /**
   * Alerta de acidente ou atraso: chega ao tráfego como alerta na operação e na página de
   * notificações (não vai para o chat). Acidentes também vão para a administração.
   */
  async enviarAlerta(tipo: TipoAlerta): Promise<void> {
    try {
      const r = await this.fila.enviar<{ ok: boolean; operacao: Operacao | null }>({
        metodo: 'POST',
        caminho: 'alertas',
        corpo: { tipo },
        descricao: tipo === 'acidente' ? 'Alerta de acidente' : 'Alerta de atraso',
        tipo: 'jornada-alerta',
      });
      if (!r.enviado) {
        this.operacao.update((atual) => (atual ? { ...atual, alerta: tipo } : atual));
        this.toast.info(
          'Sem internet: o alerta será enviado ao tráfego assim que a conexão voltar.',
        );
        return;
      }
      if (r.resposta.operacao) this.operacao.set(r.resposta.operacao);
      this.toast.sucesso(
        tipo === 'acidente'
          ? 'Acidente informado. O tráfego vai entrar em contato.'
          : 'Atraso informado ao tráfego.',
      );
    } catch (e) {
      this.toast.erro(mensagemDeErro(e, 'Não foi possível enviar o alerta.'));
    }
  }
}

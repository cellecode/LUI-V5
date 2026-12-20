/** Modelos de domínio do LUI — contrato entre o app e a API. */

// ─── Sessão / usuário ──────────────────────────────────────────────────
/** Perfil de acesso: define o layout e as rotas que o usuário enxerga. */
export type PerfilUsuario = 'agente-trafego' | 'motorista' | 'administrador';

export interface Usuario {
  /** A API devolve este id como número. */
  id: number;
  nome: string;
  matricula: string;
  perfil: PerfilUsuario;
  cargo: string;
  foto: string | null;
  nivel: number;
  xp: number;
  xpProximoNivel: number;
  /** A senha provisória (CPF) ainda não foi trocada; a API só libera a troca de senha. */
  primeiroAcesso?: boolean;
}

export interface Sessao {
  token: string;
  /** ISO 8601 */
  expiraEm: string;
  usuario: Usuario;
}

export interface CredenciaisLogin {
  matricula: string;
  senha: string;
}

export interface Conquista {
  id: string;
  titulo: string;
  descricao: string;
  icone: string;
  cor: string;
}

export interface EstatisticasUsuario {
  tarefasSemanais: number;
  pontuacao: number;
  conquistas: Conquista[];
}

// ─── Tarefas (Demanda do dia) ──────────────────────────────────────────
export type StatusTarefa = 'pendente' | 'progresso' | 'concluido';

export interface Tarefa {
  /** A API devolve este id como número. */
  id: number;
  titulo: string;
  responsavel: string;
  /** yyyy-mm-dd */
  prazo: string;
  status: StatusTarefa;
  criadaEm: string;
}

export type NovaTarefa = Pick<Tarefa, 'titulo' | 'responsavel' | 'prazo'>;

export type NivelPrioridade = 'imediato' | 'urgente' | 'secundario';

/** Andamento da prioridade, marcado pelo tráfego. */
export type StatusEnvioPrioridade = 'pendente' | 'em-andamento' | 'concluido';

export interface Prioridade {
  /** A API devolve este id como número. */
  id: number;
  titulo: string;
  /** Observação do gestor ao enviar a tarefa (vazia se não houver). */
  observacao?: string;
  responsavel: string;
  prazo: string;
  nivel: NivelPrioridade;
  /** Por onde o tráfego entregou (vazio enquanto não informado). */
  entregueVia?: CanalEnvio | null;
  /** Sem valor = pendente. "Concluído" exige `entregueVia`. */
  statusEnvio?: StatusEnvioPrioridade;
}

// ─── Frota / manutenção ────────────────────────────────────────────────
export type TipoVeiculo = 'Truck' | 'Toco' | 'Agilix';
/** Parado (grande estrago) → em manutenção → resolvido. */
export type StatusManutencao = 'parado' | 'manutencao' | 'resolvido';

export interface VeiculoManutencao {
  /** A API devolve este id como número. */
  id: number;
  placa: string;
  equipamento: string;
  defeito: string;
  status: StatusManutencao;
  /** yyyy-mm-dd */
  registradoEm: string;
}

export type NovoVeiculoManutencao = Omit<VeiculoManutencao, 'id' | 'status'>;

// ─── Tarefas entre tráfego e administração ─────────────────────────────
export type StatusTarefaAdministracao = 'Solicitadas' | 'Em andamento' | 'Concluídas';
export type PrioridadeTarefaAdministracao = 'Imediata' | 'Urgente' | 'Secundária';
/** Por onde o agente de tráfego enviou o retorno da tarefa. */
export type CanalEnvio = 'email' | 'whatsapp';

/**
 * Tarefa que o tráfego executa e devolve à administração. O agente de tráfego muda o
 * status e informa por onde enviou; o administrador só acompanha (somente leitura).
 */
export interface TarefaAdministracao {
  /** A API devolve este id como número. */
  id: number;
  nome: string;
  /** dd/mm/aaaa */
  prazo: string;
  observacao: string;
  prioridade: PrioridadeTarefaAdministracao;
  status: StatusTarefaAdministracao;
  /** Agente de tráfego que fez a última atualização. */
  feitoPor: string;
  enviadoVia: CanalEnvio | null;
  /** ISO 8601 da última atualização (vazio se nunca atualizada). */
  atualizadaEm: string;
}

/** Tarefa criada pelo administrador e enviada ao tráfego (POST /tarefas-administracao). */
export interface NovaTarefaAdministracao {
  nome: string;
  /** dd/mm/aaaa */
  prazo: string;
  observacao: string;
  prioridade: PrioridadeTarefaAdministracao;
}

// ─── Administração: funcionários e alertas ─────────────────────────────
/** Setor de um funcionário cadastrado pelo administrador. */
export type SetorFuncionario = 'agente-trafego' | 'motorista';

/** Funcionário com acesso ao LUI (GET /funcionarios). */
export interface Funcionario {
  /** A API devolve este id como número. */
  id: number;
  nome: string;
  matricula: string;
  /** CPF já mascarado pelo back-end (o app nunca recebe o número completo). */
  cpf: string;
  setor: SetorFuncionario;
  ativo: boolean;
}

/** Dados do cadastro de um funcionário (POST /funcionarios). */
export interface NovoFuncionario {
  nome: string;
  matricula: string;
  /** Somente dígitos (11). */
  cpf: string;
  setor: SetorFuncionario;
}

/** Acidente informado por um motorista, visto pela administração (GET /acidentes). */
export interface AlertaAcidente {
  id: string;
  placa: string;
  motorista: string;
  /** Rota ou local informado na ocorrência. */
  local: string;
  /** ISO 8601 */
  criadoEm: string;
  /** Gravidade avaliada pelo back-end/tráfego, quando houver. */
  gravidade: 'Alta' | 'Média' | 'Baixa' | null;
  /** O administrador confirmou ciência. */
  ciente: boolean;
}

// ─── Empresa ───────────────────────────────────────────────────────────
/** Dados da empresa, definidos pelo administrador e impressos em todos os documentos. */
export interface DadosEmpresa {
  nome: string;
  /** Somente dígitos (14). */
  cnpj: string;
  /** data URL reduzida da logo, ou null. */
  logo: string | null;
  endereco: string;
  telefone: string;
  email: string;
}

// ─── Viagens ───────────────────────────────────────────────────────────
export type RespostaChecklist = 'conforme' | 'nao-conforme' | 'nao-se-aplica';

export interface ItemChecklist {
  pergunta: string;
  resposta: RespostaChecklist;
  /** Observação escrita pelo motorista (vazia quando não houver). */
  observacao: string;
}

export interface SecaoChecklist {
  titulo: string;
  /** Ida = checklist de saída; volta = checklist de retorno. */
  etapa?: 'ida' | 'volta';
  itens: ItemChecklist[];
}

export interface FotoViagem {
  id: string;
  /** URL da imagem enviada pelo motorista. */
  url: string;
  legenda: string;
  /** ISO 8601 */
  enviadaEm: string;
}

export interface Viagem {
  id: string;
  motorista: string;
  /** Matrícula do motorista (viagens antigas podem não ter). */
  matriculaMotorista?: string;
  placa: string;
  tipoVeiculo: TipoVeiculo;
  local: string;
  rota: string;
  /** ISO 8601 */
  inicio: string;
  /** ISO 8601 */
  fim: string;
  distanciaKm: number;
  pesoColetadoKg: number;
  observacoes: string;
  /** Respostas do checklist preenchido pelo motorista no app. */
  checklist: SecaoChecklist[];
  /** ISO 8601 — envio do checklist. */
  checklistEnviadoEm: string;
  /** Observações gerais escritas pelo motorista (hoje, só no checklist de saída). */
  observacoesChecklist?: { titulo: string; texto: string }[];
  /** Pontos do ranking ganhos nesta viagem (viagens antigas não têm). */
  pontosRanking?: number;
  /** Requerimento de manutenção preenchido pelo motorista ao fim da jornada. */
  requerimentoManutencao?: { tipos: string[]; descricao: string };
  /** Agentes que estavam na equipe de coleta, informados pelo motorista (viagens antigas não têm). */
  agentes?: string[];
  fotos: FotoViagem[];
}

// ─── Escalas ───────────────────────────────────────────────────────────
export type StatusEscala = 'rascunho' | 'publicada';
export type TurnoEscala = 'Diurno' | 'Vespertino' | 'Noturno';

export interface LinhaEscala {
  fiscal: string;
  /** Id do motorista (usuário). É a ligação da linha com o motorista. */
  condutorId: number | null;
  /** Nome atual do motorista no cadastro (a API sempre devolve o nome atualizado). */
  condutor: string;
  placa: string;
  tipoVeiculo: string;
  setor: string;
  destinacao: string;
  /** HH:mm */
  saida: string;
  /** HH:mm */
  chegada: string;
  peso1: number | null;
  peso2: number | null;
}

export interface Escala {
  /** A API devolve este id como número. */
  id: number;
  /** yyyy-mm-dd */
  data: string;
  turno: TurnoEscala;
  status: StatusEscala;
  linhas: LinhaEscala[];
  criadaEm: string;
  publicadaEm: string | null;
}

export type DadosEscala = Pick<Escala, 'data' | 'turno' | 'status' | 'linhas'>;

/** Motorista ativo que pode ser escolhido como condutor na escala. */
export interface Condutor {
  id: number;
  nome: string;
  matricula: string;
}

// ─── Rotas de coleta ────────────────────────────────────────────────────
/** Ponto de coleta cadastrado pelo tráfego. */
export interface PontoRota {
  /** Bairro. */
  nome: string;
  /** Rua onde fica a caçamba. */
  endereco: string;
}

/**
 * Rota de coleta. Na jornada, o motorista recebe os pontos da rota cujo nome ou setor
 * é o "Setor" da linha dele na escala.
 */
export interface Rota {
  /** A API devolve este id como número. */
  id: number;
  nome: string;
  setor: string;
  pontos: PontoRota[];
  /** ISO 8601 */
  atualizadaEm: string;
}

export type DadosRota = Pick<Rota, 'nome' | 'setor' | 'pontos'>;

// ─── Chat ──────────────────────────────────────────────────────────────
export type AutorMensagem = 'eu' | 'motorista' | 'sistema';

export interface Conversa {
  id: string;
  motorista: string;
  matricula: string;
  online: boolean;
  alerta: boolean;
  naoLidas: number;
  ultimaMensagem: string;
  atualizadaEm: string;
}

export interface Mensagem {
  id: string;
  conversaId: string;
  autor: AutorMensagem;
  texto: string;
  enviadaEm: string;
}

// ─── Operações ─────────────────────────────────────────────────────────
export type StatusOperacao = 'checkin' | 'emrota' | 'concluido';
export type AlertaOperacao = 'atraso' | 'acidente';

export interface Operacao {
  id: string;
  placa: string;
  tipoVeiculo: TipoVeiculo;
  motorista: string;
  rota: string;
  /** HH:mm previsto de saída */
  horario: string;
  status: StatusOperacao;
  alerta: AlertaOperacao | null;
  /** 0–100 */
  progresso: number;
  /** Matrícula do motorista quando a operação foi aberta pelo app do motorista. */
  matriculaMotorista?: string;
  /** ISO 8601 — momento do check-in feito pelo motorista. */
  iniciadaEm?: string;
  /** HH:mm previsto de volta à garagem. */
  horarioRetorno?: string;
  /** ISO 8601 — quando o alerta atual foi enviado pelo motorista. */
  alertaEm?: string;
  /**
   * Pontos de coleta da rota, definidos pelo back-end ao abrir a jornada
   * (ex.: a partir do cadastro de rotas). O app do motorista lista exatamente estes pontos.
   */
  pontosColeta?: PontoColeta[];
}

/** Ponto de coleta de uma rota (cadastro do back-end). */
export interface PontoColeta {
  id: number;
  /** Bairro do ponto (cadastro de Rotas do tráfego). */
  nome: string;
  /** Rua onde fica a caçamba. */
  rua: string;
}

/** Tipo de alerta que o motorista envia ao tráfego. */
export type TipoAlerta = AlertaOperacao;

// ─── Jornada do motorista ──────────────────────────────────────────────
/** 'na' = não se aplica. */
export type StatusChecklistItem = 'ok' | 'defeito' | 'na';
export type TipoDefeito = 'mecanica' | 'eletrica' | 'hidraulico' | 'lataria' | 'outro';

/** Dados enviados quando o motorista inicia a jornada (check-in). */
export interface NovaJornada {
  placa: string;
  tipoVeiculo: TipoVeiculo;
  rota: string;
  /** HH:mm previsto de saída da garagem. */
  horario: string;
  /** HH:mm previsto de volta à garagem. */
  horarioRetorno: string;
  /**
   * Preenchidos pelo app quando o check-in foi feito sem internet e enviado depois:
   * id gerado no aparelho e o momento real do check-in.
   */
  id?: string;
  iniciadaEm?: string;
}

/** Dados enviados quando o motorista finaliza a jornada. */
export interface FimJornada {
  checklistEntrada: Record<string, StatusChecklistItem>;
  checklistRetorno: Record<string, StatusChecklistItem>;
  /** Observação opcional escrita no fim do checklist de saída. */
  observacaoEntrada?: string;
  pontos: {
    nome: string;
    rua: string;
    observacao: string;
    /** data URL reduzida */ foto: string;
  }[];
  /** Tipos de defeito marcados no requerimento de manutenção (pode haver mais de um). */
  tiposDefeito: TipoDefeito[];
  descricaoDefeito: string;
  /** Peso coletado na viagem (kg), informado no checklist de retorno. */
  pesoColetadoKg: number | null;
  /** Nome do arquivo do comprovante do bafômetro. */
  comprovanteBafometro: string;
  /** O comprovante em si (foto ou PDF, data URL). Fica como o primeiro anexo da viagem. */
  comprovanteBafometroArquivo?: string;
  /** Nomes dos agentes que estavam na equipe de coleta, informados pelo motorista. */
  agentes?: string[];
  /** ISO 8601 — momento real do fim (a jornada pode ter sido finalizada sem internet). */
  finalizadaEm?: string;
}

// ─── Ranking mensal ────────────────────────────────────────────────────
/** Setores com ranking próprio. */
export type SetorRanking = 'motoristas' | 'trafego';

export type CodigoRegraPontos =
  | 'jornada-concluida'
  | 'saida-no-horario'
  | 'retorno-no-horario'
  | 'retorno-sem-novo-defeito'
  | 'tarefa-setor'
  | 'tarefa-gestor'
  | 'chamado-acidente';

/** Pontos ganhos por uma ação (o ranking do mês é a soma dos eventos do mês). */
export interface EventoPontos {
  id: string;
  matricula: string;
  setor: SetorRanking;
  regra: CodigoRegraPontos;
  pontos: number;
  descricao: string;
  /** Impede pontuar duas vezes a mesma ação (ex.: "tarefa:t-1"). */
  chave: string;
  /** ISO 8601 */
  em: string;
}

export interface PosicaoRanking {
  posicao: number;
  matricula: string;
  nome: string;
  foto: string | null;
  pontos: number;
  pontosHoje: number;
  /** Momento em que chegou à pontuação atual (critério de desempate). */
  alcancouEm: string | null;
  /** É o usuário que fez a requisição. */
  eu: boolean;
}

export interface RankingMes {
  setor: SetorRanking;
  /** YYYY-MM */
  mes: string;
  itens: PosicaoRanking[];
}

/** Pontos ganhos em uma jornada, devolvidos ao finalizar. */
export interface PontosGanhos {
  regra: CodigoRegraPontos;
  pontos: number;
  descricao: string;
}

// ─── Notificações ──────────────────────────────────────────────────────
export type TipoNotificacao = 'alerta' | 'info' | 'sucesso';

export interface Notificacao {
  id: string;
  titulo: string;
  descricao: string;
  tipo: TipoNotificacao;
  lida: boolean;
  criadaEm: string;
  /** Rota interna relacionada, ex.: "/chat/c-kelvin" */
  link: string | null;
}

// ─── Indicadores da administração ──────────────────────────────────────
/** Avarias e custo de manutenção de um mês, registrados pela administração. */
export interface RegistroCustoMensal {
  /** yyyy-mm */
  mes: string;
  avarias: number;
  /** Em reais. */
  custo: number;
  /** ISO 8601 */
  atualizadoEm: string;
}

/**
 * Produtividade consolidada de um mês (GET /indicadores/produtividade), calculada pelo
 * back-end a partir das viagens, da frota e dos custos registrados.
 */
export interface IndicadorMensal {
  /** yyyy-mm */
  mes: string;
  toneladas: number;
  /** Horas trabalhadas (soma da duração das viagens). */
  horas: number;
  avarias: number;
  /** Em reais. */
  custo: number;
  frotaAtiva: number;
  frotaTotal: number;
}

/** Horas extras de um mês, por setor, registradas pela administração. */
export interface RegistroHorasExtrasMensal {
  /** yyyy-mm */
  mes: string;
  /** Setor → horas extras no mês. */
  setores: Record<string, number>;
  /** ISO 8601 */
  atualizadoEm: string;
}

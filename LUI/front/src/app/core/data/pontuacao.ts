import {
  CodigoRegraPontos,
  EventoPontos,
  PontosGanhos,
  PosicaoRanking,
  SetorRanking,
  StatusChecklistItem,
} from '../models';

/**
 * Regras do ranking "Melhores do mês".
 *
 * Usadas pela API (para dar os pontos) e pelas telas (para listar as regras), então
 * mudar um valor aqui muda os dois lados.
 */

export interface RegraPontos {
  regra: CodigoRegraPontos;
  pontos: number;
  titulo: string;
  detalhe: string;
}

/** Atraso aceito na saída e na volta para ainda contar como "no horário". */
export const TOLERANCIA_MINUTOS = 10;

export const REGRAS_PONTOS: Record<SetorRanking, RegraPontos[]> = {
  motoristas: [
    {
      regra: 'jornada-concluida',
      pontos: 200,
      titulo: 'Concluir a jornada operacional',
      detalhe: 'Finalizar a jornada no app, do check-in ao checklist de retorno.',
    },
    {
      regra: 'saida-no-horario',
      pontos: 100,
      titulo: 'Sair da garagem no tempo esperado',
      detalhe: `Check-in até ${TOLERANCIA_MINUTOS} minutos depois do horário de saída previsto.`,
    },
    {
      regra: 'retorno-no-horario',
      pontos: 50,
      titulo: 'Voltar para a garagem no horário previsto',
      detalhe: `Finalizar a jornada até ${TOLERANCIA_MINUTOS} minutos depois do horário de volta previsto.`,
    },
    {
      regra: 'retorno-sem-novo-defeito',
      pontos: 20,
      titulo: 'Ser cuidadoso: trazer o carro para a garagem sem um novo defeito',
      detalhe: 'Nenhum item do checklist de retorno com defeito que não estivesse na saída.',
    },
  ],
  trafego: [
    {
      regra: 'tarefa-setor',
      pontos: 100,
      titulo: 'Concluir tarefa do setor',
      detalhe: 'Mover uma tarefa do quadro do setor para "Concluído".',
    },
    {
      regra: 'tarefa-gestor',
      pontos: 300,
      titulo: 'Concluir tarefa do gestor',
      detalhe: 'Concluir uma prioridade do gestor ou uma tarefa enviada pela administração.',
    },
    {
      regra: 'chamado-acidente',
      pontos: 200,
      titulo: 'Atender chamado de acidente',
      detalhe: 'Marcar como atendido um alerta de acidente enviado por um motorista.',
    },
  ],
};

export function regra(setor: SetorRanking, codigo: CodigoRegraPontos): RegraPontos {
  const r = REGRAS_PONTOS[setor].find((x) => x.regra === codigo);
  if (!r) throw new Error(`Regra desconhecida: ${codigo}`);
  return r;
}

const pad = (n: number) => String(n).padStart(2, '0');

/** Mês (YYYY-MM, horário local) de uma data ISO. O ranking zera quando o mês muda. */
export function mesDe(iso: string | Date): string {
  const d = new Date(iso);
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}`;
}

export function diaDe(iso: string | Date): string {
  const d = new Date(iso);
  return `${mesDe(d)}-${pad(d.getDate())}`;
}

/** Data do horário "HH:mm" no mesmo dia (local) de `base`. */
function noDia(base: Date, hhmm: string): Date | null {
  const m = /^(\d{1,2}):(\d{2})$/.exec(hhmm.trim());
  if (!m) return null;
  const d = new Date(base);
  d.setHours(+m[1]!, +m[2]!, 0, 0);
  return d;
}

export interface DadosPontuacaoJornada {
  /** ISO do check-in. */
  iniciadaEm: string;
  /** ISO do fim da jornada. */
  finalizadaEm: string;
  /** HH:mm previsto de saída. */
  horario: string;
  /** HH:mm previsto de volta. */
  horarioRetorno?: string;
  entrada: Record<string, StatusChecklistItem | string>;
  retorno: Record<string, StatusChecklistItem | string>;
}

/** Itens com defeito no retorno que não tinham defeito na saída. */
export function defeitosNovosNaVolta(
  entrada: Record<string, string>,
  retorno: Record<string, string>,
): string[] {
  return Object.entries(retorno)
    .filter(([id, v]) => v === 'defeito' && entrada[id] !== 'defeito')
    .map(([id]) => id);
}

/** Pontos que uma jornada concluída rende, regra por regra. */
export function pontosDaJornada(d: DadosPontuacaoJornada): PontosGanhos[] {
  const ganho = (codigo: CodigoRegraPontos): PontosGanhos => {
    const r = regra('motoristas', codigo);
    return { regra: codigo, pontos: r.pontos, descricao: r.titulo };
  };
  const lista = [ganho('jornada-concluida')];
  const tolerancia = TOLERANCIA_MINUTOS * 60_000;
  const inicio = new Date(d.iniciadaEm);
  const fim = new Date(d.finalizadaEm);

  const saidaPrevista = noDia(inicio, d.horario);
  if (saidaPrevista && inicio.getTime() <= saidaPrevista.getTime() + tolerancia)
    lista.push(ganho('saida-no-horario'));

  let voltaPrevista = d.horarioRetorno ? noDia(inicio, d.horarioRetorno) : null;
  // Turno que vira a noite (ex.: 22:00 às 06:00): a volta é no dia seguinte.
  if (voltaPrevista && saidaPrevista && voltaPrevista <= saidaPrevista)
    voltaPrevista.setDate(voltaPrevista.getDate() + 1);
  if (voltaPrevista && fim.getTime() <= voltaPrevista.getTime() + tolerancia)
    lista.push(ganho('retorno-no-horario'));

  if (defeitosNovosNaVolta(d.entrada, d.retorno).length === 0)
    lista.push(ganho('retorno-sem-novo-defeito'));
  return lista;
}

export interface Participante {
  matricula: string;
  nome: string;
  foto: string | null;
}

/**
 * Monta o ranking do mês.
 *
 * Desempate: com a mesma pontuação, fica na frente quem chegou a ela primeiro. Quem
 * empata depois só passa à frente quando fizer mais pontos.
 */
export function montarRanking(
  participantes: Participante[],
  eventos: EventoPontos[],
  mes: string,
  matriculaEu: string,
  agora = new Date(),
): PosicaoRanking[] {
  const hoje = diaDe(agora);
  const doMes = eventos.filter((e) => mesDe(e.em) === mes).sort((a, b) => a.em.localeCompare(b.em));
  const linhas = participantes.map((p) => {
    const meus = doMes.filter((e) => e.matricula === p.matricula);
    return {
      matricula: p.matricula,
      nome: p.nome,
      foto: p.foto,
      pontos: meus.reduce((s, e) => s + e.pontos, 0),
      pontosHoje: meus.filter((e) => diaDe(e.em) === hoje).reduce((s, e) => s + e.pontos, 0),
      alcancouEm: meus.at(-1)?.em ?? null,
      eu: p.matricula === matriculaEu,
    };
  });
  linhas.sort(
    (a, b) =>
      b.pontos - a.pontos ||
      (a.alcancouEm ?? '￿').localeCompare(b.alcancouEm ?? '￿') ||
      a.nome.localeCompare(b.nome, 'pt-BR'),
  );
  return linhas.map((l, i) => ({ ...l, posicao: i + 1 }));
}

export type Medalha = 'ouro' | 'prata' | 'bronze';

export interface FaixaTop {
  rotulo: string;
  medalha: Medalha | null;
}

/** Faixa mostrada no selo do motorista: Top 1, 2, 3, 10, 25, 50 ou 100. */
export function faixaTop(posicao: number | null, pontos: number): FaixaTop | null {
  if (!posicao || pontos <= 0) return null;
  if (posicao === 1) return { rotulo: 'Top 1', medalha: 'ouro' };
  if (posicao === 2) return { rotulo: 'Top 2', medalha: 'prata' };
  if (posicao === 3) return { rotulo: 'Top 3', medalha: 'bronze' };
  for (const limite of [10, 25, 50, 100])
    if (posicao <= limite) return { rotulo: `Top ${limite}`, medalha: null };
  return null;
}

export const COR_MEDALHA: Record<Medalha, string> = {
  // Variáveis de src/styles/tema.css: ficam mais escuras no tema claro.
  ouro: 'var(--tm-ouro-m)',
  prata: 'var(--tm-prata)',
  bronze: 'var(--tm-bronze)',
};

const MESES = [
  'janeiro',
  'fevereiro',
  'março',
  'abril',
  'maio',
  'junho',
  'julho',
  'agosto',
  'setembro',
  'outubro',
  'novembro',
  'dezembro',
];

/** "2026-12" → "dezembro de 2026". */
export function nomeDoMes(mes: string): string {
  const [a, m] = mes.split('-');
  return `${MESES[+(m ?? 1) - 1] ?? ''} de ${a}`;
}

import { NomeIcone } from '../icones';
import {
  PrioridadeTarefaAdministracao,
  SetorFuncionario,
  StatusTarefaAdministracao,
} from '../core/models';

/**
 * Configuração fixa da área de administração (menu, cores, rótulos).
 * Nenhum dado de negócio fica aqui: funcionários, alertas, tarefas e indicadores
 * vêm da API (veja `administracao.service.ts` e `indicadores.service.ts`).
 */

export type PaginaAdmin =
  'home' | 'users' | 'alerts' | 'maintenance' | 'overtime' | 'tasks' | 'highlights' | 'profile';
export type Prioridade = PrioridadeTarefaAdministracao;
export type StatusTarefaRecebida = StatusTarefaAdministracao;

export interface ItemMenu {
  id: PaginaAdmin;
  rota: string;
  label: string;
  curto: string;
}

export const ITENS_MENU: ItemMenu[] = [
  { id: 'home', rota: '/administracao', label: 'Visão geral', curto: 'Início' },
  { id: 'users', rota: '/administracao/usuarios', label: 'Novo usuário', curto: 'Usuários' },
  { id: 'alerts', rota: '/administracao/alertas', label: 'Alertas de acidente', curto: 'Alertas' },
  { id: 'maintenance', rota: '/administracao/custos', label: 'Avarias e custos', curto: 'Custos' },
  { id: 'overtime', rota: '/administracao/horas-extras', label: 'Horas extras', curto: 'Horas' },
  { id: 'tasks', rota: '/administracao/tarefas', label: 'Tarefas para Tráfego', curto: 'Tarefas' },
  {
    id: 'highlights',
    rota: '/administracao/destaques',
    label: 'Destaques do mês',
    curto: 'Destaques',
  },
  { id: 'profile', rota: '/administracao/perfil', label: 'Perfil e empresa', curto: 'Perfil' },
];

/** Ícone de cada página no menu (catálogo em src/app/icones). */
export const ICONE_PAGINA: Record<PaginaAdmin, NomeIcone> = {
  home: 'Home',
  users: 'UserPlus',
  alerts: 'ShieldAlert',
  maintenance: 'Wrench',
  overtime: 'Clock',
  tasks: 'Send',
  highlights: 'Trophy',
  profile: 'UserCog',
};

/** Setores que o administrador pode atribuir a um funcionário novo. */
export const SETORES: { id: SetorFuncionario; rotulo: string }[] = [
  { id: 'agente-trafego', rotulo: 'Agente de tráfego' },
  { id: 'motorista', rotulo: 'Motorista de coleta' },
];

export const ROTULO_SETOR: Record<SetorFuncionario, string> = {
  'agente-trafego': 'Agente de tráfego',
  motorista: 'Motorista de coleta',
};

export const ORDEM_PRIORIDADE: Prioridade[] = ['Imediata', 'Urgente', 'Secundária'];

export const COR_PRIORIDADE: Record<Prioridade, string> = {
  Imediata: 'var(--tm-perigo)',
  Urgente: 'var(--tm-laranja)',
  Secundária: 'var(--tm-ciano)',
};

export const COLUNAS_RECEBIDAS: StatusTarefaRecebida[] = [
  'Solicitadas',
  'Em andamento',
  'Concluídas',
];

/** Formata números como no original (`toLocaleString("pt-BR")`). */
export function numeroBr(valor: number): string {
  return valor.toLocaleString('pt-BR');
}

/** `2026-03-18` (campo date) → `18/03/2026`. */
export function dataBr(iso: string): string {
  const [ano, mes, dia] = iso.split('-');
  return ano && mes && dia ? `${dia}/${mes}/${ano}` : iso;
}

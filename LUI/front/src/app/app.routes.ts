import { Routes } from '@angular/router';
import {
  alteracoesPendentesGuard,
  autenticadoGuard,
  perfilGuard,
  primeiroAcessoGuard,
  visitanteGuard,
} from './core/auth/auth.guards';
import { ShellTrafego } from './trafego/shell-trafego';
import { ShellAdministracao } from './administracao/shell-administracao';
import { ShellMotorista } from './motorista/shell-motorista';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Entrar',
    canActivate: [visitanteGuard],
    loadComponent: () => import('./login/login').then((m) => m.Login),
  },
  {
    path: 'primeiro-acesso',
    title: 'Escolha sua senha',
    canActivate: [primeiroAcessoGuard],
    loadComponent: () => import('./login/primeiro-acesso').then((m) => m.PrimeiroAcesso),
  },
  // ─── App do motorista (mobile) ───
  {
    path: 'motorista',
    component: ShellMotorista,
    canActivate: [autenticadoGuard, perfilGuard('motorista')],
    canActivateChild: [autenticadoGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        title: 'Início',
        loadComponent: () =>
          import('./motorista/paginas/inicio/inicio').then((m) => m.InicioMotorista),
      },
      {
        path: 'journey-flow',
        title: 'Jornada',
        loadComponent: () =>
          import('./motorista/paginas/jornada/jornada.component').then((m) => m.JornadaMotorista),
      },
      {
        path: 'mission-complete',
        title: 'Missão concluída',
        loadComponent: () =>
          import('./motorista/paginas/missao-concluida/missao-concluida').then(
            (m) => m.MissaoConcluida,
          ),
      },
      {
        path: 'chat',
        title: 'Chat com o tráfego',
        loadComponent: () => import('./motorista/paginas/chat/chat').then((m) => m.ChatMotorista),
      },
      {
        path: 'perfil',
        title: 'Meu perfil',
        loadComponent: () =>
          import('./motorista/paginas/perfil/perfil').then((m) => m.PerfilMotorista),
      },
      {
        path: 'ranking',
        title: 'Ranking do mês',
        loadComponent: () =>
          import('./motorista/paginas/ranking/ranking').then((m) => m.RankingMotorista),
      },
      {
        path: 'viagens/:id',
        title: 'Viagem anterior',
        loadComponent: () =>
          import('./motorista/paginas/viagem/viagem').then((m) => m.ViagemMotorista),
      },
    ],
  },
  // ─── Administração operacional ───
  {
    path: 'administracao',
    component: ShellAdministracao,
    canActivate: [autenticadoGuard, perfilGuard('administrador')],
    canActivateChild: [autenticadoGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        title: 'Administração · visão geral',
        loadComponent: () =>
          import('./administracao/paginas/visao-geral/visao-geral').then((m) => m.VisaoGeral),
      },
      {
        path: 'usuarios',
        title: 'Administração · usuários',
        loadComponent: () =>
          import('./administracao/paginas/usuarios/usuarios').then((m) => m.Usuarios),
      },
      {
        path: 'alertas',
        title: 'Administração · alertas de acidente',
        loadComponent: () =>
          import('./administracao/paginas/alertas/alertas').then((m) => m.Alertas),
      },
      {
        path: 'custos',
        title: 'Administração · avarias e custos',
        loadComponent: () => import('./administracao/paginas/custos/custos').then((m) => m.Custos),
      },
      {
        path: 'horas-extras',
        title: 'Administração · horas extras',
        loadComponent: () =>
          import('./administracao/paginas/horas-extras/horas-extras').then((m) => m.HorasExtras),
      },
      {
        path: 'tarefas',
        title: 'Administração · tarefas para o tráfego',
        loadComponent: () =>
          import('./administracao/paginas/tarefas/tarefas').then((m) => m.Tarefas),
      },
      {
        path: 'destaques',
        title: 'Administração · destaques do mês',
        loadComponent: () =>
          import('./administracao/paginas/destaques/destaques').then((m) => m.Destaques),
      },
      {
        path: 'perfil',
        title: 'Administração · perfil e empresa',
        loadComponent: () =>
          import('./administracao/paginas/perfil/perfil').then((m) => m.PerfilAdministracao),
      },
    ],
  },
  // ─── Painel do agente de tráfego ───
  {
    path: '',
    component: ShellTrafego,
    canActivate: [autenticadoGuard, perfilGuard('agente-trafego')],
    canActivateChild: [autenticadoGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        title: 'Início',
        loadComponent: () => import('./trafego/paginas/inicio/inicio').then((m) => m.InicioTrafego),
      },
      {
        path: 'operacoes',
        title: 'Painel de operações',
        loadComponent: () =>
          import('./trafego/paginas/operacoes/operacoes').then((m) => m.Operacoes),
      },
      {
        path: 'frota',
        title: 'Status da frota',
        loadComponent: () => import('./trafego/paginas/frota/frota').then((m) => m.Frota),
      },
      {
        path: 'requerimentos',
        title: 'Requerimentos de manutenção',
        loadComponent: () =>
          import('./trafego/paginas/requerimentos/requerimentos').then((m) => m.Requerimentos),
      },
      {
        path: 'requerimentos/:id',
        title: 'Requerimento de manutenção',
        loadComponent: () =>
          import('./trafego/paginas/requerimentos/requerimento-detalhe').then(
            (m) => m.RequerimentoDetalhe,
          ),
      },
      {
        path: 'historico',
        title: 'Histórico de viagens',
        loadComponent: () =>
          import('./trafego/paginas/historico/historico').then((m) => m.Historico),
      },
      {
        path: 'historico/:id',
        title: 'Detalhes da viagem',
        loadComponent: () =>
          import('./trafego/paginas/historico/viagem-detalhe').then((m) => m.ViagemDetalhe),
      },
      {
        path: 'ranking',
        title: 'Melhores do mês',
        loadComponent: () =>
          import('./trafego/paginas/ranking/ranking').then((m) => m.RankingTrafego),
      },
      {
        path: 'escalas',
        title: 'Escalas operacionais',
        loadComponent: () => import('./trafego/paginas/escalas/escalas').then((m) => m.Escalas),
      },
      {
        path: 'escalas/nova',
        title: 'Nova escala',
        canDeactivate: [alteracoesPendentesGuard],
        loadComponent: () =>
          import('./trafego/paginas/escalas/escala-form').then((m) => m.EscalaForm),
      },
      {
        path: 'escalas/:id',
        title: 'Escala',
        loadComponent: () =>
          import('./trafego/paginas/escalas/escala-detalhe').then((m) => m.EscalaDetalhe),
      },
      {
        path: 'escalas/:id/editar',
        title: 'Editar escala',
        canDeactivate: [alteracoesPendentesGuard],
        loadComponent: () =>
          import('./trafego/paginas/escalas/escala-form').then((m) => m.EscalaForm),
      },
      {
        path: 'rotas',
        title: 'Rotas de coleta',
        loadComponent: () => import('./trafego/paginas/rotas/rotas').then((m) => m.Rotas),
      },
      {
        path: 'rotas/nova',
        title: 'Nova rota',
        canDeactivate: [alteracoesPendentesGuard],
        loadComponent: () => import('./trafego/paginas/rotas/rota-form').then((m) => m.RotaForm),
      },
      {
        path: 'rotas/:id/editar',
        title: 'Editar rota',
        canDeactivate: [alteracoesPendentesGuard],
        loadComponent: () => import('./trafego/paginas/rotas/rota-form').then((m) => m.RotaForm),
      },
      {
        path: 'chat',
        title: 'Chat',
        loadComponent: () => import('./trafego/paginas/chat/chat').then((m) => m.ChatTrafego),
      },
      {
        path: 'chat/:id',
        title: 'Chat',
        loadComponent: () => import('./trafego/paginas/chat/chat').then((m) => m.ChatTrafego),
      },
      {
        path: 'notificacoes',
        title: 'Notificações',
        loadComponent: () =>
          import('./trafego/paginas/notificacoes/notificacoes').then((m) => m.Notificacoes),
      },
      {
        path: 'perfil',
        title: 'Meu perfil',
        loadComponent: () => import('./trafego/paginas/perfil/perfil').then((m) => m.PerfilTrafego),
      },
    ],
  },
  {
    path: '**',
    title: 'Página não encontrada',
    loadComponent: () =>
      import('./shared/paginas/nao-encontrada/nao-encontrada').then((m) => m.NaoEncontrada),
  },
];

# LUI — Limpeza Urbana Inteligente

Aplicação web do LUI com **dois perfis**: o **motorista** (app mobile da jornada) e o **agente de tráfego** (painel), em **Angular 22**: componentes standalone,
signals, detecção de mudanças sem zone.js, Angular Router com lazy loading e Tailwind CSS 4.
O projeto usa TypeScript e templates em modo estrito.

## Como rodar

```bash
npm install
npm start            # http://localhost:4200
npm run build        # produção em dist/lui-angular/browser
```

Requisito: Node.js 22.22+ ou 24.15+.

### Perfis

O perfil do usuário (`Usuario.perfil`: `motorista`, `agente-trafego` ou `administrador`) define o layout e as rotas:

| Perfil | Área | Código |
| --- | --- | --- |
| Agente de tráfego | `/dashboard`, `/operacoes`, `/frota`, `/historico`, `/tarefas-administracao`, `/escalas`, `/chat`, `/notificacoes`, `/perfil` | `src/app/trafego` (layout `ShellTrafego`) |
| Motorista | `/motorista` (início, `journey-flow`, `chat`, `mission-complete`, `perfil`, `viagens/:id`) | `src/app/motorista` (telas originais do app operação) |
| Administrador | `/administracao` (visão geral, usuários, alertas, custos, horas extras, tarefas, perfil e empresa) | `src/app/administracao` |

`perfilGuard` manda quem entra na área do outro perfil de volta para a própria tela inicial.

### Como os dois perfis interagem

| Motorista faz | Agente de tráfego vê |
| --- | --- |
| Check-in da jornada | Nova operação em **Check-in** + notificação |
| Marca pontos de coleta | Progresso da rota e status **Em rota** |
| Botão **Atraso / Acidente** | Alerta na operação, notificação e mensagem de sistema no chat |
| Mensagem no chat | Conversa com mensagem não lida |
| Finaliza a jornada | Operação **Concluída**, viagem no histórico (checklists e fotos) e, se houver defeito, veículo em **Status da frota** |
| — | Escala publicada aparece em **Escalas** do motorista (linha do próprio nome em destaque) |

O motorista consulta o tráfego a cada 8 s e o chat do tráfego atualiza a cada 5 s (polling HTTP na API).

### Acesso

O app não define nenhum usuário ou senha: o login (`POST /api/auth/login`) é validado pela API
ASP.NET Core, e o perfil (`Usuario.perfil`) vem do cadastro. Funcionários cadastrados pelo administrador
em **Novo usuário** entram com a própria matrícula; um acesso **Inativo** deve ser recusado pela API.

### Front-end puro

Este projeto é **só o front-end**: não há API simulada, banco no navegador nem dados fixos no código.
Toda leitura e gravação passa por `HttpClient` em `environment.apiUrl` (`/api`). Sem a API no ar, as telas
mostram o estado de erro com "Tentar novamente". O `localStorage` guarda apenas a sessão, a fila offline
e o rascunho da jornada do motorista.

## Integração com ASP.NET Core

### Desenvolvimento

1. Suba a API (`dotnet run`) e confira a porta HTTPS em `Properties/launchSettings.json`.
2. Ajuste `target` em [`proxy.conf.json`](proxy.conf.json) para essa porta (padrão: `https://localhost:7001`).
3. `npm start`: o Angular roda em `http://localhost:4200` e repassa tudo que começa com `/api` para o Kestrel
   (sem CORS em desenvolvimento).

### Produção (SPA servida pelo ASP.NET Core)

1. `npm run build` gera `dist/lui-angular/browser`. Copie o conteúdo para o `wwwroot` do projeto ASP.NET Core
   (ou defina `"outputPath"` no `angular.json` apontando para lá).
2. No `Program.cs`:

```csharp
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();              // rotas em /api/...
app.MapFallbackToFile("index.html"); // rotas do Angular (/dashboard, /motorista...) caem no index.html
```

Como front e API ficam na mesma origem, `apiUrl: '/api'` funciona sem CORS.

### Contrato que a API deve seguir

- **JSON em camelCase** (padrão do `System.Text.Json` no ASP.NET Core). Os nomes dos campos são os de
  [`src/app/core/models.ts`](src/app/core/models.ts); crie os DTOs C# com os mesmos nomes.
- **Datas** em ISO 8601 (`DateTime`/`DateTimeOffset` serializados no padrão). Campos `yyyy-mm-dd`,
  `yyyy-mm` e `HH:mm` estão indicados nos comentários dos modelos.
- **Enums como texto** (ex.: `"agente-trafego"`, `"emrota"`, `"Em andamento"`): use
  `JsonStringEnumConverter` com `[JsonStringEnumMemberName]` ou propriedades `string`.
- **Autenticação**: `POST /auth/login` devolve `Sessao` (`token`, `expiraEm`, `usuario`). O app envia
  `Authorization: Bearer <token>` (JWT); qualquer **401** encerra a sessão e volta ao login.
- **Erros**: corpo `{ "mensagem": "..." }` com status 400/403/404 — a mensagem aparece no toast.
  Para validação do `[ApiController]` (ProblemDetails), converta para esse formato ou devolva `mensagem`.
- **Autorização por perfil**: a API deve recusar (403) recursos de outro setor (`[Authorize(Roles = ...)]`).
- **Offline**: o motorista gera o `id` da jornada no aparelho (`o-<uuid>`) e envia `iniciadaEm`/`finalizadaEm`;
  reenvios com o mesmo `id` não podem duplicar a jornada.

### O que a API precisa calcular

1. **Pontos de coleta** da rota em `Operacao.pontosColeta` (no `POST /jornadas` e no `GET /minha-jornada`).
2. **Viagem** ao finalizar a jornada (`POST /jornadas/:id/finalizar`): checklist a partir dos ids de
   `core/data/checklist-viagem.ts`, veículo em manutenção se houver defeito e notificação ao tráfego.
3. **Ranking mensal** com as regras de `core/data/pontuacao.ts` (o app usa as mesmas regras offline).
4. **Conquistas** (`EstatisticasUsuario.conquistas`) e **indicadores** (`GET /indicadores/produtividade`).
5. **Prioridades do gestor** (`/prioridades`): o app só lê e atualiza; não há tela de criação.

## Funcionalidades

- **Login** com validação, opção “Manter conectado” (localStorage) ou sessão da aba (sessionStorage),
  aceite de termos e retorno automático à página solicitada (`?retorno=`).
- **Início**: atalhos, quadro de tarefas (arrastar e soltar, inclusive no toque, ou trocar a etapa pelo seletor),
  criação, edição e exclusão de tarefas, e prioridades do gestor com **responsável editável** pelo setor.
- **Operações**: rotas em check-in, em andamento e concluídas. A jornada é feita **só pelo motorista**: no
  painel ela é somente leitura e se atualiza a cada 30 s. O tráfego pode **marcar como atendido** o chamado
  (acidente ou atraso) que o motorista enviou e abrir conversa com ele.
- **Status da frota**: manutenção por etapa, busca, filtro por gravidade, cadastro, edição e remoção.
- **Histórico de viagens**: busca por motorista, placa ou local e por data (os filtros ficam na URL),
  tabela no desktop e cartões no celular, detalhe da viagem, relatório CSV, exportação da lista e compartilhamento
  (compartilhamento nativo do aparelho ou cópia do link). Abaixo do resumo e das observações, o detalhe traz o
  **documento do checklist**, com todas as perguntas, a resposta marcada, as observações do motorista e todas as
  fotos anexadas (ampliáveis), e pode ser impresso ou salvo em PDF.
- **Escalas**: lista com busca e filtro, criação e edição (tabela no desktop, cartões no celular),
  rascunho ou publicação com validação, aviso de alterações não salvas, detalhe, exportação CSV e exclusão.
- **Chat**: lista de conversas e mensagens (duas colunas no desktop, telas separadas no celular),
  envio com Enter, não lidas e alertas do sistema.
- **Notificações**: contador no menu, marcar uma ou todas como lidas, atalho para a tela relacionada.
- **Meu perfil** (os dois perfis): foto (redimensionada no navegador), desempenho e conquistas. Nome e senha ficam num
  único bloco “Alterar dados pessoais”, recolhido até o usuário clicar na seta.
- **404** para rotas inexistentes.

- **Melhores do mês** (ranking): um ranking para motoristas e outro para o tráfego. Os pontos contam todo dia e o
  ranking volta a zero no dia 1º de cada mês. As regras ficam em `core/data/pontuacao.ts` (usadas pela API e pelas
  telas):

  | Motorista | Pontos | Tráfego | Pontos |
  | --- | --- | --- | --- |
  | Concluir a jornada | +200 | Concluir tarefa do setor | +100 |
  | Sair da garagem no horário (até 10 min de tolerância) | +100 | Concluir tarefa do gestor (prioridade do gestor ou tarefa da administração) | +300 |
  | Voltar no horário previsto (até 10 min) | +50 | Atender chamado de acidente | +200 |
  | Ser cuidadoso: trazer o carro para a garagem sem um novo defeito | +20 | | |

  Cada ação pontua uma vez só. **Desempate:** com a mesma pontuação, fica na frente quem chegou a ela primeiro.
  Cada setor vê só o próprio ranking: o motorista em `/motorista/ranking` (pelo selo **Top** da home: azul do
  Top 100 ao Top 10; troféu bronze, prata e ouro no Top 3, 2 e 1), o tráfego em **Melhores do mês**. O
  administrador vê os dois em **Destaques do mês**.
- **Modo offline**: sem internet, o que o usuário faz (check-in, coleta, alertas, fim da jornada, mensagens do
  motorista e as alterações do painel do tráfego) fica numa fila no `localStorage` (`lui.fila-offline.<matrícula>`)
  e é enviado na mesma ordem quando a conexão volta. A jornada usa id e horário gerados no aparelho, então os
  pontos de horário valem pelo momento real. Um aviso no topo mostra quando está offline e quantas ações aguardam
  envio. Criar itens novos no painel (tarefa, escala, veículo) ainda exige conexão. Para testar, use o modo
  *Offline* das ferramentas do navegador.
- **Acesso por setor**: cada perfil só abre as rotas do seu setor (`perfilGuard`) e a API recusa (403) recursos de
  outro setor.

- **Motorista**: início (XP, missão do dia, escalas), jornada em 6 etapas (check-in, bafômetro, checklist de
  entrada, coleta com foto, checklist de retorno e manutenção), chat com o tráfego, alertas de acidente e
  atraso e tela de missão concluída.

> **Fidelidade visual do app do motorista:** `src/app/motorista` mantém o HTML, o SCSS e as imagens do app
> operação original (tema em `src/app/motorista/estilos/_theme.scss`, estilos globais em `src/styles/motorista.scss`).
> Só a ligação com os dados mudou (serviços `JornadaService` e `ChatMotoristaService`). O login é o do app
> operação, usado pelos três perfis.

## Arquitetura

```
src/
  styles/                global.css (Tailwind + tema do painel), motorista.scss, administracao.css
  app/
    app.config.ts        providers: router (view transitions, input binding, preload), HTTP, locale pt-BR
    app.routes.ts        rotas dos três perfis, guards e lazy loading
    login/               tela de login (serve aos três perfis)
    core/                o que não é tela: usado por todos os perfis
      models.ts          tipos de domínio (contrato com a API)
      auth/              AuthService (sessão), guards, interceptor
      data/              serviços por recurso (signals + estado de carga + atualização otimista)
      ui/                serviços de toast e de confirmação
    shared/              peças visuais reaproveitadas pelos perfis
      ui/                ícone, diálogo, estados (vazio/erro/esqueleto), cabeçalho, avatar, toasts
      util/              datas, CSV/download, imagem e compartilhamento
      viagem/            documento do checklist, inconformidades e relatórios (PDF/CSV) de uma viagem
      paginas/           página "não encontrada"
    trafego/             painel do agente de tráfego
      shell-trafego.*    menu lateral (desktop), barra superior e navegação inferior (mobile)
      paginas/           inicio, operacoes, frota, historico, tarefas-administracao, escalas, chat,
                         notificacoes, perfil
    motorista/           app do motorista (visual original do app operação)
      shell-motorista.ts
      componentes/       ícone, botão, menu inferior, modais de alerta e de termos
      paginas/           inicio, jornada (etapas), missao-concluida, chat, perfil, viagem
      estilos/           tema SCSS
    administracao/       painel do administrador
      shell-administracao.*
      paginas/           visao-geral, usuarios, alertas, custos, horas-extras, tarefas, perfil
      ui/, grafico/      componentes visuais e gráficos (Chart.js)
```

### Autenticação e proteção de rotas

- Todas as rotas, exceto `/login` e a 404, ficam sob o `Shell`, com `canActivate` e `canActivateChild`
  usando o `autenticadoGuard`. Sem sessão, o usuário vai para `/login?retorno=<url>`.
- Na primeira navegação depois de recarregar a página, o guard confirma o token no servidor (`GET /auth/me`).
  Um token adulterado, expirado ou revogado encerra a sessão.
- O `authInterceptor` envia `Authorization: Bearer <token>`. Qualquer resposta 401 encerra a sessão
  e leva ao login. A sessão também expira sozinha no horário de `expiraEm` (8 h).
- O logout revoga o token na API, limpa o armazenamento e zera o cache de todos os stores.

### Camada de dados

As telas falam só com os stores de `core/data`, que usam `HttpClient` em `environment.apiUrl` (`/api`).
Cada linha abaixo vira um endpoint de controller na API ASP.NET Core (ex.: `[Route("api/frota")]`).

Rotas esperadas da API (JSON camelCase; erros no formato `{ "mensagem": "..." }`):

| Método | Rota | Descrição |
| --- | --- | --- |
| POST | `/auth/login` | `{ matricula, senha }` → `Sessao` |
| GET / POST | `/auth/me` · `/auth/logout` | usuário da sessão / revoga o token |
| PATCH | `/usuarios/me` | `{ nome?, foto? }` → `Usuario` |
| POST | `/usuarios/me/senha` | `{ senhaAtual, novaSenha }` |
| GET | `/usuarios/me/estatisticas` | `EstatisticasUsuario` |
| GET POST PATCH DELETE | `/tarefas[/:id]` | tarefas do dia |
| GET PATCH | `/prioridades[/:id]` | prioridades do gestor; PATCH `{ responsavel }` |
| GET POST PATCH DELETE | `/frota[/:id]` | veículos em manutenção |
| GET | `/viagens[/:id]` | histórico, com `checklist` (seções → itens com `resposta`) e `fotos` |
| GET POST PUT DELETE | `/escalas[/:id]` | escalas (`status: rascunho \| publicada`) |
| GET POST | `/conversas` | lista / abrir conversa `{ motorista }` |
| GET POST | `/conversas/:id/mensagens` | mensagens / enviar `{ texto }` |
| POST | `/conversas/:id/lida` | zera não lidas |
| GET PATCH | `/operacoes[/:id]` | somente leitura para o tráfego; PATCH só `{ alerta: null }` (atender chamado) |
| GET | `/ranking/motoristas` · `/ranking/trafego` | ranking do mês (`RankingMes`); cada setor vê o seu, o administrador os dois |
| GET POST | `/notificacoes` · `/notificacoes/:id/lida` · `/notificacoes/lidas` | central de avisos |
| GET | `/empresa` · PATCH `/empresa` | dados da empresa (todos leem; só o administrador altera) |
| GET POST | `/tarefas-administracao` | tarefas da administração para o tráfego; POST só administrador (`NovaTarefaAdministracao`) |
| PATCH | `/tarefas-administracao/:id` | administrador: `{ prioridade }` · tráfego: `{ status, enviadoVia }` |
| GET POST | `/funcionarios` | administrador: lista e cadastro (`NovoFuncionario` → `Funcionario`, CPF devolvido mascarado) |
| PATCH | `/funcionarios/:id` | `{ ativo }` libera ou bloqueia o acesso |
| GET PATCH | `/acidentes[/:id]` | acidentes enviados pelos motoristas (`AlertaAcidente`); PATCH `{ ciente }` |
| GET | `/indicadores/produtividade` | `IndicadorMensal[]` por mês (toneladas, horas, avarias, custo, frota) |
| GET PUT DELETE | `/custos-avarias[/:aaaa-mm]` · `/horas-extras[/:aaaa-mm]` | registros mensais da administração |
| GET POST PATCH | `/minha-jornada` · `/jornadas` · `/jornadas/:id` · `/jornadas/:id/finalizar` | jornada do motorista (`Operacao.pontosColeta` traz os pontos da rota) |
| GET | `/minhas-viagens[/:id]` | viagens do próprio motorista |
| POST | `/alertas` | `{ tipo: 'atraso' \| 'acidente' }` (acidente também entra em `/acidentes`) |
| GET POST | `/minha-conversa` · `/minha-conversa/mensagens` | chat do motorista com o tráfego |

### Responsividade

- **Desktop (≥ 1024 px):** menu lateral fixo e barra superior com notificações e perfil.
  Os quadros aparecem em colunas e as listas em tabela.
- **Celular e tablet:** barra superior com menu hambúrguer (gaveta), navegação inferior com 5 atalhos,
  quadros com rolagem horizontal, tabelas convertidas em cartões e diálogos em formato “bottom sheet”.
  Áreas de toque têm no mínimo 44 px e os campos usam fonte de 15 px (evita o zoom automático do iOS).
- O layout foi conferido em 320, 390, 768, 1024 e 1440 px sem rolagem horizontal.

### UX

- Transição suave entre páginas (View Transitions API), barra de progresso durante a navegação
  e estado ativo nos menus (`aria-current`).
- Esqueletos de carregamento, estados vazios, estado de erro com “Tentar novamente” e toasts
  de confirmação ou erro.
- Atualizações otimistas: a tela muda na hora e volta ao estado anterior se a API recusar.
- Acessibilidade: link “Pular para o conteúdo”, rótulos em todos os campos, diálogos nativos (`<dialog>`)
  com foco preso e ESC, e respeito a `prefers-reduced-motion`.

## Publicação

O build é estático. No servidor, configure o fallback de rotas para `index.html`
(ex.: Nginx `try_files $uri /index.html;`, Netlify `/* /index.html 200`, Vercel `rewrites`).
O app inclui `manifest.webmanifest` e ícones, então pode ser adicionado à tela inicial do celular.

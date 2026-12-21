# LUI - Limpeza Urbana Inteligente

Sistema de gerenciamento da operação de coleta de resíduos sólidos urbanos. O LUI integra, em uma única
plataforma, os três setores operacionais responsáveis pela coleta nas ruas: motoristas, tráfego e gestão.

Com isso, o sistema promove:

- **monitoramento e controle** da operação em tempo real;
- **eficiência operacional**, com escalas, rotas e jornadas planejadas e acompanhadas no mesmo lugar;
- **comunicação facilitada** entre quem está na rua e quem coordena;
- **confiabilidade, integridade e disponibilidade** das informações registradas;
- **redução de erros humanos**, com regras validadas pelo próprio sistema;
- **identificação antecipada de problemas**, com defeitos apontados nos checklists, requerimentos de manutenção, alertas de atraso e acidente e indicadores que ajudam a agir antes que a falha se repita ou piore;
- **menos tempo gasto em tarefas administrativas**, com relatórios em PDF, históricos e indicadores gerados pelo próprio sistema.

Os três setores, e o que cada um faz no sistema:

- **Motorista**: app mobile da jornada. Check-in a partir da escala, checklist do veículo, comprovante do
  bafômetro, pontos de coleta, alertas de atraso e acidente, chat com o tráfego e ranking.
- **Agente de tráfego**: painel de operações. Escalas, rotas, acompanhamento das jornadas em tempo real,
  frota, requerimentos de manutenção, histórico de viagens, tarefas e chat com os motoristas.
- **Administrador (gestor)**: indicadores, funcionários, acidentes, custos e avarias, horas extras,
  tarefas enviadas ao tráfego e dados da empresa.

O projeto tem duas partes: uma API REST em **ASP.NET Core (.NET 10)** com **EF Core + PostgreSQL**, e um app
**Angular 22** que roda no navegador (computador e celular).

**Sistema no ar:** https://lui-limpezaurbanainteligente.vercel.app · API: https://lui-api-cok2.onrender.com
(teste em [`/health`](https://lui-api-cok2.onrender.com/health)).

---

## Sumário

- [Tecnologias](#tecnologias)
- [Estrutura do repositório](#estrutura-do-repositório)
- [Rodar localmente](#rodar-localmente)
- [Ambientes](#ambientes)
- [Primeiro acesso e usuários](#primeiro-acesso-e-usuários)
- [Funcionalidades por perfil](#funcionalidades-por-perfil)
- [Regras de negócio](#regras-de-negócio)
- [Pontuação e ranking](#pontuação-e-ranking)
- [Fotos e armazenamento](#fotos-e-armazenamento)
- [Modo offline](#modo-offline)
- [Segurança](#segurança)
- [Arquitetura da API](#arquitetura-da-api)
- [Arquitetura do front](#arquitetura-do-front)
- [Endpoints](#endpoints)
- [Testes e qualidade](#testes-e-qualidade)
- [Docker](#docker)
- [Deploy (produção)](#deploy-produção)
- [Validação online (Postman e Swagger)](#validação-online-postman-e-swagger)
- [Problemas comuns](#problemas-comuns)

---

## Tecnologias

| Camada | Tecnologias |
| --- | --- |
| API | .NET 10, ASP.NET Core (controllers), Entity Framework Core 9 + Npgsql (PostgreSQL), JWT Bearer, Swagger, Rate Limiting nativo, AWSSDK.S3 |
| Banco | PostgreSQL 15+ (em produção, Supabase) |
| Front | Angular 22 (componentes standalone, signals, sem zone.js), Angular CDK (arrastar e soltar, menus), Tailwind CSS 4, Chart.js, ícones Lucide |
| Testes | xUnit (API), Vitest (Angular) |
| Hospedagem | Vercel (front), Render com Docker (API), Supabase (banco PostgreSQL e fotos no Storage) |

## Estrutura do repositório

```
LUI/
├── LUI.API/                     a API
│   ├── Controllers/             rotas HTTP (só recebem, chamam o serviço e respondem)
│   ├── Services/                regras de negócio
│   ├── Repositories/            acesso ao banco (EF Core)
│   ├── Models/                  entidades e constantes (status, perfis, regras de pontos)
│   ├── DTOs/                    o que entra e sai da API (com validação)
│   ├── Mapeamentos/             conversão entidade <-> DTO
│   ├── Data/                    AppDbContext, configurações das tabelas e semente inicial
│   ├── Migrations/              migrations do EF Core (aplicadas sozinhas ao subir)
│   ├── Armazenamento/           onde ficam as fotos (bucket S3 como o Supabase Storage ou o Cloudflare R2, ou o banco no ambiente local)
│   ├── Configuracao/            extensões do Program.cs (banco, JWT, Swagger, limite de login, armazenamento)
│   ├── Seguranca/               políticas por perfil, claims e validação da sessão
│   ├── Filtros/                 tratamento de erros e bloqueio do primeiro acesso
│   └── Utilitarios/             placa, CPF, datas, horário de Brasília, leitura de imagens
├── LUI.Tests/                   testes xUnit das regras (com repositórios falsos em memória)
├── front/                       o app Angular
│   └── src/app/
│       ├── core/                autenticação, serviços de dados, fila offline, modelos
│       ├── shared/              componentes e utilitários compartilhados
│       ├── login/               login e troca de senha do primeiro acesso
│       ├── motorista/           telas do motorista
│       ├── trafego/             telas do agente de tráfego
│       └── administracao/       telas do administrador
├── Dockerfile                   3 estágios: Angular, API, imagem final
├── docker-compose.yml           API + PostgreSQL para teste local
└── LUI.sln
```

Na raiz do repositório ficam este `README.md` e o `render.yaml`, que cria a API no Render.
`LUI/front/vercel.json` configura a Vercel.

## Rodar localmente

Requisitos: **Git**, **SDK do .NET 10**, **Node.js 22.22+ ou 24.15+** e **PostgreSQL 15 ou mais novo**.

### 0. Baixar o projeto

```bash
git clone https://github.com/cellecode/LUI-V5.git
cd LUI-V5
```

Os caminhos abaixo partem da raiz do repositório (a pasta `LUI-V5/`).

### 1. API

1. Ligue o PostgreSQL. No Ubuntu, por exemplo:

   ```bash
   sudo apt install postgresql
   sudo -u postgres psql -c "ALTER USER postgres PASSWORD 'postgres';" -c "CREATE DATABASE luidb;"
   ```

2. Em `LUI/LUI.API/appsettings.Development.json`, confira usuário, senha e banco em `ConnectionStrings:ConexaoBanco`
   (o padrão é `Host=127.0.0.1;Port=5432;Database=luidb;Username=postgres;Password=postgres`).
   Para usar outro banco sem mexer no arquivo, defina a variável `ConnectionStrings__ConexaoBanco`.
3. Na pasta `LUI/LUI.API/`:

   ```bash
   dotnet run --launch-profile https
   ```

   Ou abra `LUI.sln` no Visual Studio e use F5 com o perfil **https**.

4. Ao subir, a API aplica sozinha as migrations de `Migrations/` (não é preciso rodar `Add-Migration`
   nem `Update-Database`) e cria o administrador inicial.
5. A API fica em `https://localhost:58474`. O Swagger fica em https://localhost:58474/swagger
   (só em Development e Staging).

### 2. Angular

Na pasta `LUI/front/` (não na raiz do repositório, que não tem o `package.json` do app):

```bash
npm install
npm start
```

Abra http://localhost:4200. O Angular fala com a API pelo proxy de desenvolvimento
(`LUI/front/proxy.conf.json`, que aponta para `https://localhost:58474`). Se a porta da API mudar,
ajuste o `target` desse arquivo.

## Ambientes

A API escolhe a configuração pela variável `ASPNETCORE_ENVIRONMENT`. Cada ambiente tem o próprio banco e os
próprios segredos.

| Ambiente | Como sobe | Configuração | Banco | Swagger |
| --- | --- | --- | --- | --- |
| **Desenvolvimento** (`Development`) | `dotnet run --launch-profile https` + `npm start` ([Rodar localmente](#rodar-localmente)) | `LUI/LUI.API/appsettings.Development.json` | PostgreSQL local `luidb` | Ligado |
| **Homologação** (`Staging`) | `cd LUI && docker compose up --build` ([Docker](#docker)), com a API servindo o Angular como em produção | `LUI/LUI.API/appsettings.Staging.json` e variáveis do `LUI/docker-compose.yml` | PostgreSQL em container (`localhost:5433`) | Ligado |
| **Produção** (`Production`) | Deploy automático a cada push na `main` ([Deploy](#deploy-produção)) | Só variáveis de ambiente no Render | Supabase (PostgreSQL gerenciado) | Desligado (liga com `Swagger__Habilitado=true`) |

Em todos os ambientes a API aplica as migrations ao subir, e `GET /health` informa o ambiente em uso
(`"ambiente": "Production"`, por exemplo). Fotos vão para o bucket S3 quando `Armazenamento__*` está definido
(produção); sem isso, ficam no banco.

## Primeiro acesso e usuários

- **Administrador inicial**: matrícula `admin`, senha definida em `Admin:SenhaInicial`
  (em desenvolvimento, `Admin@12345`).
- **Funcionários** (motoristas e agentes de tráfego) são cadastrados pelo administrador com matrícula e CPF.
- No primeiro login, a senha é o **CPF** (só números). A API então só libera a troca de senha: até escolher uma
  senha nova, qualquer outra rota responde 403.
- A nova senha precisa ter **no mínimo 8 caracteres**, ser diferente da atual e não pode ser o CPF.
- O administrador pode **redefinir o acesso** de um funcionário (a senha volta a ser o CPF) e **inativar**
  o acesso. Funcionário não é excluído, só inativado, para não perder o histórico.

## Funcionalidades por perfil

### Motorista (`/motorista`)

| Tela | O que faz |
| --- | --- |
| Início | Missão do dia vinda da escala publicada (caminhão, rota, turno, horário), escala completa, ranking, botões de atraso e acidente |
| Jornada | Check-in, checklist de saída, pontos de coleta com foto, checklist de retorno, requerimento de manutenção, comprovante do bafômetro (foto ou PDF), peso coletado e equipe |
| Missão concluída | Resumo da jornada e pontos ganhos |
| Chat | Conversa com o tráfego |
| Perfil | Foto, estatísticas, troca de senha e viagens anteriores |
| Ranking | Melhores motoristas do mês |

A escala é atualizada sozinha a cada 30 segundos. O chat e o estado da operação são atualizados a cada 8 segundos.

### Agente de tráfego (`/dashboard` e demais)

| Tela | O que faz |
| --- | --- |
| Início | Kanban **Demanda do dia** (Pendente, Em progresso, Concluído) e **Prioridades do gestor** |
| Painel de operações | Jornadas em andamento, progresso da rota, alertas de atraso e acidente, atender chamado |
| Escalas | Criar, editar, publicar e excluir escalas por dia e turno; o condutor é escolhido entre os motoristas ativos |
| Rotas | Cadastro das rotas de coleta e seus pontos (usados na jornada do motorista) |
| Status da frota | Veículos com grandes estragos, registrados manualmente pelo tráfego (Parado, Em manutenção, Resolvido) |
| Requerimentos de manutenção | Viagens em que o motorista apontou defeito ou preencheu o requerimento; gera PDF |
| Histórico | Viagens concluídas com checklists, inconformidades, comprovante do bafômetro e fotos dos pontos de coleta; gera relatório em PDF |
| Melhores do mês | Ranking dos setores |
| Chat | Conversas com os motoristas |
| Notificações | Check-ins, alertas e mensagens |

### Administrador (`/administracao`)

| Tela | O que faz |
| --- | --- |
| Visão geral | Indicadores de produtividade (toneladas, horas, avarias, frota ativa) com gráficos |
| Usuários | Cadastro, edição, inativação e redefinição de acesso dos funcionários |
| Alertas de acidente | Acidentes informados pelos motoristas, com registro de ciência |
| Avarias e custos | Custos mensais |
| Horas extras | Horas extras mensais por setor |
| Tarefas para o tráfego | Envia tarefas priorizadas e acompanha o andamento feito pelo tráfego |
| Destaques do mês | Ranking |
| Perfil e empresa | Dados do gestor e da empresa (nome, CNPJ, logo, contato) usados nos documentos |

## Regras de negócio

**Escala e check-in**
- O motorista só vê escalas **publicadas**. Rascunho é trabalho interno do tráfego.
- A linha da escala é ligada ao motorista pela chave do cadastro (`CondutorId`), não pelo nome.
- Para publicar, toda linha preenchida precisa de condutor e placa.
- No check-in, a API usa a linha do motorista na escala publicada (a do dia; se não houver, a próxima).
  **Veículo, rota e horários vêm da escala, nunca do app.** Sem escala, o check-in é recusado.
- Um motorista só pode ter uma jornada aberta por vez.
- Depois do check-in, a jornada guarda os dados da escala daquele momento. Mudanças posteriores na escala
  não alteram uma jornada já iniciada.

**Fim da jornada, frota e requerimentos**
- Defeitos do checklist e o requerimento de manutenção ficam na viagem e aparecem apenas em
  **Requerimentos de manutenção**.
- **Status da frota** mostra só veículos registrados manualmente pelo tráfego. Só pode haver uma ocorrência
  aberta por placa.

**Tarefas**
- Toda tarefa da Demanda do dia nasce em Pendente.
- **Tarefa concluída não muda mais de status** (a tela trava o cartão e a API recusa). Título, responsável
  e prazo ainda podem ser editados.
- Nas tarefas da administração, só o administrador muda a prioridade e só o tráfego muda o andamento.
  Prioridade concluída exige o canal de entrega (e-mail ou WhatsApp).

**Dados**
- Placa nos formatos `ABC-1234` ou Mercosul `ABC1D23`; horários em `HH:mm`; datas em `aaaa-mm-dd`.
- Matrícula e CPF são únicos.
- Fotos e logos só são aceitos como imagem enviada pelo app (JPEG, PNG, WEBP ou GIF, até 5 MB).
  O banco guarda só a URL de cada imagem (veja [Fotos e armazenamento](#fotos-e-armazenamento)).
- Datas e horários de pontuação usam o horário de Brasília.

## Pontuação e ranking

Os pontos são concedidos pela API, uma única vez por evento.

| Setor | Regra | Pontos |
| --- | --- | --- |
| Motoristas | Concluir a jornada | 200 |
| Motoristas | Sair da garagem no horário (tolerância de 10 min) | 100 |
| Motoristas | Voltar no horário previsto (tolerância de 10 min) | 50 |
| Motoristas | Voltar sem defeito novo no veículo | 20 |
| Tráfego | Concluir tarefa do setor | 100 |
| Tráfego | Concluir tarefa do gestor | 300 |
| Tráfego | Atender chamado de acidente | 200 |

Os horários previstos vêm da escala, por isso o app não consegue alterar os pontos de horário.

## Fotos e armazenamento

As imagens (comprovante do bafômetro, fotos dos pontos de coleta, foto de perfil e logo da empresa) **não ficam no banco**:
ficam num bucket de arquivos, e o banco guarda **só a URL** de cada uma. Na viagem, as URLs ficam na lista
JSON da coluna `FotosJson`:

```json
[
  { "id": "bafometro", "url": "https://pub-xxxx.r2.dev/viagens/v-123/bafometro-4a1e....jpg", "legenda": "Comprovante do bafômetro", "enviadaEm": "..." },
  { "id": "f-1", "url": "https://pub-xxxx.r2.dev/viagens/v-123/f-1-9f2c....jpg", "legenda": "Ponto 1 — Rua A", "enviadaEm": "..." }
]
```

- O app envia a foto para a API, que a grava no bucket e salva a URL.
- O **comprovante do bafômetro** é o primeiro anexo da viagem, antes das fotos dos pontos de coleta, e
  aparece no histórico e no relatório em PDF. Ele pode ser foto ou PDF (o PDF aparece como um cartão que abre
  o arquivo). Os outros anexos só aceitam imagem.
- As URLs são **públicas**: qualquer funcionário abre a foto direto (histórico, requerimentos, relatórios em
  PDF, ranking), sem login extra nem link que expira. Cada arquivo tem um nome aleatório impossível de adivinhar.
- Ao trocar ou remover a foto de perfil ou a logo, a imagem antiga é apagada do bucket.
- Pastas no bucket: `viagens/<id da viagem>/`, `perfis/<id do usuário>/` e `empresa/`.
- A API fala com o bucket pelo **protocolo S3**, então funciona com **Supabase Storage** (o padrão do projeto),
  Cloudflare R2, Backblaze B2 ou Amazon S3. Para trocar de serviço basta mudar as variáveis
  `Armazenamento__*` no Render, sem alterar código.
- **Sem armazenamento configurado** (como no desenvolvimento local), as imagens continuam no banco, como antes.
  Em produção, a API avisa no log se isso acontecer.
- Fotos antigas, gravadas no banco antes desta mudança, continuam aparecendo normalmente.

## Modo offline

O motorista pode trabalhar sem internet. O que ele faz fica numa fila no `localStorage` (uma por matrícula) e
é enviado na mesma ordem quando a conexão volta. O check-in e o fim da jornada levam um identificador gerado
no aparelho, então um reenvio não duplica a jornada nem os pontos. Se a API recusar um item da fila por dado
inválido, o app avisa o usuário.

## Segurança

- **JWT** com validade definida e, a cada requisição, conferência de que o usuário existe, está ativo e que o
  token não foi revogado. Trocar a senha, redefinir o acesso ou inativar o usuário encerra as sessões dele.
- **Políticas por perfil** em todas as rotas (motorista, agente de tráfego, administrador).
- Cada motorista só acessa a própria jornada, as próprias viagens e o próprio chat.
- Senhas com hash (`PasswordHasher` do ASP.NET Core).
- Login com mensagem única para matrícula ou senha erradas e **limite de 10 tentativas por minuto por IP**
  (responde 429 depois disso).
- Documentos gerados para impressão escapam todo texto vindo do usuário.
- Nenhum segredo de produção fica no repositório: em produção tudo vem de variáveis de ambiente.

## Arquitetura da API

```
Requisição -> Controller -> Service (regras) -> Repository (EF Core) -> PostgreSQL
```

- **Controllers** só recebem a requisição, pegam o usuário do token e chamam o serviço.
- **Services** concentram as regras e lançam exceções de negócio:
  `RegraNegocioException` (400), `AcessoNegadoException` (403), `NaoEncontradoException` (404),
  `ConflitoException` (409).
- **TratamentoErrosFilter** transforma qualquer exceção em `{ "mensagem": "..." }` com o status certo.
- **PrimeiroAcessoFilter** bloqueia quem ainda usa a senha provisória.
- **Repositories** isolam o EF Core, o que permite testar os serviços com repositórios falsos em memória.
- A injeção de dependência é registrada no `Program.cs`, uma linha por serviço.

## Arquitetura do front

- **Componentes standalone** com **signals** e detecção de mudanças sem zone.js.
- Rotas com **lazy loading** por perfil e `perfilGuard`, que manda cada perfil para a própria área.
- `ColecaoStore` é a base dos serviços de dados: estado de carregamento, erro, cache em signal e
  atualizações otimistas (a tela muda na hora e desfaz se a API recusar).
- `authInterceptor` envia o token e trata o 401 (volta para o login).
- Não há dados fixos nem API simulada: toda leitura e gravação passa pela API (`/api`).

## Endpoints

| Recurso | Rotas | Perfil |
| --- | --- | --- |
| Autenticação | `POST /api/auth/login` (máx. 10 tentativas por minuto por IP), `GET /api/auth/me`, `POST /api/auth/logout` | login público |
| Minha conta | `GET /api/usuarios/me/estatisticas`, `PATCH /api/usuarios/me`, `POST /api/usuarios/me/senha` | todos |
| Ranking | `GET /api/ranking/{setor}` | todos |
| Empresa | `GET /api/empresa` | todos |
|  | `PATCH /api/empresa` | administrador |
| Funcionários | `GET, POST /api/funcionarios`; `GET, PUT, PATCH /api/funcionarios/{id}`; `POST /api/funcionarios/{id}/redefinir-acesso` (não há exclusão: o funcionário é inativado) | administrador |
| Escalas | `GET /api/escalas`, `GET /api/escalas/{id}` (o motorista só vê as publicadas) | todos |
|  | `GET /api/escalas/condutores`, `POST`, `PUT /{id}`, `DELETE /{id}` | agente de tráfego |
| Rotas | `GET /api/rotas`, `GET /api/rotas/{id}` | tráfego e administrador |
|  | `POST`, `PUT /{id}`, `DELETE /{id}` | agente de tráfego |
| Jornada do motorista | `GET /api/minha-jornada`, `POST /api/jornadas` (check-in: veículo, rota e horários vêm da escala publicada), `PATCH /api/jornadas/{id}`, `POST /api/jornadas/{id}/finalizar`, `POST /api/alertas`, `GET /api/minhas-viagens`, `GET /api/minhas-viagens/{id}` | motorista |
| Operações e viagens | `GET /api/operacoes`, `GET /api/viagens`, `GET /api/viagens/{id}`, `GET /api/requerimentos-manutencao` | tráfego e administrador |
|  | `PATCH /api/operacoes/{id}` (atender chamado) | agente de tráfego |
| Chat | `GET, POST /api/conversas`; `GET, POST /api/conversas/{id}/mensagens`; `POST /api/conversas/{id}/lida` | agente de tráfego |
|  | `GET, POST /api/minha-conversa/mensagens` | motorista |
| Notificações | `GET /api/notificacoes`, `POST /api/notificacoes/{id}/lida`, `POST /api/notificacoes/lidas` | agente de tráfego |
| Frota | `GET /api/frota`, `GET /api/frota/{id}` | tráfego e administrador |
|  | `POST`, `PUT /{id}`, `PATCH /{id}`, `DELETE /{id}` (só veículos registrados manualmente) | agente de tráfego |
| Tarefas (Demanda do dia) | `GET /api/tarefas`, `GET /api/tarefas/{id}` | tráfego e administrador |
|  | `POST`, `PUT /{id}`, `PATCH /{id}` (tarefa concluída não muda de status), `DELETE /{id}` | agente de tráfego |
| Tarefas da administração | `GET /api/tarefas-administracao`, `GET /{id}`, `PATCH /{id}`; `GET /api/prioridades` | tráfego e administrador |
|  | `POST /api/tarefas-administracao` | administrador |
|  | `PATCH /api/prioridades/{id}` | agente de tráfego |
| Acidentes | `GET /api/acidentes`, `PATCH /api/acidentes/{id}` | administrador |
| Indicadores | `GET /api/indicadores/produtividade` | administrador |
| Custos e avarias | `GET, POST /api/custos-avarias`; `GET, PUT, DELETE /api/custos-avarias/{aaaa-mm}` | administrador |
| Horas extras | `GET, POST /api/horas-extras`; `GET, PUT, DELETE /api/horas-extras/{aaaa-mm}` | administrador |
| Saúde | `GET /health` (200 se o banco responder, 503 se não) | público |

Erros sempre voltam como `{ "mensagem": "..." }`, com status 400, 401, 403, 404, 409, 429 ou 500.
A documentação interativa de cada rota está no Swagger.

## Testes e qualidade

```bash
cd LUI && dotnet test           # testes da API
cd LUI/front && npm test        # testes do Angular
cd LUI/front && npm run build   # build de produção, com TypeScript e templates em modo estrito
cd LUI/front && npx prettier --check "src/**/*.{ts,html,css,scss}"   # formatação
```

- Os testes da API cobrem as regras de escala, jornada e check-in, pontuação, frota, tarefas, chat, perfil,
  senha, empresa, indicadores, placa, datas e armazenamento de fotos (com um cliente S3 falso), usando
  repositórios falsos em memória (sem banco).
- A API e o front compilam sem avisos.

## Docker

Sobe o ambiente de **homologação** (`Staging`):

```bash
cd LUI && docker compose up --build
```

Sobe a API em http://localhost:8080 (com Swagger) e o PostgreSQL em `localhost:5433`. As senhas de teste podem ser
trocadas pelas variáveis `POSTGRES_PASSWORD`, `JWT_KEY` e `ADMIN_SENHA`.

O `Dockerfile` tem 3 estágios: compila o Angular, compila a API colocando o Angular em `wwwroot` e gera
uma imagem final só com o runtime. Em produção, a própria API serve o app Angular, e qualquer rota fora de
`/api` cai no `index.html`.

## Deploy (produção)

Em produção o LUI fica em três serviços, todos com plano gratuito e sem cartão de crédito:

```
Navegador ──> Vercel (app Angular) ──/api──> Render (API .NET, Docker) ──> Supabase (PostgreSQL)
    │                                                │
    └──────────── fotos (URL pública) ───────> Supabase Storage <── envio das fotos
```

| Serviço | O que faz |
| --- | --- |
| **Vercel** | Serve as telas (app Angular) e repassa toda chamada `/api/...` para a API |
| **Render** | Roda a API .NET num container Docker |
| **Supabase** | Guarda o banco PostgreSQL e as fotos (Storage, pelo protocolo S3) |

A Vercel repassa `/api/...` para a API no Render (regra em `LUI/front/vercel.json`). Para o navegador, tudo fica na
mesma origem, então não é preciso liberar CORS.

**Endereço atual do app:** https://lui-limpezaurbanainteligente.vercel.app

**Endereço atual da API:** https://lui-api-cok2.onrender.com (teste em `/health`).

### 1. Banco no Supabase (plano gratuito)

1. Em https://supabase.com/dashboard, crie um projeto. Anote a **senha do banco** que você definir, e escolha
   uma região nos EUA, perto do Render.
2. Clique em **Connect** e copie os dados do **Session pooler** (o Render não acessa a conexão direta, que é só
   IPv6). O usuário tem o formato `postgres.<ID_DO_PROJETO>`.
3. Monte a connection string no formato do .NET (chave=valor separados por `;`):

   ```
   Host=HOST_DO_POOLER;Port=5432;Database=postgres;Username=postgres.ID_DO_PROJETO;Password=SENHA;SSL Mode=Require;
   ```

   - `HOST_DO_POOLER` é o host mostrado pelo Supabase, como `aws-1-us-west-1.pooler.supabase.com`.
   - A senha é a **do banco** (Database password), não a do login no site nem as chaves `sb_...`. Se esqueceu,
     gere outra em **Database > Settings > Reset database password** e clique em **Reset password** para salvar.
   - **Não use a versão URI** (`postgresql://...`) que o Supabase também mostra: o .NET não aceita esse formato.
   - Evite senha com `;`, que quebra a string.

As tabelas são criadas sozinhas pela API no primeiro start (migrations). No plano gratuito, o Supabase pausa
o projeto depois de alguns dias sem nenhum acesso; ele volta pelo botão **Restore** no painel.

### 2. Fotos no Supabase Storage

1. No mesmo projeto do Supabase, abra **Storage** e clique em **New bucket**. Dê o nome `lui-fotos` e marque
   **Public bucket** (é o que permite a qualquer funcionário abrir as fotos pelo link).
2. Em **Storage > S3** (seção Configuration), confira se a conexão pelo protocolo S3 está ligada e anote a
   **Region** (ex.: `us-west-1`).
3. Ainda nessa tela, em **S3 Access Keys**, clique em **New access key**. Anote o **Access key ID** e o
   **Secret access key** (o secret só aparece uma vez). Não use as chaves de API `sb_publishable_` e `sb_secret_`:
   elas não servem para o S3.

Prefere o Cloudflare R2 (mais espaço grátis, mas pede cartão)? Crie o bucket em **R2 Object Storage**, habilite o
acesso público (**R2.dev subdomain**), crie um token **Object Read & Write** e use os valores de R2 da tabela de
variáveis abaixo.

### 3. API no Render

1. Em https://dashboard.render.com, clique em **New > Blueprint** e escolha este repositório.
   O Render lê o `render.yaml` da raiz e cria o serviço `lui-api` (Docker, com o `LUI/Dockerfile`).
2. Preencha as variáveis pedidas:
   - `ConnectionStrings__ConexaoBanco`: a connection string do passo 1;
   - `Admin__SenhaInicial`: a senha do administrador `admin` (use uma senha forte);
   - `Armazenamento__ServiceUrl`: `https://<ID_DO_PROJETO>.storage.supabase.co/storage/v1/s3`;
   - `Armazenamento__Regiao`: a região do passo 2 (ex.: `us-west-1`);
   - `Armazenamento__Bucket`: `lui-fotos`;
   - `Armazenamento__ChaveAcesso` e `Armazenamento__ChaveSecreta`: o Access key ID e o Secret access key;
   - `Armazenamento__UrlPublica`: `https://<ID_DO_PROJETO>.supabase.co/storage/v1/object/public/lui-fotos`.
   O `Jwt__Key` é gerado pelo próprio Render.
   Cole os valores sem aspas e sem espaços nas pontas. Para mudar depois: serviço **lui-api > Environment**.
3. Espere o deploy (o primeiro leva de 5 a 10 minutos) e abra `<ENDEREÇO DO RENDER>/health`. Deve responder
   `"status": "online"`. Na primeira subida, a API cria as tabelas e o usuário `admin`.

O Render acrescenta um sufixo quando o nome já está em uso (o deste projeto é `lui-api-cok2.onrender.com`).
O endereço usado pela Vercel fica em `LUI/front/vercel.json`: se o serviço for recriado com outro endereço,
atualize esse arquivo.

### 4. Front na Vercel

1. Em https://vercel.com/new, importe este repositório.
2. Em **Root Directory**, clique em **Edit** e escolha `LUI/front`. **Sem isso o build falha**, porque a raiz do
   repositório não tem o `package.json` do app. O resto vem do `vercel.json` (framework Angular,
   build `npm run build`, saída `dist/lui-angular/browser`); não é preciso criar variáveis de ambiente.
3. Clique em **Deploy** e abra o endereço que a Vercel mostrar.
4. Entre com a matrícula `admin` e a senha de `Admin__SenhaInicial`, troque a senha quando o sistema pedir e
   envie uma foto de perfil para conferir o caminho até o Storage.

A cada push na `main`, a Vercel e o Render publicam a versão nova sozinhos.

### Variáveis de ambiente da API

| Variável | Para quê |
| --- | --- |
| `ConnectionStrings__ConexaoBanco` | String de conexão do PostgreSQL (Supabase, session pooler) |
| `Jwt__Key` | Chave do token, com 32 caracteres ou mais |
| `Admin__SenhaInicial` | Senha do primeiro administrador |
| `PORT` | Porta (o Render informa sozinho) |
| `Swagger__Habilitado` | Opcional. `true` liga o Swagger em produção |
| `Armazenamento__ServiceUrl` | Endpoint S3 (Supabase: `https://<ID_DO_PROJETO>.storage.supabase.co/storage/v1/s3`; R2: `https://<ID_DA_CONTA>.r2.cloudflarestorage.com`) |
| `Armazenamento__Regiao` | Região da assinatura S3 (Supabase: a região do projeto, ex.: `us-west-1`; R2: `auto`) |
| `Armazenamento__Bucket` | Nome do bucket |
| `Armazenamento__ChaveAcesso` | Access Key ID |
| `Armazenamento__ChaveSecreta` | Secret Access Key |
| `Armazenamento__UrlPublica` | Endereço público do bucket (Supabase: `https://<ID_DO_PROJETO>.supabase.co/storage/v1/object/public/<BUCKET>`; R2: `https://pub-xxxx.r2.dev`) |

Nenhum segredo de produção vai para o repositório.

### Observações do plano gratuito

- O Render gratuito **desliga a API depois de 15 minutos sem uso**. O primeiro acesso depois disso demora
  cerca de 1 minuto. Se a primeira tentativa de login falhar nesse momento, espere e tente de novo.
- No Supabase gratuito, o projeto é **pausado depois de alguns dias sem nenhum acesso** (banco e fotos juntos).
  Ele volta pelo botão **Restore** no painel.
- Espaço gratuito aproximado: cerca de 500 MB de banco e 1 GB de fotos no Supabase. Como as fotos são reduzidas
  no celular e o banco guarda só os links, isso dura bastante. Se o Storage encher, dá para mandar as fotos novas
  para o Cloudflare R2 trocando só as variáveis `Armazenamento__*` (as antigas continuam abrindo).
- A API também serve o Angular no endereço do Render, porque o Dockerfile inclui o build. Isso serve de reserva
  se a Vercel estiver fora, mas o endereço da Vercel é o que deve ser usado pelos usuários.

## Validação online (Postman e Swagger)

1. **Saúde:** `GET https://lui-api-cok2.onrender.com/health` deve responder `200` com
   `{ "status": "online", "ambiente": "Production", ... }`. Se demorar, a API está acordando (até 1 minuto no
   plano gratuito).
2. **Login no Postman:** `POST https://lui-api-cok2.onrender.com/api/auth/login` com o corpo (raw, JSON):

   ```json
   { "matricula": "admin", "senha": "SUA_SENHA" }
   ```

   A resposta traz o campo `token`. Se a senha ainda for a provisória, as outras rotas respondem `403` até a
   troca (`POST /api/usuarios/me/senha`).
3. **Rota protegida:** em **Authorization**, escolha **Bearer Token** e cole o `token`. Depois teste, por exemplo,
   `GET /api/auth/me` (dados do usuário) e `GET /api/funcionarios` (como administrador). Sem token, a resposta é `401`.
4. **Erros esperados:** dados inválidos voltam `400` com `{ "mensagem": "..." }`, perfil sem permissão volta `403`
   e mais de 10 logins por minuto no mesmo IP voltam `429`.
5. **Pelo app:** abra https://lui-limpezaurbanainteligente.vercel.app, entre como `admin`, cadastre um motorista,
   publique uma escala com ele e faça a jornada pelo celular com a matrícula do motorista.

O Swagger fica em `/swagger` nos ambientes de desenvolvimento e homologação (e em produção se
`Swagger__Habilitado=true`).

## Problemas comuns

| Sintoma | Causa e solução |
| --- | --- |
| Abre uma tela diferente ao rodar `npm start` | O comando foi rodado fora de `front/`, e o npm achou outro `package.json` numa pasta acima. Rode dentro de `LUI/front/`. |
| `dotnet run` reclama da versão do .NET | O projeto precisa do SDK do .NET 10 (`dotnet --list-sdks`). |
| Tela com "Sem conexão com o servidor" | Local: a API não está no ar ou a porta do `proxy.conf.json` está diferente da porta da API. Produção: a API no Render está acordando (aguarde 1 minuto) ou o endereço em `vercel.json` está errado. |
| Aviso de certificado no Swagger | O certificado HTTPS de desenvolvimento não é confiável. Rode `dotnet dev-certs https --trust` ou aceite o aviso. |
| "Muitas tentativas de login" | Limite de 10 tentativas por minuto por IP. Aguarde um minuto. |
| Envio de foto falha com "InvalidAccessKeyId" | Foram usadas as chaves de API do Supabase (`sb_publishable_`/`sb_secret_`) em vez das chaves S3 de **Storage > S3 > S3 Access Keys**. O Access key ID e o secret precisam ser da mesma chave. |
| Foto enviada não abre (erro 403 ou 404) | O acesso público do bucket não foi habilitado, ou `Armazenamento__UrlPublica` não é o endereço público dele. |
| API não sobe: "Format of the initialization string does not conform to specification starting at index 0" | A `ConnectionStrings__ConexaoBanco` está em formato errado: foi colada a versão URI (`postgresql://...`), sobrou aspa ou espaço no começo, ou o nome da variável foi junto. O valor precisa começar com `Host=`. |
| API não sobe: "Failed to connect" ou "password authentication failed" | Confira a connection string: no Supabase, use o **Session pooler**, o usuário `postgres.<ID_DO_PROJETO>` e `SSL Mode=Require`. Veja também se o projeto não está pausado. |
| Motorista sem missão no início | Ele não está em nenhuma escala publicada de hoje em diante. O tráfego precisa publicar a escala com ele como condutor. |

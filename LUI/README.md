# LUI - Limpeza Urbana Inteligente (API)

API REST em ASP.NET Core (.NET 10) com EF Core + MySQL e autenticação JWT. Atende o app Angular do LUI
(motorista, agente de tráfego e administrador).

## Estrutura

```
LUI/
├── LUI.API/            a API (Controllers, Services, Repositories, Models, DTOs, Data...)
├── LUI.Tests/          testes xUnit das regras
├── front/              o Angular (copie aqui o projeto do front)
├── Dockerfile          3 estágios: Angular, API, imagem final
├── docker-compose.yml  API + MySQL para teste local
└── LUI.sln
```

## Rodar no Visual Studio

1. Abra `LUI.sln`.
2. Em `LUI.API/appsettings.Development.json`, troque `TROQUE_PELA_SUA_SENHA` pela senha do seu MySQL local.
3. No Console do Gerenciador de Pacotes (projeto padrão `LUI.API`): `Add-Migration Inicial`.
4. F5. Ao subir, a API aplica as migrations e cria o administrador (`admin` / senha de `Admin:SenhaInicial`).
5. Swagger: `/swagger` (só em Development e Staging).

## Variáveis de ambiente (produção)

| Variável | Para quê |
| --- | --- |
| `ConnectionStrings__ConexaoBanco` | String de conexão do MySQL |
| `Jwt__Key` | Chave do token, com 32 caracteres ou mais |
| `Admin__SenhaInicial` | Senha do primeiro administrador |
| `PORT` | Porta (o Render informa sozinho) |
| `Swagger__Habilitado` | Opcional. `true` liga o Swagger em produção |

Nenhum segredo vai para o repositório.

## Endpoints

| Recurso | Rotas | Perfil |
| --- | --- | --- |
| Autenticação | `POST /api/auth/login`, `GET /api/auth/me`, `POST /api/auth/logout` | login público |
| Minha conta | `PATCH /api/usuarios/me`, `POST /api/usuarios/me/senha` | todos |
| Funcionários | `GET, POST /api/funcionarios`; `GET, PUT, PATCH, DELETE /api/funcionarios/{id}`; `POST /api/funcionarios/{id}/redefinir-acesso` | administrador |
| Frota | `GET /api/frota`, `GET /api/frota/{id}` | tráfego e administrador |
|  | `POST`, `PUT /{id}`, `PATCH /{id}`, `DELETE /{id}` | agente de tráfego |
| Tarefas | `GET /api/tarefas`, `GET /api/tarefas/{id}` | tráfego e administrador |
|  | `POST`, `PUT /{id}`, `PATCH /{id}`, `DELETE /{id}` | agente de tráfego |
| Custos e avarias | `GET, POST /api/custos-avarias`; `GET, PUT, DELETE /api/custos-avarias/{aaaa-mm}` | administrador |
| Horas extras | `GET, POST /api/horas-extras`; `GET, PUT, DELETE /api/horas-extras/{aaaa-mm}` | administrador |
| Saúde | `GET /health` | público |

Erros sempre voltam como `{ "mensagem": "..." }` (400, 401, 403, 404, 409 ou 500).

## Docker

```
docker compose up --build
```

A API sobe em http://localhost:8080 (com Swagger) e o MySQL em `localhost:3307`.

## Testes

```
dotnet test
```

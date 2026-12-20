using LUI.API.Configuracao;
using LUI.API.Repositories;
using LUI.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1) PORTA (nuvem): o Render informa a porta pela variavel PORT
// ---------------------------------------------------------------
var porta = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(porta))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{porta}");
}

// ---------------------------------------------------------------
// 2) CONTROLLERS, BANCO, SEGURANCA E SWAGGER (detalhes em Configuracao/)
// ---------------------------------------------------------------
builder.Services.AddControllersDoLui();
builder.Services.AddBancoDeDados(builder.Configuration);
builder.Services.AddAutenticacaoJwt(builder.Configuration);
builder.Services.AddSwaggerDeTeste();
builder.Services.AddLimiteDeLogin();
builder.Services.AddArmazenamentoDeImagens(builder.Configuration);

// ---------------------------------------------------------------
// 3) INJECAO DE DEPENDENCIA (um por um, como no EliteWaySchool)
// ---------------------------------------------------------------
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IVeiculoRepository, VeiculoRepository>();
builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<ITarefaAdministracaoRepository, TarefaAdministracaoRepository>();
builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IEscalaRepository, EscalaRepository>();
builder.Services.AddScoped<IPontuacaoRepository, PontuacaoRepository>();
builder.Services.AddScoped<IJornadaRepository, JornadaRepository>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IRotaRepository, RotaRepository>();
builder.Services.AddScoped<ICustoRepository, CustoRepository>();
builder.Services.AddScoped<IHorasExtrasRepository, HorasExtrasRepository>();
builder.Services.AddScoped<IAlertaRepository, AlertaRepository>();

builder.Services.AddScoped<ISenhaService, SenhaService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();
builder.Services.AddScoped<IFrotaService, FrotaService>();
builder.Services.AddScoped<ITarefaService, TarefaService>();
builder.Services.AddScoped<ITarefaAdministracaoService, TarefaAdministracaoService>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IEscalaService, EscalaService>();
builder.Services.AddScoped<IPontuacaoService, PontuacaoService>();
builder.Services.AddScoped<IJornadaService, JornadaService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IRotaService, RotaService>();
builder.Services.AddScoped<IAlertaService, AlertaService>();

// Indicadores do painel do gestor (toneladas, horas, avarias, frota).
builder.Services.AddScoped<IIndicadorService, IndicadorService>();

// ===============================================================
var app = builder.Build();
// ===============================================================

app.AplicarMigrationsESemente();   // cria as tabelas e o primeiro administrador
app.AvisarSeArmazenamentoNoBanco();
app.UsarSwaggerDeTeste();          // so em teste (Development/Staging ou Swagger__Habilitado=true)

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();     // na nuvem o HTTPS e feito pela propria plataforma
}

// Quando o Angular estiver na pasta wwwroot (ver Dockerfile), estas duas linhas o servem:
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapearSaude();

// Qualquer rota que nao seja da API cai no index.html do Angular (rotas como /motorista/jornada).
// So existe depois que o build do Angular for copiado para wwwroot.
app.MapFallbackToFile("{*caminho:regex(^(?!api/).*$)}", "index.html").AllowAnonymous();

app.Run();

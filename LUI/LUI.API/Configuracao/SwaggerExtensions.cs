using Microsoft.OpenApi;

namespace LUI.API.Configuracao
{
    // O Swagger existe so para TESTAR a API (e para a apresentacao do desafio).
    // Na versao final (Production) fica desligado: /swagger devolve 404.
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDeTeste(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "LUI - Limpeza Urbana Inteligente - API",
                    Version = "v1",
                    Description = "Funcionários, frota, tarefas e registros mensais do LUI."
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Faça login em /api/auth/login e cole aqui somente o token."
                });

                c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            return services;
        }

        // Liga so em Development/Staging, ou quando Swagger__Habilitado=true.
        public static WebApplication UsarSwaggerDeTeste(this WebApplication app)
        {
            var ligado = app.Environment.IsDevelopment()
                         || app.Environment.IsStaging()
                         || app.Configuration.GetValue<bool>("Swagger:Habilitado");

            if (ligado)
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "LUI API v1");
                    c.DocumentTitle = "LUI - API";
                });
            }

            return app;
        }
    }
}

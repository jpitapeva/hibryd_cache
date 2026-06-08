using Caching.Application;
using Caching.Domain;
using Caching.Infra.Cache;
using Caching.Infra.ExternalService;
using Caching.Mappings;
using Caching.WebApi.Filters;
using Caching.WebApi.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Caching.WebApi
{
    [ExcludeFromCodeCoverage]
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<KestrelServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.AddTransient<TelemetryMiddleware>();

            services.AddControllers();

            services.AddMvc(options =>
            {
                options.Filters.Add(typeof(ValidationFilter));
            });

            services.AddSettings(Configuration)
                    .AddApplicationServices(Configuration)
                    .AddDomainServices(Configuration)
                    .AddMappings()
                    .RegisterHttpClient(Configuration)
                    .AddRedisCache(Configuration);

            services.AddHybridCache(static options =>
                {
                    ////Configurações globais da biblioteca de cache híbrido, como tamanho máximo do payload e tamanho máximo da chave e opções de entrada
                    options.MaximumPayloadBytes = 1048576; // 1024 * 1024;
                    options.MaximumKeyLength = 1024;

                    options.DefaultEntryOptions = new HybridCacheEntryOptions
                    {
                        //Configuração GLOBAL para as entradas de cache de tempo de expiração
                        Expiration = TimeSpan.FromMinutes(90), //Tempo de expiração do cache distribuido(REDIS) e do cache local(MEMORY)
                        LocalCacheExpiration = TimeSpan.FromMinutes(90), //Tempo de expiração do cache local(MEMORY)
                        Flags = HybridCacheEntryFlags.None
                    };
                });

            // Configuração do Swagger
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Caching API",
                    Version = "v1",
                    Description = "API para gerenciamento de cache híbrido e Redis",
                    Contact = new OpenApiContact
                    {
                        Name = "Equipe de Desenvolvimento",
                        Email = "dev@example.com"
                    }
                });

                // Incluir comentários XML na documentação do Swagger
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            List<string> apiVersions = new List<string>() { "v1" };
            if (env.IsDevelopment() || env.IsEnvironment("Local"))
            {
                app.UseDeveloperExceptionPage();

                // Habilita o Swagger em ambiente de desenvolvimento
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    foreach (var version in apiVersions.OrderByDescending(v => v))
                        options.SwaggerEndpoint($"/swagger/{version}/swagger.json", $"{"solutionName"} {version.ToUpper()}");
                });
            }

            app.UseRouting();

            app.UseAuthorization();

            app.UseMiddleware(typeof(ErrorHandlingMiddleware));
            app.UseMiddleware<TelemetryMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
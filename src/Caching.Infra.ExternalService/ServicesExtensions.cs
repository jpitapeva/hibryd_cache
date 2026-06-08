using Caching.Domain.Interfaces.Infra.Infra.ExternalService;
using Caching.Infra.ExternalService.Configurations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Caching.Infra.ExternalService
{
    public static class ServicesExtensions
    {
        public static IServiceCollection RegisterHttpClient(this IServiceCollection services, IConfiguration configuration)
        {
            RegisterServices(services);

            services.AddHttpClient(ServicosExternos.ServicoExterno, client =>
            {
                client.BaseAddress = new Uri("https://example.com");
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.Timeout = TimeSpan.FromSeconds(100);
            });

            return services;
        }

        private static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IExternalService, Services.ExternalService>();
        }
    }
}
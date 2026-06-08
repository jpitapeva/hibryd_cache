using Caching.Domain.Interfaces.Infra.Cache;
using Caching.Domain.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Caching.Infra.Cache
{
    [ExcludeFromCodeCoverage]
    public static class StartupExtensions
    {
        public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IRedis, Redis>();
            services.AddScoped<ICacheHibrido, CacheHibrido>();

            var settings = configuration.Get<Settings>();
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration =
                    settings.ConnectionStrings.Redis.FirstOrDefault(c => c.Name.Equals("Caching"))?.ConnectionString;
            });

            return services;
        }
    }
}
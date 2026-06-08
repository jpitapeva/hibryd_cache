using Caching.Application.Cache;
using Caching.Application.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Caching.Application
{
    [ExcludeFromCodeCoverage]
    public static class ServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.RegisterServices();
            services.Validators();

            return services;
        }

        private static void Validators(this IServiceCollection services)
        {
            var assembliesToRegister = new List<Assembly>()
            {
                typeof(ServicesExtensions).Assembly
            };

            AssemblyScanner.FindValidatorsInAssemblies(assembliesToRegister).ForEach(
                pair =>
                {
                    services.AddTransient(pair.InterfaceType, pair.ValidatorType);
                });
        }

        private static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IRedisApp, RedisApp>();
            services.AddScoped<ICacheHibridoApp, CacheHibridoApp>();
        }
    }
}
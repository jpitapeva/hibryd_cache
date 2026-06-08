using Caching.Domain.Interfaces.Infra.Cache;
using Caching.Domain.Interfaces.Infra.Infra.ExternalService;
using Caching.Domain.Interfaces.Service;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Services
{
    public class CacheRedisService : ICacheRedisService
    {
        private readonly IRedis _redis;
        private readonly IExternalService _externalService;

        public CacheRedisService(IRedis redis, IExternalService externalService)
        {
            _redis = redis;
            _externalService = externalService;
        }

        public async Task<Entities.Entities> ObterValorServiceAsync(Guid id, int tempoExpiracaoCacheEmMinutos, CancellationToken cancellationToken)
        {
            var resultado = await _redis.ObterAsync<Entities.Entities>(id.ToString(), cancellationToken);
            if (resultado != null)
                return resultado;

            resultado = await _externalService.ExternalServiceAsync(id, cancellationToken);
            if (resultado == null)
                return null;

            await _redis.InserirAsync(resultado, resultado.Id.ToString(), tempoExpiracaoCacheEmMinutos, cancellationToken);

            return resultado;
        }

        public Task RemoverAsync(string chave, CancellationToken cancellationToken)
        {
            return _redis.RemoverAsync(chave, cancellationToken);
        }
    }
}
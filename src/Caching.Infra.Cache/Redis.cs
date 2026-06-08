using Caching.Domain.Entities;
using Caching.Domain.Interfaces.Infra.Cache;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Infra.Cache
{
    public class Redis : IRedis
    {
        private readonly IDistributedCache _distributedCache;

        public Redis(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        public async Task InserirAsync<T>(T entidade, string chave, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken)
        {
            var chaveFormatada = CacheBase.FormatarChave("Redis", chave);

            string jsonElem = JsonSerializer.Serialize(entidade);
            await _distributedCache.SetStringAsync(chaveFormatada, jsonElem, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(tempoExpiracaoCacheEmMinutos) }, cancelationToken);
        }

        public async Task<T> ObterAsync<T>(string chave, CancellationToken cancelationToken)
        {
            var chaveFormatada = CacheBase.FormatarChave("Redis", chave);
            var valor = await _distributedCache.GetStringAsync(chaveFormatada, cancelationToken);
            if (valor == null)
                return default;

            return JsonSerializer.Deserialize<T>(valor);
        }

        public async Task RemoverAsync(string chave, CancellationToken cancelationToken)
        {
            await _distributedCache.RemoveAsync(chave, cancelationToken);
        }
    }
}
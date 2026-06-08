using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace PrbCaching.Infra.Cache
{
    /// <summary>
    /// Classe base para operações de cache distribuído com Redis.
    /// </summary>
    public abstract class RedisCache
    {
        private readonly IDistributedCache _distributedCache;

        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="RedisCache"/>.
        /// </summary>
        /// <param name="distributedCache">Implementação de cache distribuído.</param>
        protected RedisCache(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }

        /// <summary>
        /// Adiciona um valor ao cache com tempo de expiração definido em minutos.
        /// </summary>
        /// <param name="chave">Chave do item no cache.</param>
        /// <param name="valor">Valor a ser armazenado.</param>
        /// <param name="tempoExpiracaoEmMinutos">Tempo de expiração em minutos.</param>
        /// <param name="cancelationtoken">Token de cancelamento.</param>
        /// <returns>Uma tarefa assíncrona.</returns>
        public Task AdicionaAsync(string chave, object valor, int tempoExpiracaoEmMinutos, CancellationToken cancelationtoken)
        {
            string jsonElem = JsonSerializer.Serialize(valor);
            return _distributedCache.SetStringAsync(chave, jsonElem, new DistributedCacheEntryOptions { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(tempoExpiracaoEmMinutos) }, cancelationtoken);
        }

        /// <summary>
        /// Consulta um valor no cache e o desserializa para o tipo informado.
        /// </summary>
        /// <typeparam name="T">Tipo do valor esperado.</typeparam>
        /// <param name="chave">Chave do item no cache.</param>
        /// <param name="cancelationtoken">Token de cancelamento.</param>
        /// <returns>O valor desserializado ou o valor padrão do tipo, caso não exista no cache.</returns>
        public async Task<T> ConsultaAsync<T>(string chave, CancellationToken cancelationtoken)
        {
            var valor = await _distributedCache.GetStringAsync(chave, cancelationtoken);
            if (valor == null)
                return default;

            return JsonSerializer.Deserialize<T>(valor);
        }

        /// <summary>
        /// Remove um item do cache.
        /// </summary>
        /// <param name="chave">Chave do item a ser removido.</param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <returns>Uma tarefa assíncrona.</returns>
        public Task RemoveAsync(string chave, CancellationToken cancellationToken)
        {
            return _distributedCache.RemoveAsync(chave, cancellationToken);
        }
    }
}
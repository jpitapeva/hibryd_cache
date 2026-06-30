using Caching.Domain.Entities;
using Caching.Domain.Interfaces.Infra.Cache;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Infra.Cache
{
    /// <summary>
    /// Implementa operações de cache híbrido para <see cref="Entities"/>.
    /// </summary>
    public class CacheHibrido : ICacheHibrido
    {
        private readonly HybridCache _cacheHibrido;

        /// <summary>
        /// Inicializa uma nova instância de <see cref="CacheHibrido"/>.
        /// </summary>
        /// <param name="cacheHibrido">Instância do cache híbrido.</param>
        public CacheHibrido(HybridCache cacheHibrido)
        {
            _cacheHibrido = cacheHibrido;
        }

        /// <summary>
        /// Obtém um item do cache híbrido ou o cria buscando no serviço externo.
        /// </summary>
        /// <param name="task">Função que retorna o item a ser armazenado no cache caso não exista.</param>
        /// <param name="chave">Chave do item no cache.</param>
        /// <param name="tempoExpiracaoEmMinutos">Tempo de expiração do cache em minutos.</param>
        /// <param name="cancelationToken">Token de cancelamento.</param>
        /// <returns>Dados obtidos do cache ou do serviço externo.</returns>
        public async Task<T> ObterOuCriarNoCacheHibridoAsync<T>(Func<Task<T>> task, string chave, int tempoExpiracaoEmMinutos, CancellationToken cancelationToken)
        {
            var tags = new List<string>() { "tag1" }; // [TAG E OPCIONAL] - adicione as tags apropriadas aqui

            var entryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromSeconds(120), //Tempo de expiração do cache distribuido(REDIS) e do cache local(MEMORY)
                LocalCacheExpiration = TimeSpan.FromSeconds(150), //Tempo de expiração do cache local(MEMORY)
                //Flags = HybridCacheEntryFlags.  // Configurações adicionais, se necessário
            };

            return await _cacheHibrido.GetOrCreateAsync(
               chave,
               async cancel => await task(),
               entryOptions,
               tags, // [TAG E OPCIONAL] - adicione as tags apropriadas aqui
               cancellationToken: cancelationToken
           );
        }

        /// <summary>
        /// Remove um item do cache híbrido pela chave informada.
        /// </summary>
        /// <param name="chave">Chave do item no cache.</param>
        /// <param name="cancelationToken">Token de cancelamento.</param>
        public async Task RemoverAsync(string chave, CancellationToken cancelationToken)
        {
            await _cacheHibrido.RemoveAsync(chave, cancelationToken);
        }

        /// <summary>
        /// Permite remover várias entradas de cache por tag's.
        /// </summary>
        /// <param name="cancelationToken">Token de cancelamento.</param>
        public async Task RemoverByTagAsync(CancellationToken cancelationToken)
        {
            var tags = "tag1"; // Adicione as tags apropriadas aqui
            //OU
            //var tags = new List<string>() { "tag1", "tag2" };

            await _cacheHibrido.RemoveByTagAsync(tags, cancelationToken);
        }

        /// <summary>
        /// Insere uma entidade no cache híbrido.
        /// </summary>
        /// <param name="entidade">Entidade a ser armazenada.</param>
        /// <param name="chave">Chave do item no cache.</param>
        /// <param name="tempoExpiracaoEmMinutos">Tempo de expiração do cache em minutos.</param>
        /// <param name="cancelationToken">Token de cancelamento.</param>
        public async Task InserirNoCacheHibridoAsync<T>(T entidade, string chave, int tempoExpiracaoEmMinutos, CancellationToken cancelationToken)
        {
            var entryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(tempoExpiracaoEmMinutos),
                LocalCacheExpiration = TimeSpan.FromMinutes(tempoExpiracaoEmMinutos)
            };

            await _cacheHibrido.SetAsync(chave, entidade, entryOptions, null, cancelationToken);
        }
    }
}
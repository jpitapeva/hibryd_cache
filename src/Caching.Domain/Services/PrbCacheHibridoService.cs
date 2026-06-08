using Caching.Domain.Entities;
using Caching.Domain.Interfaces.Infra.Cache;
using Caching.Domain.Interfaces.Infra.Infra.ExternalService;
using Caching.Domain.Interfaces.Service;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Services
{
    public class CacheHibridoService : ICacheHibridoService
    {
        private readonly ICacheHibrido _cacheHibrido;
        private readonly IExternalService _externalService;

        public CacheHibridoService(ICacheHibrido cacheHibrido, IExternalService externalService)
        {
            _cacheHibrido = cacheHibrido;
            _externalService = externalService;
        }

        public async Task InsereValorServiceAsync(Entities.Entities entities, int tempoExpiracaoCacheEmMinutos, CancellationToken cancellationToken)
        {
            var chaveFormatada = CacheBase.FormatarChave("Hibrido", entities.Id.ToString());
            await _cacheHibrido.InserirNoCacheHibridoAsync(entities, chaveFormatada, tempoExpiracaoCacheEmMinutos, cancellationToken);
        }

        public async Task<Entities.Entities> ObterValorServiceAsync(Guid id, int tempoExpiracaoCacheEmMinutos, CancellationToken cancellationToken)
        {
            var chaveFormatada = CacheBase.FormatarChave("Hibrido", id.ToString());

            Func<Task<Entities.Entities>> task = async () =>
            {
                var valor = await _externalService.ExternalServiceAsync(id, cancellationToken);
                return valor;
            };

            return await _cacheHibrido.ObterOuCriarNoCacheHibridoAsync(task, chaveFormatada, tempoExpiracaoCacheEmMinutos, cancellationToken);
        }

        public Task RemoverAsync(string chave, CancellationToken cancellationToken)
        {
            return _cacheHibrido.RemoverAsync(chave, cancellationToken);
        }
    }
}
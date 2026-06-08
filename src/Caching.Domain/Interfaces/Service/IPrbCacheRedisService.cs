using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Interfaces.Service
{
    public interface ICacheRedisService
    {
        Task<Entities.Entities> ObterValorServiceAsync(Guid valorId, int tempoExpiracaoCacheEmMinutos, CancellationToken cancellationToken);

        Task RemoverAsync(string chave, CancellationToken cancellationToken);
    }
}
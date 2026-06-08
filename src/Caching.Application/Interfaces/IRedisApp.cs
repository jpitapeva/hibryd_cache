using Caching.Model.ViewModel;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Application.Interfaces
{
    public interface IRedisApp
    {
        Task<ValorViewModel.Response> ObterOuInserirValorAsync(Guid valorId, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken);

        Task RemoverAsync(RemoveCacheViewModel.Request request, CancellationToken cancelationToken);
    }
}
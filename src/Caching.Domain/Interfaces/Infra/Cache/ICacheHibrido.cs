using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Interfaces.Infra.Cache
{
    public interface ICacheHibrido
    {
        Task<T> ObterOuCriarNoCacheHibridoAsync<T>(Func<Task<T>> task, string chave, int tempoExpiracaoEmMinutos, CancellationToken cancelationToken);

        Task InserirNoCacheHibridoAsync<T>(T entidade, string chave, int tempoExpiracaoEmMinutos, CancellationToken cancelationToken);

        Task RemoverAsync(string chave, CancellationToken cancelationToken);
    }
}
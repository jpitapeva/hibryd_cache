using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Interfaces.Infra.Cache
{
    public interface IRedis
    {
        Task InserirAsync<T>(T entidade, string chave, int tempoExpiracaoCacheEmMinutos, CancellationToken cancelationToken);

        Task<T> ObterAsync<T>(string chave, CancellationToken cancelationToken);

        Task RemoverAsync(string chave, CancellationToken cancelationToken);
    }
}
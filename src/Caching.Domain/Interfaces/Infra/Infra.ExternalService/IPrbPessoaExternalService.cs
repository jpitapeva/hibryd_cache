using System;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.Domain.Interfaces.Infra.Infra.ExternalService
{
    public interface IExternalService
    {
        Task<Entities.Entities> ExternalServiceAsync(Guid id, CancellationToken cancellationToken);
    }
}
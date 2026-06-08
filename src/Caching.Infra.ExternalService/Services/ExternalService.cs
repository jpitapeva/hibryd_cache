using Caching.Domain.Entities;
using Caching.Domain.Interfaces.Infra.Infra.ExternalService;
using Caching.Infra.ExternalService.Configurations;

namespace Caching.Infra.ExternalService.Services
{
    public class ExternalService : BaseExternalService, IExternalService
    {
        private readonly HttpClient _Client;
        private const string ExternalServices = "ExternalServices";

        public ExternalService(IHttpClientFactory httpClientFactory)
        {
            _Client = httpClientFactory.CreateClient(ServicosExternos.ServicoExterno);
        }

        public async Task<Entities> ExternalServiceAsync(Guid id, CancellationToken cancellationToken)
        {
            return new Entities
            {
                Cpf = "01234567890",
                Id = id.ToString(),
                Nome = "Teste"
            };
        }
    }
}
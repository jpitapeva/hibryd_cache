using Caching.Domain.Convert;
using Caching.Model.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.WebApi.Controllers.v1
{
    [ApiController]
    [Route("v1/cache")]
    [Produces("application/json")]
    public class CacheController : ControllerBase
    {
        private readonly IMemoryCache _memoryCache;
        public CacheController(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// Recupera o tempo de expiração do cache (armazenado no Redis como absexp), converte para data/hora em UTC e para o tempo restante (em minutos).
        /// </summary>
        /// <param name="request">absexp</param>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>200 Ok</returns>
        [HttpGet("tempo-expiracao")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> RecuperaMinutosDeExpiracaoCache([FromQuery] TempoExpiracaoViewModel.Request request, CancellationToken cancelationToken)
        {
            var (tempoExpiracaoUTC, tempoExpiracaoEmMinutos) = RedisExpiracao.ExpiracaoEmMinutos(request.TempoExpiracaoDoRedisAbsExp);
            var tempoDeExpiracaoDoCache = new TempoExpiracaoViewModel.Response
            {
                TempoExpiracaoUTC = $"Data da expiração (UTC): {tempoExpiracaoUTC:O}",
                TempoExpiracaoEmMinutos = $"Expiração em minutos: {tempoExpiracaoEmMinutos}"
            };

            return Ok(tempoDeExpiracaoDoCache);
        }

        /// <summary>
        /// Verifica se o valor do cache existe em memória
        /// </summary>
        /// <param name="chave">chave</param>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>200 Ok</returns>
        /// <returns>404 Not Found</returns>
        [HttpGet("verifica-cache-memoria")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> VerificaCacheMemoria([FromQuery] string chave, CancellationToken cancelationToken)
        {
            if (_memoryCache.TryGetValue(chave, out var memoryCache))
                return Ok($"Valor encontrado em memória: {memoryCache}");

            return NotFound();
        }
    }
}
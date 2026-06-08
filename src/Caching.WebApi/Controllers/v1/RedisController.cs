using Caching.Application.Interfaces;
using Caching.Model.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Caching.WebApi.Controllers.v1
{
    [ApiController]
    [Route("v1/redis")]
    [Produces("application/json")]
    public class RedisController : ControllerBase
    {
        private readonly IRedisApp _cacheApp;

        public RedisController(IRedisApp cacheApp)
        {
            _cacheApp = cacheApp;
        }

        /// <summary>
        /// Obtem ou cria dados no cache distribuído(Redis)
        /// </summary>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>ValorViewModel.Response</returns>
        [HttpGet("dados-pessoa")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> ObterAsync(CancellationToken cancelationToken)
        {
            var id = new Guid("C237488B-E581-4253-A762-016BE3BBE6C7");
            var tempoCache = 30;

            var resultado = await _cacheApp.ObterOuInserirValorAsync(id, tempoCache, cancelationToken);
            if (resultado == null)
                return NotFound();

            resultado.TipoCache = "Cache Distribuído (Redis)";
            return Ok(resultado);
        }

        /// <summary>
        /// Remove valor do cache distribuído(Redis)
        /// </summary>
        /// <param name="request">RemoveCacheViewModel.Request</param>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>204 No Content</returns>
        [HttpDelete()]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> RemoverAsync([FromQuery] RemoveCacheViewModel.Request request, CancellationToken cancelationToken)
        {
            await _cacheApp.RemoverAsync(request, cancelationToken);

            return NoContent();
        }
    }
}
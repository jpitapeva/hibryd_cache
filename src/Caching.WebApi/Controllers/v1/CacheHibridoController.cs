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
    [Route("v1/cache-hibrido")]
    [Produces("application/json")]
    public class CacheHibridoController : ControllerBase
    {
        private readonly ICacheHibridoApp _cacheHibridoApp;

        public CacheHibridoController(ICacheHibridoApp cacheHibridoApp)
        {
            _cacheHibridoApp = cacheHibridoApp;
        }

        /// <summary>
        /// Obtem ou cria dados do valor dentro do cache hibrido(memoria + redis) metodo(GetOrCreateAsync)
        /// </summary>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>200 Ok</returns>
        /// <returns>204 Not Content</returns>
        [HttpGet("dados-pessoa")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> RecuperaOuInsereValorDoCache(CancellationToken cancelationToken)
        {
            var id = new Guid("C237488B-E581-4253-A762-016BE3BBE6C7");
            var tempoCache = 30;

            var resultado = await _cacheHibridoApp.ObterOuInserirValorAsync(id, tempoCache, cancelationToken);
            if (resultado == null)
                return NoContent();

            resultado.TipoCache = "Cache Hibrido (Memória + Redis)";
            return Ok(resultado);
        }

        /// <summary>
        /// Substitui dados do valor no cache hibrido(memoria + redis) método(SetAsync)
        /// </summary>
        /// <param name="request">ValorViewModel.Request</param>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>204 No Content</returns>
        [HttpPost("substitui-dados-pessoa")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Inserir([FromBody] ValorViewModel.Request request, CancellationToken cancelationToken)
        {
            var tempoCache = 5;
            request = new ValorViewModel.Request
            {
                Id = "C237488B-E581-4253-A762-016BE3BBE6C7",
                Nome = "João da Silva",
                Cpf = "31772600873"
            };

            await _cacheHibridoApp.InserirAsync(request, tempoCache, cancelationToken);

            return NoContent();
        }

        /// <summary>
        /// Remove valor do cache hibrido(memoria + redis)
        /// </summary>
        /// <param name="request">RemoveCacheViewModel.Request</param>
        /// <param name="cancelationToken">CancellationToken</param>
        /// <returns>204 Not Content</returns>
        [HttpDelete()]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(List<ErroViewModel>), (int)HttpStatusCode.BadRequest)]
        public async Task<IActionResult> Remover([FromQuery] RemoveCacheViewModel.Request request, CancellationToken cancelationToken)
        {
            await _cacheHibridoApp.RemoverAsync(request, cancelationToken);

            return NoContent();
        }
    }
}

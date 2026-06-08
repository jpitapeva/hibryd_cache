using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Caching.WebApi.Controllers
{
    [Route("api/infra")]
    [Produces("application/json")]
    public class InfraController : ControllerBase
    {
        /// <summary>
        /// Infra/OK
        /// </summary>
        /// <remarks>
        /// Verifica se o container e aplicação está rodando
        /// </remarks>
        ///<response code = "200" > Aplicação no ar</response>
        [HttpGet]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public IActionResult Get()
        {
            return Ok();
        }
    }
}
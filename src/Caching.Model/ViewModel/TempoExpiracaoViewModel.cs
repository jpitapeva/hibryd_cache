using System.ComponentModel.DataAnnotations;

namespace Caching.Model.ViewModel
{
    /// <summary>
    /// Representa o modelo de visualização para o tempo de expiração.
    /// </summary>
    public class TempoExpiracaoViewModel
    {
        /// <summary>
        /// Representa a requisição para informar o tempo de expiração.
        /// </summary>
        public class Request
        {
            /// <summary>
            /// Tempo de expiração informado.
            /// </summary>
            [Required]
            public long TempoExpiracaoDoRedisAbsExp { get; set; }
        }

        /// <summary>
        /// Representa a resposta com o tempo de expiração formatado.
        /// </summary>
        public class Response
        {
            /// <summary>
            /// Tempo de expiração em formato UTC.
            /// </summary>
            public string TempoExpiracaoUTC { get; set; }

            /// <summary>
            /// Tempo de expiração convertido em minutos.
            /// </summary>
            public string TempoExpiracaoEmMinutos { get; set; }
        }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Caching.Model.ViewModel
{
    /// <summary>
    /// Modelo de remoção do valor armazenado em cache
    /// </summary>
    public class RemoveCacheViewModel
    {
        /// <summary>
        /// Requisição para remoção do cache
        /// </summary>
        public class Request
        {
            /// <summary>
            /// Chave de identificação do cache
            /// </summary>
            [Required(ErrorMessage = "Chave campo obrigatorio")]
            public string Chave { get; set; }
        }
    }
}
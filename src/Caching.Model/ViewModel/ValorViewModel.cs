namespace Caching.Model.ViewModel
{
    /// <summary>
    /// Representa o modelo de visualização do valor.
    /// </summary>
    public class ValorViewModel
    {
        /// <summary>
        /// Representa a requisição com os dados básicos do valor.
        /// </summary>
        public class Request : DadosBasicosValor
        { }

        /// <summary>
        /// Representa a resposta com os dados básicos do valor.
        /// </summary>
        public class Response : DadosBasicosValor
        {
            /// <summary>
            /// Tipo do cache onde o valor está armazenado (Hibrido ou Redis).
            /// </summary>
            public string TipoCache { get; set; }
        }

        public class DadosBasicosValor
        {
            /// <summary>
            /// Identificador do valor.
            /// </summary>
            public string Id { get; set; }

            /// <summary>
            /// Nome do valor.
            /// </summary>
            public string Nome { get; set; }

            /// <summary>
            /// CPF do valor.
            /// </summary>
            public string Cpf { get; set; }
        }
    }
}
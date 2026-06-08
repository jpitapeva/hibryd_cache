using System.Linq;

namespace Caching.Model.ViewModel
{
    /// <summary>
    /// ErroViewModel
    /// </summary>
    public class ErroViewModel
    {
        /// <summary>
        /// Código de erro para facilitar busca do mesmo
        /// </summary>
        public string Codigo { get; set; }

        /// <summary>
        /// Mensagem de erro com detalhes
        /// </summary>
        public string Mensagem { get; set; }

        /// <summary>
        /// ErroViewModel
        /// </summary>
        public ErroViewModel()
        { }

        /// <summary>
        /// ErroViewModel
        /// </summary>
        /// <param name="mensagem"></param>
        public ErroViewModel(string mensagem)
        {
            if (mensagem.Contains("|"))
            {
                var split = mensagem.Split('|');
                Codigo = split.FirstOrDefault();
                Mensagem = split.LastOrDefault();
            }
            else { Mensagem = mensagem; }
        }

        /// <summary>
        /// ErroViewModel
        /// </summary>
        /// <param name="codigo"></param>
        /// <param name="mensagem"></param>
        public ErroViewModel(string codigo, string mensagem)
        {
            Codigo = codigo;
            Mensagem = mensagem;
        }
    }
}
namespace Caching.Domain.Entities
{
    public static class CacheBase
    {
        public static string FormatarChave(string tipoCache, string codigo)
        {
            return string.Format("Caching:{0}:{1}", tipoCache, codigo);
        }
    }
}
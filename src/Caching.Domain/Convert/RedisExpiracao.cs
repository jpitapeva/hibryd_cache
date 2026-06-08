using System;

namespace Caching.Domain.Convert
{
    /// <summary>
    /// Conversões relacionadas à expiração do Redis.
    /// </summary>
    public static class RedisExpiracao
    {
        /// <summary>
        /// Converte um valor de expiração em ticks absolutos para data UTC e minutos restantes.
        /// </summary>
        /// <param name="absexpTicks">Ticks absolutos da expiração em UTC.</param>
        /// <returns>Uma tupla contendo a data de expiração em UTC e os minutos restantes.</returns>
        public static (DateTime expiryUtc, double minutesLeft) ExpiracaoEmMinutos(long absexpTicks)
        {
            var tempoExpiracaoUTC = new DateTime(absexpTicks, DateTimeKind.Utc);
            var minutosParaExpirarLeft = (tempoExpiracaoUTC - DateTime.UtcNow).TotalMinutes;
            return (tempoExpiracaoUTC, minutosParaExpirarLeft);
        }
    }
}
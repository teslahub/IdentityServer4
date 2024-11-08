using System;
using NetLah.Extensions.ClockProvider;

namespace IdentityServer4.Extensions
{
    /// <summary>
    /// IClockProvider extensions
    /// </summary>
    public static class IClockProviderExtensions
    {
        /// <summary>
        /// Returns UtcDateTime
        /// </summary>
        /// <param name="clockProvider"></param>
        /// <returns></returns>
        public static DateTime GetUtcDateTime(this IClockProvider clockProvider) => clockProvider.GetUtcNow().UtcDateTime;
    }
}

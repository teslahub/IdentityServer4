using System;
using NetLah.Extensions.ClockProvider;

namespace IdentityServer.UnitTests.Common
{
    internal class DefaultClockProvider : IClockProvider
    {
        public object Provider => this;

        public DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow;
    }
}

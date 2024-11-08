using System;
using NetLah.Extensions.ClockProvider;

namespace IdentityServer.UnitTests.Common
{
    internal class MockSystemClock : IClockProvider
    {
        public DateTimeOffset Now { get; set; }

        public object Provider => this;

        public DateTimeOffset GetUtcNow() => Now;
    }
}

// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using System;
using NetLah.Extensions.ClockProvider;

namespace IdentityServer.UnitTests.Common
{
    internal class StubClock : IClockProvider
    {
        public Func<DateTime> UtcNowFunc { get; set; } = () => DateTime.UtcNow;

        public object Provider => this;

        public DateTimeOffset GetUtcNow() => new(UtcNowFunc());
    }
}

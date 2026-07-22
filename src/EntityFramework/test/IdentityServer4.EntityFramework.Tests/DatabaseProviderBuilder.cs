// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using Microsoft.EntityFrameworkCore;

namespace IdentityServer4.EntityFramework.IntegrationTests
{
    /// <summary>
    /// Helper methods to initialize DbContextOptions for the specified database provider and context.
    /// </summary>
    public class DatabaseProviderBuilder
    {
#if NET11_0
        private const string NetFrameworkTarget = "11.0";
#elif NET10_0
        private const string NetFrameworkTarget = "10.0";
#elif NET9_0
        private const string NetFrameworkTarget = "9.0";
#elif NET8_0
        private const string NetFrameworkTarget = "8.0";
#elif NET6_0
        private const string NetFrameworkTarget = "6.0";
#else
        private const string NetFrameworkTarget = "nEEDtFM";
#endif

        public static DbContextOptions<T> BuildInMemory<T>(string name) where T : DbContext
        {
            var builder = new DbContextOptionsBuilder<T>();
            builder.UseInMemoryDatabase(name);
            return builder.Options;
        }

        public static DbContextOptions<T> BuildSqlite<T>(string name) where T : DbContext
        {
            var builder = new DbContextOptionsBuilder<T>();
            builder.UseSqlite($"Filename=./Test.IdentityServer4.EntityFramework-{NetFrameworkTarget}.{name}.db");
            return builder.Options;
        }

        public static DbContextOptions<T> BuildLocalDb<T>(string name) where T : DbContext
        {
            var builder = new DbContextOptionsBuilder<T>();
            builder.UseSqlServer(
                $@"Data Source=(LocalDb)\MSSQLLocalDB;database=Test.IdentityServer4.EntityFramework-{NetFrameworkTarget}.{name};trusted_connection=yes;");
            return builder.Options;
        }

        public static DbContextOptions<T> BuildAppVeyorSqlServer2016<T>(string name) where T : DbContext
        {
            var builder = new DbContextOptionsBuilder<T>();
            builder.UseSqlServer($@"Server=(local)\SQL2016;Database=Test.IdentityServer4.EntityFramework-{NetFrameworkTarget}.{name};User ID=sa;Password=Password12!");
            return builder.Options;
        }
    }
}

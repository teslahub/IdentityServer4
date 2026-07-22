// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using System.Collections.Generic;
using System.Security.Claims;
using IdentityServer4;
using IdentityServer4.Test;

#if NET8_0_OR_GREATER
using Duende.IdentityModel;
#else
using IdentityModel;
#endif

namespace IdentityServer.IntegrationTests.Clients.Setup
{
    internal static class Users
    {
        public static List<TestUser> Get()
        {
            var users = new List<TestUser>
            {
                new() {SubjectId = "818727", Username = "alice", Password = "alice",
                    Claims = new Claim[]
                    {
                        new(JwtClaimTypes.Name, "Alice Smith"),
                        new(JwtClaimTypes.GivenName, "Alice"),
                        new(JwtClaimTypes.FamilyName, "Smith"),
                        new(JwtClaimTypes.Email, "AliceSmith@email.com"),
                        new(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                        new(JwtClaimTypes.Role, "Admin"),
                        new(JwtClaimTypes.Role, "Geek"),
                        new(JwtClaimTypes.WebSite, "http://alice.com"),
                        new(JwtClaimTypes.Address, @"{ 'street_address': 'One Hacker Way', 'locality': 'Heidelberg', 'postal_code': 69118, 'country': 'Germany' }", IdentityServerConstants.ClaimValueTypes.Json)
                    }
                },
                new() {SubjectId = "88421113", Username = "bob", Password = "bob",
                    Claims = new Claim[]
                    {
                        new(JwtClaimTypes.Name, "Bob Smith"),
                        new(JwtClaimTypes.GivenName, "Bob"),
                        new(JwtClaimTypes.FamilyName, "Smith"),
                        new(JwtClaimTypes.Email, "BobSmith@email.com"),
                        new(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                        new(JwtClaimTypes.Role, "Developer"),
                        new(JwtClaimTypes.Role, "Geek"),
                        new(JwtClaimTypes.WebSite, "http://bob.com"),
                        new(JwtClaimTypes.Address, @"{ 'street_address': 'One Hacker Way', 'locality': 'Heidelberg', 'postal_code': 69118, 'country': 'Germany' }", IdentityServerConstants.ClaimValueTypes.Json)
                    }
                },
                new() {SubjectId = "88421113", Username = "bob_no_password",
                    Claims = new Claim[]
                    {
                        new(JwtClaimTypes.Name, "Bob Smith"),
                        new(JwtClaimTypes.GivenName, "Bob"),
                        new(JwtClaimTypes.FamilyName, "Smith"),
                        new(JwtClaimTypes.Email, "BobSmith@email.com"),
                        new(JwtClaimTypes.EmailVerified, "true", ClaimValueTypes.Boolean),
                        new(JwtClaimTypes.Role, "Developer"),
                        new(JwtClaimTypes.Role, "Geek"),
                        new(JwtClaimTypes.WebSite, "http://bob.com"),
                        new(JwtClaimTypes.Address, @"{ 'street_address': 'One Hacker Way', 'locality': 'Heidelberg', 'postal_code': 69118, 'country': 'Germany' }", IdentityServerConstants.ClaimValueTypes.Json)
                    }
                }
            };

            return users;
        }
    }
}

// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using IdentityServer4.Configuration;
using IdentityServer4.Models;
using Microsoft.Extensions.Logging;
using NetLah.Extensions.ClockProvider;

#if NET8_0_OR_GREATER
using Duende.IdentityModel;
#else
using IdentityModel;
#endif

namespace IdentityServer4.Extensions
{
    /// <summary>
    /// Extensions for Token
    /// </summary>
    public static class TokenExtensions
    {
        /// <summary>
        /// Creates the default JWT payload dictionary
        /// </summary>
        /// <param name="token"></param>
        /// <param name="options"></param>
        /// <param name="clock"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        public static Dictionary<string, object> CreateJwtPayloadDictionary(this Token token,
            IdentityServerOptions options, IClockProvider clock, ILogger logger)
        {
            try
            {
                var payload = new Dictionary<string, object>
                {
                    // set issuer
                    { JwtClaimTypes.Issuer, token.Issuer }
                };

                // set times (nbf, exp, iat)
                var now = clock.GetUtcNow().ToUnixTimeSeconds();
                var exp = now + token.Lifetime;

                payload.Add(JwtClaimTypes.NotBefore, now);
                payload.Add(JwtClaimTypes.IssuedAt, now);
                payload.Add(JwtClaimTypes.Expiration, exp);

                // add audience claim(s)
                if (token.Audiences.Any())
                {
                    if (token.Audiences.Count == 1)
                    {
                        payload.Add(JwtClaimTypes.Audience, token.Audiences.First());
                    }
                    else
                    {
                        payload.Add(JwtClaimTypes.Audience, token.Audiences);
                    }
                }

                // add confirmation claim (if present)
                if (token.Confirmation.IsPresent())
                {
                    payload.Add(JwtClaimTypes.Confirmation,
                        JsonSerializer.Deserialize<JsonElement>(token.Confirmation));
                }

                // scope claims
                var scopeClaims = token.Claims.Where(x => x.Type == JwtClaimTypes.Scope).ToArray();
                if (!scopeClaims.IsNullOrEmptyEx())
                {
                    var scopeValues = scopeClaims.Select(x => x.Value).ToArray();

                    if (options.EmitScopesAsSpaceDelimitedStringInJwt)
                    {
                        payload.Add(JwtClaimTypes.Scope, string.Join(" ", scopeValues));
                    }
                    else
                    {
                        payload.Add(JwtClaimTypes.Scope, scopeValues);
                    }
                }

                // amr claims
                var amrClaims = token.Claims.Where(x => x.Type == JwtClaimTypes.AuthenticationMethod).ToArray();
                if (!amrClaims.IsNullOrEmptyEx())
                {
                    var amrValues = amrClaims.Select(x => x.Value).Distinct().ToArray();
                    payload.Add(JwtClaimTypes.AuthenticationMethod, amrValues);
                }

                var simpleClaimTypes = token.Claims.Where(c =>
                    c.Type is not JwtClaimTypes.AuthenticationMethod and not JwtClaimTypes.Scope)
                    .Select(c => c.Type)
                    .Distinct();

                // other claims
                foreach (var claimType in simpleClaimTypes)
                {
                    var claims = token.Claims.Where(c => c.Type == claimType).ToArray();

                    if (claims.Count() > 1)
                    {
                        payload.Add(claimType, AddObjects(claims));
                    }
                    else
                    {
                        payload.Add(claimType, AddObject(claims.First()));
                    }
                }

                return payload;
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Error creating the JWT payload");
                throw;
            }
        }

        private static IEnumerable<object> AddObjects(IEnumerable<Claim> claims)
        {
            foreach (var claim in claims)
            {
                yield return AddObject(claim);
            }
        }

        // similar implementation with ClaimsExtensions.SafeGetValue(Claim claim)
        private static object AddObject(Claim claim)
        {
            if (claim.ValueType == ClaimValueTypes.Boolean)
            {
                return bool.Parse(claim.Value);
            }

            if (claim.ValueType is ClaimValueTypes.Integer or ClaimValueTypes.Integer32)
            {
                return int.Parse(claim.Value);
            }

            return claim.ValueType == ClaimValueTypes.Integer64
                ? long.Parse(claim.Value)
                : claim.ValueType == IdentityServerConstants.ClaimValueTypes.Json
                ? JsonSerializer.Deserialize<JsonElement>(claim.Value)
                : claim.Value;
        }
    }
}

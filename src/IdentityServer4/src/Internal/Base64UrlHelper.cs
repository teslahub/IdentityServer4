#if NET9_0_OR_GREATER
using System.Buffers.Text;
#else
using System;
#endif

namespace IdentityServer4.Internal
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class Base64UrlHelper
    {
        public static string EncodeToString(byte[] arg)
        {
#if NET9_0_OR_GREATER
            return Base64Url.EncodeToString(arg);
#else
            var s = Convert.ToBase64String(arg); // Standard base64 encoder

            s = s.TrimEnd('='); // Remove any trailing '='s
            s = s.Replace('+', '-'); // 62nd char of encoding
            s = s.Replace('/', '_'); // 63rd char of encoding

            return s;
#endif
        }

        public static byte[] DecodeFromString(string arg)
        {
#if NET9_0_OR_GREATER
            return Base64Url.DecodeFromChars(arg);
#else
            var s = arg;
            s = s.Replace('-', '+'); // 62nd char of encoding
            s = s.Replace('_', '/'); // 63rd char of encoding

            switch (s.Length % 4) // Pad with trailing '='s
            {
                case 0: break; // No pad chars in this case
                case 2: s += "=="; break; // Two pad chars
                case 3: s += "="; break; // One pad char
                default: throw new Exception("Illegal base64url string!");
            }

            return Convert.FromBase64String(s); // Standard base64 decoder
#endif
        }
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}

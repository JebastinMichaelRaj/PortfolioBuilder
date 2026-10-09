using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace PortfolioBuilder.Security.Helpers
{
    /// <summary>
    /// Cryptographic utilities: token generation, secure comparison, hashing, slug generation.
    /// This class has NO dependency on Microsoft.AspNetCore — pure .NET only.
    /// </summary>
    public static class SecurityHelper
    {
        /// <summary>Generate a URL-safe cryptographically random token.</summary>
        public static string GenerateSecureToken(int byteLength = 32)
        {
            var bytes = new byte[byteLength];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-").Replace("/", "_").Replace("=", "");
        }

        /// <summary>Constant-time string comparison (prevents timing attacks).</summary>
        public static bool SecureEquals(string? a, string? b)
        {
            if (a == null || b == null) return false;
            var bytesA = Encoding.UTF8.GetBytes(a);
            var bytesB = Encoding.UTF8.GetBytes(b);
            return CryptographicOperations.FixedTimeEquals(bytesA, bytesB);
        }

        /// <summary>SHA-256 hash — returns lowercase hex string.</summary>
        public static string Sha256(string input)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLower();

        /// <summary>SHA-512 hash — returns Base64 string.</summary>
        public static string Sha512(string input)
            => Convert.ToBase64String(SHA512.HashData(Encoding.UTF8.GetBytes(input)));

        /// <summary>Strip dangerous characters from a file name.</summary>
        public static string SanitiseFileName(string fileName)
        {
            var clean = string.Concat(fileName.Split(Path.GetInvalidFileNameChars()));
            return clean.Length > 200 ? clean[..200] : clean;
        }

        /// <summary>Check that a file name has an allowed extension.</summary>
        public static bool IsAllowedExtension(string fileName, params string[] allowed)
        {
            var ext = Path.GetExtension(fileName).ToLower().TrimStart('.');
            return allowed.Contains(ext);
        }

        /// <summary>Convert any string to a URL-friendly slug.</summary>
        public static string ToSlug(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var slug = input.ToLowerInvariant().Trim();
            slug = Regex.Replace(slug, @"\s+", "-");
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");
            slug = Regex.Replace(slug, @"-{2,}", "-");
            return slug.Trim('-');
        }
    }
}

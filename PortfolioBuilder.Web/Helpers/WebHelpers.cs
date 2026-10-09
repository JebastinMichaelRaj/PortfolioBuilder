using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace PortfolioBuilder.Web.Helpers
{
    // ══════════════════════════════════════════════════════════════
    //  SessionExtensions — lives here (Web project) because
    //  ISession is part of Microsoft.AspNetCore.Http which is only
    //  available in Web SDK projects, NOT plain class libraries.
    // ══════════════════════════════════════════════════════════════
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
            => session.SetString(key, JsonSerializer.Serialize(value));

        public static T? GetObject<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }

        public static int    GetUserId      (this ISession s) => s.GetInt32("UserId")    ?? 0;
        public static string GetUsername    (this ISession s) => s.GetString("Username") ?? string.Empty;
        public static int    GetRoleId      (this ISession s) => s.GetInt32("RoleId")    ?? 0;
        public static string GetRoleName    (this ISession s) => s.GetString("RoleName") ?? string.Empty;
        public static bool   IsAuthenticated(this ISession s) => (s.GetInt32("UserId") ?? 0) > 0;
    }

    // ══════════════════════════════════════════════════════════════
    //  FileHelper
    // ══════════════════════════════════════════════════════════════
    public static class FileHelper
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        public static (bool Valid, string Error) ValidateImageFile(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return (false, "No file was provided.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(ext))
                return (false, $"Invalid file type. Allowed: {string.Join(", ", AllowedImageExtensions)}");

            if (file.Length > MaxFileSizeBytes)
                return (false, $"File size must be under 5 MB.");

            return (true, string.Empty);
        }

        public static async Task<string> SaveUploadAsync(
            IFormFile file,
            IWebHostEnvironment env,
            string subfolder = "uploads",
            string? prefix   = null)
        {
            var dir = Path.Combine(env.WebRootPath, subfolder);
            Directory.CreateDirectory(dir);

            var ext  = Path.GetExtension(file.FileName).ToLowerInvariant();
            var name = $"{prefix ?? "file"}_{Guid.NewGuid():N}{ext}";
            var full = Path.Combine(dir, name);

            using var stream = new FileStream(full, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/{subfolder}/{name}".Replace("\\", "/");
        }

        public static void DeleteFile(string webRelativePath, IWebHostEnvironment env)
        {
            if (string.IsNullOrWhiteSpace(webRelativePath)) return;
            var full = Path.Combine(env.WebRootPath,
                webRelativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)) File.Delete(full);
        }

        public static string FormatFileSize(long bytes) => bytes switch
        {
            < 1024             => $"{bytes} B",
            < 1024 * 1024      => $"{bytes / 1024.0:F1} KB",
            < 1024L * 1024 * 1024 => $"{bytes / 1024.0 / 1024.0:F1} MB",
            _                  => $"{bytes / 1024.0 / 1024.0 / 1024.0:F1} GB"
        };
    }

    // ══════════════════════════════════════════════════════════════
    //  SlugHelper
    // ══════════════════════════════════════════════════════════════
    public static class SlugHelper
    {
        public static string Generate(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var slug = input.ToLowerInvariant().Trim();
            slug = Regex.Replace(slug, @"\s+", "-");
            slug = Regex.Replace(slug, @"[^a-z0-9\-]", "");
            slug = Regex.Replace(slug, @"-{2,}", "-");
            return slug.Trim('-');
        }

        public static string GenerateUnique(string input)
        {
            var suffix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString()[^5..];
            return $"{Generate(input)}-{suffix}";
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  ViewHelper
    // ══════════════════════════════════════════════════════════════
    public static class ViewHelper
    {
        public static string Truncate(string? text, int maxLength = 100)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Length <= maxLength ? text : text[..maxLength].TrimEnd() + "…";
        }

        public static string FileIcon(string extension) => extension.ToLower() switch
        {
            ".pdf"                   => "bi-file-pdf",
            ".doc" or ".docx"        => "bi-file-word",
            ".xls" or ".xlsx"        => "bi-file-excel",
            ".ppt" or ".pptx"        => "bi-file-ppt",
            ".jpg" or ".jpeg"
              or ".png" or ".gif"
              or ".webp"             => "bi-file-image",
            ".zip" or ".rar"
              or ".7z"               => "bi-file-zip",
            ".cs" or ".js"
              or ".html" or ".ts"    => "bi-file-code",
            _                        => "bi-file-earmark"
        };

        public static string TimeAgo(DateTime dateTime)
        {
            var diff = DateTime.UtcNow - dateTime.ToUniversalTime();
            return diff.TotalSeconds switch
            {
                < 60     => "just now",
                < 3600   => $"{(int)diff.TotalMinutes} min ago",
                < 86400  => $"{(int)diff.TotalHours} hr ago",
                < 604800 => $"{(int)diff.TotalDays} days ago",
                _        => dateTime.ToString("dd MMM yyyy")
            };
        }
    }
}

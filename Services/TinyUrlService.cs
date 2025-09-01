using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using YourApp.Data;
using YourApp.Models;

namespace YourApp.Services
{
    public class TinyUrlService : ITinyUrlService
    {
        private static readonly char[] _alphabet =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();

        private readonly TinyUrlDbContext _db;

        public TinyUrlService(TinyUrlDbContext db) => _db = db;

        public async Task<TinyUrl?> CreateAsync(string originalUrl, bool isPrivate, int length = 6, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(originalUrl)) return null;

            // Basic normalization
            if (!Regex.IsMatch(originalUrl, @"^https?://", RegexOptions.IgnoreCase))
                originalUrl = "https://" + originalUrl;

            // Generate a unique short code
            string code;
            int attempts = 0;
            do
            {
                code = GenerateCode(length);
                attempts++;
                if (attempts > 10) length++; // grow length if collisions happen
            }
            while (await _db.TinyUrls.AnyAsync(x => x.ShortCode == code, ct));

            var entity = new TinyUrl
            {
                ShortCode = code,
                OriginalUrl = originalUrl,
                IsPrivate = isPrivate,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _db.TinyUrls.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<TinyUrl?> ResolveAndIncrementAsync(string shortCode, CancellationToken ct = default)
        {
            var url = await _db.TinyUrls
                .Where(x => x.ShortCode == shortCode && x.IsActive)
                .FirstOrDefaultAsync(ct);

            if (url == null) return null;

            // check expiry
            if (url.ExpiresAt.HasValue && url.ExpiresAt.Value <= DateTime.UtcNow)
                return null;

            url.ClickCount++;
            url.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            return url;
        }

        public async Task<List<TinyUrl>> GetPublicAsync(string? search, CancellationToken ct = default)
        {
            var q = _db.TinyUrls.AsQueryable().Where(x => !x.IsPrivate && x.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.ToLower();
                q = q.Where(x => x.ShortCode.ToLower().Contains(s) || x.OriginalUrl.ToLower().Contains(s));
            }

            return await q.OrderByDescending(x => x.CreatedAt).Take(100).ToListAsync(ct);
        }

        public async Task<bool> DeleteByCodeAsync(string code, CancellationToken ct = default)
        {
            var entity = await _db.TinyUrls.FirstOrDefaultAsync(x => x.ShortCode == code, ct);
            if (entity == null) return false;

            _db.TinyUrls.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }

        private static string GenerateCode(int length)
        {
            var bytes = RandomNumberGenerator.GetBytes(length);
            var chars = new char[length];
            for (int i = 0; i < length; i++)
                chars[i] = _alphabet[bytes[i] % _alphabet.Length];
            return new string(chars);
        }
    }
}

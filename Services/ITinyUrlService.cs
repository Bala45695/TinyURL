using YourApp.Models;

namespace YourApp.Services
{
    public interface ITinyUrlService
    {
        Task<TinyUrl?> CreateAsync(string originalUrl, bool isPrivate, int length = 6, CancellationToken ct = default);
        Task<TinyUrl?> ResolveAndIncrementAsync(string shortCode, CancellationToken ct = default);
        Task<List<TinyUrl>> GetPublicAsync(string? search, CancellationToken ct = default);
        Task<bool> DeleteByCodeAsync(string code, CancellationToken ct = default);
    }
}

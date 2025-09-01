using Microsoft.AspNetCore.Mvc;
using YourApp.Services;

namespace YourApp.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlsController : ControllerBase
    {
        private readonly ITinyUrlService _svc;

        public UrlsController(ITinyUrlService svc) => _svc = svc;

        public class CreateUrlRequest
        {
            public string OriginalUrl { get; set; } = string.Empty;
            public bool IsPrivate { get; set; }
        }

        public record UrlItem(long Id, string ShortCode, string ShortUrl, string OriginalUrl, long ClickCount);

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUrlRequest req, CancellationToken ct)
        {
            var entity = await _svc.CreateAsync(req.OriginalUrl, req.IsPrivate, ct: ct);
            if (entity == null) return BadRequest("Invalid URL");

            var shortUrl = $"{Request.Scheme}://{Request.Host}/{entity.ShortCode}";
            return Ok(new { id = entity.Id, shortCode = entity.ShortCode, shortUrl });
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UrlItem>>> List([FromQuery] string? search, CancellationToken ct)
        {
            var list = await _svc.GetPublicAsync(search, ct);
            var items = list.Select(x =>
                new UrlItem(x.Id, x.ShortCode, $"{Request.Scheme}://{Request.Host}/{x.ShortCode}", x.OriginalUrl, x.ClickCount));
            return Ok(items);
        }

        [HttpDelete("{code}")]
        public async Task<IActionResult> Delete(string code, CancellationToken ct)
        {
            var ok = await _svc.DeleteByCodeAsync(code, ct);
            return ok ? NoContent() : NotFound();
        }
    }
}

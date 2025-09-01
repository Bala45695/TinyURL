using Microsoft.AspNetCore.Mvc;
using YourApp.Services;

namespace YourApp.Controllers
{
    public class RedirectController : Controller
    {
        private readonly ITinyUrlService _svc;
        public RedirectController(ITinyUrlService svc) => _svc = svc;

        [HttpGet("{code}")]
        public async Task<IActionResult> Go(string code, CancellationToken ct)
        {
            // Validate short code in C#
            if (string.IsNullOrWhiteSpace(code) || !System.Text.RegularExpressions.Regex.IsMatch(code, "^[a-zA-Z0-9]{4,20}$"))
            {
                return BadRequest("Invalid short code format.");
            }

            var entity = await _svc.ResolveAndIncrementAsync(code, ct);
            if (entity == null) return NotFound();

            return Redirect(entity.OriginalUrl);
        }


    }
}

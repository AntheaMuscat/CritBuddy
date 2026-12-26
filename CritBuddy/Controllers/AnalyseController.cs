using CritBuddy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CritBuddy.Controllers
{
    [Route("api/analyse")]
    [ApiController]
    [Authorize]
    public class AnalyseController : ControllerBase
    {
        [HttpPost]
        public IActionResult Analyse(IFormFile? image)
        {
            var error = ImageValidator.Validate(image);
            if (error != null)
                return BadRequest(new { error });

            // Cloudinary and Codex CLI come next
            return Ok(new { message = "Image accepted." });
        }
    }
}
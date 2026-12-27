using CritBuddy.Repositories;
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
        private readonly IImageRepository imageRepository;

        public AnalyseController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }

        [HttpPost]
        public IActionResult Analyse(IFormFile? image)
        {
            var error = ImageValidator.Validate(image);
            if (error != null)
                return BadRequest(new { error });

            var imagePublicId = imageRepository.Upload(image!);
            if (imagePublicId == null)
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { error = "Cloudinary is unavailable. Please try again later." });

            // Codex CLI comes next
            return Ok(new { imagePublicId });
        }
    }
}
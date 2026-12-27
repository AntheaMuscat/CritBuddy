using System.Security.Claims;
using CritBuddy.Models.Domain;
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
        private readonly IDesignCritic designCritic;
        private readonly ICritiqueRepository critiqueRepository;

        public AnalyseController(IImageRepository imageRepository, IDesignCritic designCritic,
            ICritiqueRepository critiqueRepository)
        {
            this.imageRepository = imageRepository;
            this.designCritic = designCritic;
            this.critiqueRepository = critiqueRepository;
        }

        [HttpPost]
        public async Task<IActionResult> Analyse(IFormFile? image, [FromForm] string? designName)
        {
            // Validate
            var error = ImageValidator.Validate(image);
            if (error != null)
                return BadRequest(new { error });

            // Upload the original to Cloudinary
            var imagePublicId = imageRepository.Upload(image!);
            if (imagePublicId == null)
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { error = "Cloudinary is unavailable. Please try again later." });

            // Ask Codex for feedback
            var feedback = await designCritic.CritiqueAsync(image!);
            if (feedback == null)
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    new { error = "Codex CLI is unavailable. Please try again later." });

            // Save the result for the signed-in user
            var critique = critiqueRepository.Add(new Critique
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
                DesignName = string.IsNullOrWhiteSpace(designName) ? "Untitled design" : designName.Trim(),
                ImagePublicId = imagePublicId,
                CreatedDate = DateTime.UtcNow,
                ContrastComment = feedback.ContrastComment,
                ContrastFix = feedback.ContrastFix,
                HierarchyComment = feedback.HierarchyComment,
                HierarchyFix = feedback.HierarchyFix,
                LayoutComment = feedback.LayoutComment,
                LayoutFix = feedback.LayoutFix
            });

            return Ok(new
            {
                critique.Id,
                critique.DesignName,
                critique.CreatedDate,
                critique.ContrastComment,
                critique.ContrastFix,
                critique.HierarchyComment,
                critique.HierarchyFix,
                critique.LayoutComment,
                critique.LayoutFix
            });
        }
    }
}

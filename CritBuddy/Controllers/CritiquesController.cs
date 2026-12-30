using System.Security.Claims;
using CritBuddy.Models.ViewModels;
using CritBuddy.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CritBuddy.Controllers
{
    [Authorize]
    public class CritiquesController : Controller
    {
        private readonly ICritiqueRepository critiqueRepository;
        private readonly IImageRepository imageRepository;

        public CritiquesController(ICritiqueRepository critiqueRepository, IImageRepository imageRepository)
        {
            this.critiqueRepository = critiqueRepository;
            this.imageRepository = imageRepository;
        }

        // The upload page
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // One saved critique, only for the user who owns it
        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var critique = critiqueRepository.Get(id, userId);
            if (critique == null)
                return NotFound();

            return View(new CritiqueDetails
            {
                Critique = critique,
                ImageUrl = imageRepository.GetUrl(critique.ImagePublicId, "c_limit,w_1000"),
                SquintUrl = imageRepository.GetUrl(critique.ImagePublicId, "c_limit,w_1000/e_grayscale/e_blur:600")
            });
        }
    }
}
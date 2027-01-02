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

        // The history page, showing only the signed-in user's critiques
        [HttpGet]
        public IActionResult List()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var items = critiqueRepository.GetAll(userId).Select(c => new CritiqueListItem
            {
                Critique = c,
                // A 300 x 300 thumbnail, cropped from the top of the design
                ThumbnailUrl = imageRepository.GetUrl(c.ImagePublicId, "c_fill,g_north,w_300,h_300")
            });
            return View(items);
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
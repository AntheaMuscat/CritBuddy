using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CritBuddy.Controllers
{
    [Authorize]
    public class CritiquesController : Controller
    {
        // The upload page
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
    }
}
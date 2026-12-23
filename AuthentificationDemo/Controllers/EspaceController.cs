using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthentificationDemo.Controllers
{
    public class EspaceController : Controller
    {
        public IActionResult Public()
        {
            return View();
        }

    [Authorize(Roles = "Admin")]
        public IActionResult Private()
        {
            return View();
        }
        [Authorize]
        public IActionResult EspaceClient()
        {
            return View();
        }
    }
}

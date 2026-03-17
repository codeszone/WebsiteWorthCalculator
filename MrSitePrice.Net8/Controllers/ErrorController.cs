using Microsoft.AspNetCore.Mvc;

namespace MrSitePrice.Net8.Controllers
{
    [Route("error")]
    public class ErrorController : Controller
    {
        [Route("404")]
        public IActionResult NotFound()
        {
            return View();
        }

        [Route("500")]
        public IActionResult InternalServerError()
        {
            return View();
        }
    }
}
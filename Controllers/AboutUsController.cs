using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class AboutUsController : Controller
    {
        // GET: AboutUs / AboutUs/Index
        public IActionResult Index()
        {
            return View();
        }
    }
}

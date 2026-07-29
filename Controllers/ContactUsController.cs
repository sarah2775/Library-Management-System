using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class ContactUsController : Controller
    {
        // GET: ContactUs / ContactUs/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: ContactUs/Index
        // Handles the "Submit Ticket" form. No persistence layer was
        // specified for support tickets, so this simply acknowledges
        // the submission and redirects back with a success message.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string name, string email, string message)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(message))
            {
                TempData["ErrorMessage"] = "Please fill in all fields before submitting.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Thanks for reaching out! Our support desk will get back to you within 24 hours.";
            return RedirectToAction(nameof(Index));
        }
    }
}

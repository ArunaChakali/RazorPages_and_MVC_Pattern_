using Microsoft.AspNetCore.Mvc;
using Assignment2_MVC.Models;

namespace Assignment2_MVC.Controllers
{
    public class UserController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "Add User";
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
            {
                // Return view with validation errors
                return View(user);
            }

            // For demo: pass model to details page (no DB)
            return RedirectToAction(nameof(Details), user);
        }

        [HttpGet]
        public IActionResult Details(User user)
        {
            ViewData["Title"] = "User Details";
            return View(user);
        }
    }
}

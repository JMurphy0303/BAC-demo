using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DemoApp.Models;

namespace DemoApp.Controllers;

public class HomeController : Controller
{
    private readonly AppConfig _config;
    public HomeController(AppConfig config) => _config = config;

    [Authorize]
    public IActionResult Dashboard()
    {
        var userId = int.Parse(User.FindFirst("UserId")!.Value);
        var user = UserStore.Users.FirstOrDefault(u => u.Id == userId);
        return View(user);
    }

    [Authorize]
    public IActionResult Profile(int id)
    {
        if (_config.Hardened)
        {
            // HARDENED: verify the requested id belongs to the logged-in user
            var currentUserId = int.Parse(User.FindFirst("UserId")!.Value);
            if (id != currentUserId) return Forbid();
        }
        // VULNERABLE: no ownership check — any user can request any id

        var user = UserStore.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();
        return View(user);
    }

    [Authorize]
    public IActionResult AdminPanel()
    {
        if (_config.Hardened)
        {
            // HARDENED: enforce admin role
            if (!User.IsInRole("admin")) return Forbid();
        }
        // VULNERABLE: only checks authentication, not role

        return View(UserStore.Users);
    }
}
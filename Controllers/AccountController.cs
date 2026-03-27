using LibraryManagementSystem2.Models;
using LibraryManagementSystem2.ViewModels;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly AccountService _accountService;

    public AccountController(AccountService accountService)
    {
        _accountService = accountService;
    }


    public IActionResult RoleSelection()
    {
        return View();
    }

    // REGISTER PAGE
    public IActionResult Register()
    {
        return View();
    }

    // REGISTER POST
    [HttpPost]
    public async Task<IActionResult> Register(User user)
    {
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
        user.RoleId = 2; // Student

        await _accountService.Register(user);

        return RedirectToAction("Login");
    }

    // LOGIN PAGE
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM model)
    {
        var user = await _accountService.Login(model);

        if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
        {
            ViewBag.Error = "Invalid Login";
            return View();
        }

        // 🔐 Session set
        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("UserRole", user.RoleName);

        // ❌ अगर role mismatch है
        if (user.RoleName != model.Role)
        {
            ViewBag.Error = "Invalid Role Selected";
            return View();
        }

        // 🔥 Redirect
        if (user.RoleName == "Librarian")
            return RedirectToAction("Dashboard", "Librarian");
        else
            return RedirectToAction("Dashboard", "Student");
    }
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

}
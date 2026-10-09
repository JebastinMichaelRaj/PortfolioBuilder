using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Services.Interfaces;
using PortfolioBuilder.Web.Filters;
using PortfolioBuilder.Web.ViewModels;

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>
    /// Handles authentication: Login, Logout, Register, Profile, Change Password.
    /// All session management happens here.
    /// </summary>
    [Route("[controller]/[action]")]
    public class AccountController : BaseController
    {
        private readonly IAuthService _auth;

        public AccountController(IAuthService auth) => _auth = auth;

        // ── LOGIN ─────────────────────────────────────────────────────────
        [HttpGet, Route("/Account/Login")]
        public IActionResult Login()
        {
            if (IsLoggedIn) return RedirectToAction("Dashboard", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return Json(new { success = false, message = "Username and password are required." });

            var (success, message, user) = await _auth.LoginAsync(username, password);
            if (!success)
                return Json(new { success = false, message });

            SetSession(user);
            return Json(new { success = true, redirect = Url.Action("Dashboard", "Home") });
        }

        // ── LOGOUT ────────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Logout()
        {
            ClearSession();
            return RedirectToAction("Login");
        }

        // ── REGISTER ──────────────────────────────────────────────────────
        [HttpGet, Route("/Account/Register")]
        public IActionResult Register()
        {
            if (IsLoggedIn) return RedirectToAction("Dashboard", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel req)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Please fill all required fields." });

            if (req.Password != req.ConfirmPassword)
                return Json(new { success = false, message = "Passwords do not match." });

            var user = new UserModel
            {
                Username  = req.Username?.Trim(),
                Email     = req.Email?.Trim().ToLower(),
                RoleId    = 3, // Default: User
                IsActive  = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "Self-Register"
            };

            var (success, message) = await _auth.RegisterAsync(user, req.Password);
            return Json(new { success, message });
        }

        // ── PROFILE ───────────────────────────────────────────────────────
        [HttpGet]
        [AuthorizeSession]
        public IActionResult Profile() => View();

        // ── CHANGE PASSWORD ───────────────────────────────────────────────
        [HttpPost]
        [AuthorizeSession]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.CurrentPassword) || string.IsNullOrWhiteSpace(vm.NewPassword))
                return Json(new { success = false, message = "All password fields are required." });

            if (vm.NewPassword.Length < 8)
                return Json(new { success = false, message = "New password must be at least 8 characters." });

            if (vm.NewPassword != vm.ConfirmPassword)
                return Json(new { success = false, message = "New passwords do not match." });

            var ok = await _auth.ChangePasswordAsync(CurrentUserId, vm.CurrentPassword, vm.NewPassword);
            return Json(new
            {
                success = ok,
                message = ok
                    ? "Password updated successfully."
                    : "Current password is incorrect."
            });
        }
    }
}

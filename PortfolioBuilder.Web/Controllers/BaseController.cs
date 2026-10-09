using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Core.Models;

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>
    /// Base controller: provides session helpers, current-user accessors,
    /// and a shared SetSession/ClearSession for all controllers.
    /// </summary>
    public abstract class BaseController : Controller
    {
        // ── Session accessors ────────────────────────────────────────────
        protected int    CurrentUserId  => HttpContext.Session.GetInt32("UserId")    ?? 0;
        protected string CurrentUser    => HttpContext.Session.GetString("Username") ?? string.Empty;
        protected string CurrentEmail   => HttpContext.Session.GetString("Email")    ?? string.Empty;
        protected int    CurrentRoleId  => HttpContext.Session.GetInt32("RoleId")    ?? 0;
        protected string CurrentRoleName=> HttpContext.Session.GetString("RoleName") ?? string.Empty;
        protected bool   IsLoggedIn     => CurrentUserId > 0;

        // ── Set session after login ──────────────────────────────────────
        protected void SetSession(UserModel user)
        {
            HttpContext.Session.SetInt32("UserId",    user.UserId);
            HttpContext.Session.SetString("Username", user.Username ?? string.Empty);
            HttpContext.Session.SetString("Email",    user.Email    ?? string.Empty);
            HttpContext.Session.SetInt32("RoleId",    user.RoleId);
            HttpContext.Session.SetString("RoleName", user.RoleName ?? "User");
        }

        // ── Clear session on logout ──────────────────────────────────────
        protected void ClearSession() => HttpContext.Session.Clear();

        // ── Convenience JSON helpers ─────────────────────────────────────
        protected IActionResult JsonSuccess(string message = "Success", object data = null)
            => Json(new { success = true,  message, data });

        protected IActionResult JsonFail(string message = "An error occurred.")
            => Json(new { success = false, message });
    }
}

// =====================================================================
// NOTE: All controllers have been moved to dedicated files:
//   - BaseController.cs         → BaseController
//   - AccountController.cs      → AccountController
//   - HomeController.cs         → HomeController
//   - PortfolioController.cs    → PortfolioController
//   - MasterController.cs       → MasterController
// This file is kept for any shared DTOs / request models.
// =====================================================================

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>Request body for user registration via AJAX.</summary>
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>Request body for saving/updating a user with optional password.</summary>
    public class SaveUserRequest
    {
        public Core.Models.UserModel User     { get; set; } = new();
        public string                Password { get; set; } = string.Empty;
    }

    /// <summary>Request body for bulk permission save.</summary>
    public class SavePermissionsRequest
    {
        public int                                   RoleId      { get; set; }
        public List<Core.Models.PermissionModel>     Permissions { get; set; } = new();
    }
}

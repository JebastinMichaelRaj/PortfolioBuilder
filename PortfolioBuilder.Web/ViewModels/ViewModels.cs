using System.ComponentModel.DataAnnotations;

namespace PortfolioBuilder.Web.ViewModels
{
    public class LoginViewModel
    {
        [Required] public string Username { get; set; }
        [Required] public string Password { get; set; }
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, StringLength(100, MinimumLength = 3)]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(100, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required] public string CurrentPassword { get; set; }
        [Required, StringLength(100, MinimumLength = 8)]
        public string NewPassword { get; set; }
        [Compare("NewPassword")] public string ConfirmPassword { get; set; }
    }

    public class PortfolioBuilderViewModel
    {
        public Core.Models.PortfolioModel Portfolio { get; set; }
        public bool HasPortfolio => Portfolio != null;
        public int CompletionPercentage
        {
            get
            {
                if (Portfolio == null) return 0;
                int score = 0;
                if (!string.IsNullOrEmpty(Portfolio.FullName))    score += 15;
                if (!string.IsNullOrEmpty(Portfolio.AboutMe))     score += 15;
                if (Portfolio.Skills?.Count > 0)                  score += 15;
                if (Portfolio.Experiences?.Count > 0)             score += 15;
                if (Portfolio.Educations?.Count > 0)              score += 10;
                if (Portfolio.Projects?.Count > 0)                score += 15;
                if (Portfolio.Certifications?.Count > 0)          score += 5;
                if (Portfolio.Services?.Count > 0)                score += 5;
                if (Portfolio.Testimonials?.Count > 0)            score += 5;
                return score;
            }
        }
    }

    public class DashboardViewModel
    {
        public string Username { get; set; }
        public string RoleName { get; set; }
        public bool HasPortfolio { get; set; }
        public bool IsPublished { get; set; }
        public string PublicUrl { get; set; }
        public IEnumerable<Core.Models.MenuModel> SidebarMenus { get; set; }
    }
}

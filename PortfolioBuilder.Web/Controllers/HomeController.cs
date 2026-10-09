using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Services.Interfaces;
using PortfolioBuilder.Web.Filters;
using PortfolioBuilder.Web.ViewModels;

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>Dashboard and general app pages.</summary>
    [AuthorizeSession]
    public class HomeController : BaseController
    {
        private readonly IMenuService      _menuService;
        private readonly IPortfolioService _portfolioService;
        private readonly IUserService      _userService;

        public HomeController(IMenuService m, IPortfolioService p, IUserService u)
        {
            _menuService      = m;
            _portfolioService = p;
            _userService      = u;
        }

        public async Task<IActionResult> Dashboard()
        {
            var menus     = await _menuService.GetMenusByRoleAsync(CurrentRoleId);
            var portfolio = await _portfolioService.GetPortfolioByUserIdAsync(CurrentUserId);

            ViewBag.Menus         = menus;
            ViewBag.HasPortfolio  = portfolio != null;
            ViewBag.IsPublished   = portfolio?.IsPublished ?? false;
            ViewBag.PublicUrl     = portfolio?.SlugUrl;
            ViewBag.SkillCount    = portfolio?.Skills?.Count ?? 0;
            ViewBag.ProjectCount  = portfolio?.Projects?.Count ?? 0;
            ViewBag.ExpCount      = portfolio?.Experiences?.Count ?? 0;
            ViewBag.PortfolioId   = portfolio?.PortfolioId ?? 0;

            return View();
        }

        public IActionResult Error() => View();
    }
}

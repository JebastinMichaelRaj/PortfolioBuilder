using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Services.Interfaces;
using PortfolioBuilder.Web.Filters;

namespace PortfolioBuilder.Web.Controllers
{
    [AuthorizeSession]
    [Route("[controller]/[action]")]
    public class MasterController : BaseController
    {
        private readonly IRoleService       _roleService;
        private readonly IMenuService       _menuService;
        private readonly IUserService       _userService;
        private readonly IPermissionService _permService;

        public MasterController(IRoleService r, IMenuService m, IUserService u, IPermissionService p)
        {
            _roleService = r;
            _menuService = m;
            _userService = u;
            _permService = p;
        }

        // ===================== ROLES =====================
        public async Task<IActionResult> Roles()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return View(roles);
        }

        [HttpPost]
        public async Task<IActionResult> SaveRole([FromBody] RoleModel role)
        {
            var result = role.RoleId == 0
                ? await _roleService.CreateRoleAsync(role)
                : await _roleService.UpdateRoleAsync(role);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRoleAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> GetRole(int id)
        {
            var role = await _roleService.GetRoleByIdAsync(id);
            return Json(role);
        }

        // ===================== MENUS =====================
        public async Task<IActionResult> Menus()
        {
            var menus   = await _menuService.GetAllMenusAsync();
            ViewBag.All = menus;
            return View(menus);
        }

        [HttpPost]
        public async Task<IActionResult> SaveMenu([FromBody] MenuModel menu)
        {
            var result = menu.MenuId == 0
                ? await _menuService.CreateMenuAsync(menu)
                : await _menuService.UpdateMenuAsync(menu);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            var result = await _menuService.DeleteMenuAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> GetMenu(int id)
        {
            var menu = await _menuService.GetMenuByIdAsync(id);
            return Json(menu);
        }

        // ===================== USERS =====================
        public async Task<IActionResult> Users()
        {
            var users      = await _userService.GetAllUsersAsync();
            ViewBag.Roles  = await _roleService.GetAllRolesAsync();
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> SaveUser([FromBody] SaveUserRequest req)
        {
            var result = req.User.UserId == 0
                ? await _userService.CreateUserAsync(req.User, req.Password)
                : await _userService.UpdateUserAsync(req.User);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpGet]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return Json(new { user.UserId, user.Username, user.Email, user.RoleId, user.IsActive });
        }

        // ===================== PERMISSIONS =====================
        public async Task<IActionResult> Permissions()
        {
            ViewBag.Roles = await _roleService.GetAllRolesAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPermissions(int roleId)
        {
            var allMenus   = await _menuService.GetAllMenusAsync();
            var perms      = await _permService.GetPermissionsByRoleAsync(roleId);
            var permDict   = perms.ToDictionary(p => p.MenuId);
            var result     = allMenus.Select(m => new PermissionModel
            {
                MenuId    = m.MenuId,
                RoleId    = roleId,
                MenuName  = m.MenuName,
                CanView   = permDict.ContainsKey(m.MenuId) && permDict[m.MenuId].CanView,
                CanCreate = permDict.ContainsKey(m.MenuId) && permDict[m.MenuId].CanCreate,
                CanEdit   = permDict.ContainsKey(m.MenuId) && permDict[m.MenuId].CanEdit,
                CanDelete = permDict.ContainsKey(m.MenuId) && permDict[m.MenuId].CanDelete
            });
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> SavePermissions([FromBody] SavePermissionsRequest req)
        {
            var result = await _permService.SavePermissionsAsync(req.RoleId, req.Permissions);
            return Json(new { success = result.Success, message = result.Message });
        }
    }

}

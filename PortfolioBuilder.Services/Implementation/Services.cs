using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Interfaces;
using PortfolioBuilder.Security.Encryption;
using PortfolioBuilder.Services.Interfaces;

namespace PortfolioBuilder.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEncryptionService _encryption;

        public AuthService(IUserRepository userRepo, IEncryptionService encryption)
        {
            _userRepo   = userRepo;
            _encryption = encryption;
        }

        public async Task<(bool Success, string Message, UserModel User)> LoginAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null) return (false, "Invalid username or password.", null);
            if (!user.IsActive)  return (false, "Account is deactivated.", null);

            if (!_encryption.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                return (false, "Invalid username or password.", null);

            await _userRepo.UpdateLastLoginAsync(user.UserId);
            return (true, "Login successful.", user);
        }

        public async Task<(bool Success, string Message)> RegisterAsync(UserModel user, string password)
        {
            var existing = await _userRepo.GetByUsernameAsync(user.Username);
            if (existing != null) return (false, "Username already exists.");

            var existingEmail = await _userRepo.GetByEmailAsync(user.Email);
            if (existingEmail != null) return (false, "Email already registered.");

            user.PasswordHash = _encryption.HashPassword(password, out var salt);
            user.PasswordSalt = salt;
            user.IsActive     = true;
            user.CreatedAt    = DateTime.UtcNow;

            var id = await _userRepo.CreateAsync(user);
            return id > 0 ? (true, "Registration successful.") : (false, "Registration failed.");
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return false;
            if (!_encryption.VerifyPassword(currentPassword, user.PasswordHash, user.PasswordSalt)) return false;

            user.PasswordHash = _encryption.HashPassword(newPassword, out var salt);
            user.PasswordSalt = salt;
            return await _userRepo.UpdateAsync(user);
        }
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IEncryptionService _encryption;

        public UserService(IUserRepository userRepo, IEncryptionService encryption)
        {
            _userRepo   = userRepo;
            _encryption = encryption;
        }

        public async Task<IEnumerable<UserModel>> GetAllUsersAsync() => await _userRepo.GetAllAsync();
        public async Task<UserModel> GetUserByIdAsync(int id) => await _userRepo.GetByIdAsync(id);

        public async Task<(bool Success, string Message)> CreateUserAsync(UserModel user, string password)
        {
            user.PasswordHash = _encryption.HashPassword(password, out var salt);
            user.PasswordSalt = salt;
            user.IsActive     = true;
            var id = await _userRepo.CreateAsync(user);
            return id > 0 ? (true, "User created.") : (false, "Failed to create user.");
        }

        public async Task<(bool Success, string Message)> UpdateUserAsync(UserModel user)
        {
            var ok = await _userRepo.UpdateAsync(user);
            return ok ? (true, "User updated.") : (false, "Update failed.");
        }

        public async Task<(bool Success, string Message)> DeleteUserAsync(int id)
        {
            var ok = await _userRepo.DeleteAsync(id);
            return ok ? (true, "User deleted.") : (false, "Delete failed.");
        }
    }

    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepo;
        public RoleService(IRoleRepository roleRepo) => _roleRepo = roleRepo;

        public async Task<IEnumerable<RoleModel>> GetAllRolesAsync() => await _roleRepo.GetAllAsync();
        public async Task<RoleModel> GetRoleByIdAsync(int id) => await _roleRepo.GetByIdAsync(id);

        public async Task<(bool Success, string Message)> CreateRoleAsync(RoleModel role)
        {
            var id = await _roleRepo.CreateAsync(role);
            return id > 0 ? (true, "Role created.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> UpdateRoleAsync(RoleModel role)
        {
            var ok = await _roleRepo.UpdateAsync(role);
            return ok ? (true, "Role updated.") : (false, "Update failed.");
        }

        public async Task<(bool Success, string Message)> DeleteRoleAsync(int id)
        {
            var ok = await _roleRepo.DeleteAsync(id);
            return ok ? (true, "Role deleted.") : (false, "Cannot delete role.");
        }
    }

    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepo;
        public MenuService(IMenuRepository menuRepo) => _menuRepo = menuRepo;

        public async Task<IEnumerable<MenuModel>> GetAllMenusAsync()   => await _menuRepo.GetAllAsync();
        public async Task<IEnumerable<MenuModel>> GetMenuTreeAsync()   => await _menuRepo.GetMenuTreeAsync();
        public async Task<IEnumerable<MenuModel>> GetMenusByRoleAsync(int roleId) => await _menuRepo.GetMenusByRoleAsync(roleId);
        public async Task<MenuModel> GetMenuByIdAsync(int id)          => await _menuRepo.GetByIdAsync(id);

        public async Task<(bool Success, string Message)> CreateMenuAsync(MenuModel menu)
        {
            var id = await _menuRepo.CreateAsync(menu);
            return id > 0 ? (true, "Menu created.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> UpdateMenuAsync(MenuModel menu)
        {
            var ok = await _menuRepo.UpdateAsync(menu);
            return ok ? (true, "Menu updated.") : (false, "Update failed.");
        }

        public async Task<(bool Success, string Message)> DeleteMenuAsync(int id)
        {
            var ok = await _menuRepo.DeleteAsync(id);
            return ok ? (true, "Menu deleted.") : (false, "Failed.");
        }
    }

    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permRepo;
        public PermissionService(IPermissionRepository permRepo) => _permRepo = permRepo;

        public async Task<IEnumerable<PermissionModel>> GetPermissionsByRoleAsync(int roleId) =>
            await _permRepo.GetByRoleIdAsync(roleId);

        public async Task<bool> HasPermissionAsync(int roleId, int menuId, string action) =>
            await _permRepo.HasPermissionAsync(roleId, menuId, action);

        public async Task<(bool Success, string Message)> SavePermissionsAsync(int roleId, List<PermissionModel> perms)
        {
            var ok = await _permRepo.SavePermissionsAsync(roleId, perms);
            return ok ? (true, "Permissions saved.") : (false, "Failed.");
        }
    }

    public class PortfolioService : IPortfolioService
    {
        private readonly IPortfolioRepository _repo;
        public PortfolioService(IPortfolioRepository repo) => _repo = repo;

        public async Task<PortfolioModel> GetPortfolioByUserIdAsync(int userId) => await _repo.GetByUserIdAsync(userId);
        public async Task<PortfolioModel> GetPortfolioBySlugAsync(string slug)  => await _repo.GetBySlugAsync(slug);

        public async Task<(bool Success, string Message, int PortfolioId)> SavePortfolioAsync(PortfolioModel portfolio)
        {
            try
            {
                if (string.IsNullOrEmpty(portfolio.SlugUrl))
                    portfolio.SlugUrl = await GenerateSlugAsync(portfolio.FullName);

                if (portfolio.PortfolioId == 0)
                {
                    var id = await _repo.CreateAsync(portfolio);
                    return (true, "Portfolio created.", id);
                }
                else
                {
                    await _repo.UpdateAsync(portfolio);
                    return (true, "Portfolio updated.", portfolio.PortfolioId);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message, 0);
            }
        }

        public async Task<(bool Success, string Message)> PublishPortfolioAsync(int portfolioId, bool publish)
        {
            var ok = await _repo.PublishAsync(portfolioId, publish);
            return ok ? (true, publish ? "Portfolio published!" : "Portfolio unpublished.") : (false, "Failed.");
        }

        public async Task<string> GenerateSlugAsync(string name)
        {
            var slug = name.ToLower().Replace(" ", "-").Replace(".", "").Replace(",", "");
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\-]", "");
            return $"{slug}-{DateTime.UtcNow.Ticks % 10000}";
        }

        public async Task<(bool Success, string Message)> SaveSkillAsync(SkillModel s)
        {
            var id = s.SkillId == 0 ? await _repo.AddSkillAsync(s) : (await _repo.UpdateSkillAsync(s) ? s.SkillId : 0);
            return id > 0 ? (true, "Skill saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteSkillAsync(int id) =>
            await _repo.DeleteSkillAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveExperienceAsync(ExperienceModel e)
        {
            var id = e.ExperienceId == 0 ? await _repo.AddExperienceAsync(e) : (await _repo.UpdateExperienceAsync(e) ? e.ExperienceId : 0);
            return id > 0 ? (true, "Experience saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteExperienceAsync(int id) =>
            await _repo.DeleteExperienceAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveEducationAsync(EducationModel e)
        {
            var id = e.EducationId == 0 ? await _repo.AddEducationAsync(e) : (await _repo.UpdateEducationAsync(e) ? e.EducationId : 0);
            return id > 0 ? (true, "Education saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteEducationAsync(int id) =>
            await _repo.DeleteEducationAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveProjectAsync(ProjectModel p)
        {
            var id = p.ProjectId == 0 ? await _repo.AddProjectAsync(p) : (await _repo.UpdateProjectAsync(p) ? p.ProjectId : 0);
            return id > 0 ? (true, "Project saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteProjectAsync(int id) =>
            await _repo.DeleteProjectAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveCertificationAsync(CertificationModel c)
        {
            var id = c.CertificationId == 0 ? await _repo.AddCertificationAsync(c) : (await _repo.UpdateCertificationAsync(c) ? c.CertificationId : 0);
            return id > 0 ? (true, "Certification saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteCertificationAsync(int id) =>
            await _repo.DeleteCertificationAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveServiceAsync(ServiceModel s)
        {
            var id = s.ServiceId == 0 ? await _repo.AddServiceAsync(s) : (await _repo.UpdateServiceAsync(s) ? s.ServiceId : 0);
            return id > 0 ? (true, "Service saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteServiceAsync(int id) =>
            await _repo.DeleteServiceAsync(id) ? (true, "Deleted.") : (false, "Failed.");

        public async Task<(bool Success, string Message)> SaveTestimonialAsync(TestimonialModel t)
        {
            var id = t.TestimonialId == 0 ? await _repo.AddTestimonialAsync(t) : (await _repo.UpdateTestimonialAsync(t) ? t.TestimonialId : 0);
            return id > 0 ? (true, "Testimonial saved.") : (false, "Failed.");
        }

        public async Task<(bool Success, string Message)> DeleteTestimonialAsync(int id) =>
            await _repo.DeleteTestimonialAsync(id) ? (true, "Deleted.") : (false, "Failed.");
    }
}

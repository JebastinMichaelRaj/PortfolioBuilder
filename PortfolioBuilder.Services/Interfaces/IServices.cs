using PortfolioBuilder.Core.Models;

namespace PortfolioBuilder.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, UserModel User)> LoginAsync(string username, string password);
        Task<(bool Success, string Message)> RegisterAsync(UserModel user, string password);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    }

    public interface IUserService
    {
        Task<IEnumerable<UserModel>> GetAllUsersAsync();
        Task<UserModel> GetUserByIdAsync(int userId);
        Task<(bool Success, string Message)> CreateUserAsync(UserModel user, string password);
        Task<(bool Success, string Message)> UpdateUserAsync(UserModel user);
        Task<(bool Success, string Message)> DeleteUserAsync(int userId);
    }

    public interface IRoleService
    {
        Task<IEnumerable<RoleModel>> GetAllRolesAsync();
        Task<RoleModel> GetRoleByIdAsync(int roleId);
        Task<(bool Success, string Message)> CreateRoleAsync(RoleModel role);
        Task<(bool Success, string Message)> UpdateRoleAsync(RoleModel role);
        Task<(bool Success, string Message)> DeleteRoleAsync(int roleId);
    }

    public interface IMenuService
    {
        Task<IEnumerable<MenuModel>> GetAllMenusAsync();
        Task<IEnumerable<MenuModel>> GetMenuTreeAsync();
        Task<IEnumerable<MenuModel>> GetMenusByRoleAsync(int roleId);
        Task<MenuModel> GetMenuByIdAsync(int menuId);
        Task<(bool Success, string Message)> CreateMenuAsync(MenuModel menu);
        Task<(bool Success, string Message)> UpdateMenuAsync(MenuModel menu);
        Task<(bool Success, string Message)> DeleteMenuAsync(int menuId);
    }

    public interface IPermissionService
    {
        Task<IEnumerable<PermissionModel>> GetPermissionsByRoleAsync(int roleId);
        Task<bool> HasPermissionAsync(int roleId, int menuId, string action);
        Task<(bool Success, string Message)> SavePermissionsAsync(int roleId, List<PermissionModel> permissions);
    }

    public interface IPortfolioService
    {
        Task<PortfolioModel> GetPortfolioByUserIdAsync(int userId);
        Task<PortfolioModel> GetPortfolioBySlugAsync(string slug);
        Task<(bool Success, string Message, int PortfolioId)> SavePortfolioAsync(PortfolioModel portfolio);
        Task<(bool Success, string Message)> PublishPortfolioAsync(int portfolioId, bool publish);
        Task<string> GenerateSlugAsync(string name);

        // Section services
        Task<(bool Success, string Message)> SaveSkillAsync(SkillModel skill);
        Task<(bool Success, string Message)> DeleteSkillAsync(int skillId);
        Task<(bool Success, string Message)> SaveExperienceAsync(ExperienceModel experience);
        Task<(bool Success, string Message)> DeleteExperienceAsync(int id);
        Task<(bool Success, string Message)> SaveEducationAsync(EducationModel education);
        Task<(bool Success, string Message)> DeleteEducationAsync(int id);
        Task<(bool Success, string Message)> SaveProjectAsync(ProjectModel project);
        Task<(bool Success, string Message)> DeleteProjectAsync(int id);
        Task<(bool Success, string Message)> SaveCertificationAsync(CertificationModel cert);
        Task<(bool Success, string Message)> DeleteCertificationAsync(int id);
        Task<(bool Success, string Message)> SaveServiceAsync(ServiceModel service);
        Task<(bool Success, string Message)> DeleteServiceAsync(int id);
        Task<(bool Success, string Message)> SaveTestimonialAsync(TestimonialModel testimonial);
        Task<(bool Success, string Message)> DeleteTestimonialAsync(int id);
    }

    public interface IPortfolioExportService
    {
        Task<byte[]> ExportPortfolioAsZipAsync(int portfolioId);
    }
}

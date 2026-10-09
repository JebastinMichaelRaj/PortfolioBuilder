using PortfolioBuilder.Core.Models;

namespace PortfolioBuilder.Infrastructure.Interfaces
{
    public interface IUserRepository
    {
        Task<UserModel> GetByIdAsync(int userId);
        Task<UserModel> GetByUsernameAsync(string username);
        Task<UserModel> GetByEmailAsync(string email);
        Task<IEnumerable<UserModel>> GetAllAsync();
        Task<int> CreateAsync(UserModel user);
        Task<bool> UpdateAsync(UserModel user);
        Task<bool> DeleteAsync(int userId);
        Task<bool> UpdateLastLoginAsync(int userId);
    }

    public interface IRoleRepository
    {
        Task<RoleModel> GetByIdAsync(int roleId);
        Task<IEnumerable<RoleModel>> GetAllAsync();
        Task<int> CreateAsync(RoleModel role);
        Task<bool> UpdateAsync(RoleModel role);
        Task<bool> DeleteAsync(int roleId);
    }

    public interface IMenuRepository
    {
        Task<MenuModel> GetByIdAsync(int menuId);
        Task<IEnumerable<MenuModel>> GetAllAsync();
        Task<IEnumerable<MenuModel>> GetMenuTreeAsync();
        Task<IEnumerable<MenuModel>> GetMenusByRoleAsync(int roleId);
        Task<int> CreateAsync(MenuModel menu);
        Task<bool> UpdateAsync(MenuModel menu);
        Task<bool> DeleteAsync(int menuId);
    }

    public interface IPermissionRepository
    {
        Task<IEnumerable<PermissionModel>> GetByRoleIdAsync(int roleId);
        Task<PermissionModel> GetByRoleAndMenuAsync(int roleId, int menuId);
        Task<bool> HasPermissionAsync(int roleId, int menuId, string action);
        Task<bool> SavePermissionsAsync(int roleId, List<PermissionModel> permissions);
        Task<bool> DeleteByRoleIdAsync(int roleId);
    }

    public interface IPortfolioRepository
    {
        Task<PortfolioModel> GetByUserIdAsync(int userId);
        Task<PortfolioModel> GetByIdAsync(int portfolioId);
        Task<PortfolioModel> GetBySlugAsync(string slug);
        Task<int> CreateAsync(PortfolioModel portfolio);
        Task<bool> UpdateAsync(PortfolioModel portfolio);
        Task<bool> DeleteAsync(int portfolioId);
        Task<bool> PublishAsync(int portfolioId, bool publish);

        // Skills
        Task<int> AddSkillAsync(SkillModel skill);
        Task<bool> UpdateSkillAsync(SkillModel skill);
        Task<bool> DeleteSkillAsync(int skillId);
        Task<IEnumerable<SkillModel>> GetSkillsByPortfolioAsync(int portfolioId);

        // Experiences
        Task<int> AddExperienceAsync(ExperienceModel experience);
        Task<bool> UpdateExperienceAsync(ExperienceModel experience);
        Task<bool> DeleteExperienceAsync(int experienceId);

        // Educations
        Task<int> AddEducationAsync(EducationModel education);
        Task<bool> UpdateEducationAsync(EducationModel education);
        Task<bool> DeleteEducationAsync(int educationId);

        // Projects
        Task<int> AddProjectAsync(ProjectModel project);
        Task<bool> UpdateProjectAsync(ProjectModel project);
        Task<bool> DeleteProjectAsync(int projectId);

        // Certifications
        Task<int> AddCertificationAsync(CertificationModel certification);
        Task<bool> UpdateCertificationAsync(CertificationModel certification);
        Task<bool> DeleteCertificationAsync(int certificationId);

        // Services
        Task<int> AddServiceAsync(ServiceModel service);
        Task<bool> UpdateServiceAsync(ServiceModel service);
        Task<bool> DeleteServiceAsync(int serviceId);

        // Testimonials
        Task<int> AddTestimonialAsync(TestimonialModel testimonial);
        Task<bool> UpdateTestimonialAsync(TestimonialModel testimonial);
        Task<bool> DeleteTestimonialAsync(int testimonialId);
    }
}

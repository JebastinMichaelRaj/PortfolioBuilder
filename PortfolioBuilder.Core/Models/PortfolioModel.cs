namespace PortfolioBuilder.Core.Models
{
    public class PortfolioModel
    {
        public int PortfolioId { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
        public string TagLine { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string GitHubUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string AboutMe { get; set; }
        public string ProfileImagePath { get; set; }
        public string ThemeColor { get; set; }
        public string FontFamily { get; set; }
        public string TemplateName { get; set; }
        public bool IsPublished { get; set; }
        public string SlugUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public List<SkillModel> Skills { get; set; } = new();
        public List<ExperienceModel> Experiences { get; set; } = new();
        public List<EducationModel> Educations { get; set; } = new();
        public List<ProjectModel> Projects { get; set; } = new();
        public List<CertificationModel> Certifications { get; set; } = new();
        public List<ServiceModel> Services { get; set; } = new();
        public List<TestimonialModel> Testimonials { get; set; } = new();
    }

    public class SkillModel
    {
        public int SkillId { get; set; }
        public int PortfolioId { get; set; }
        public string SkillName { get; set; }
        public int Percentage { get; set; }
        public string Category { get; set; }
        public int SortOrder { get; set; }
    }

    public class ExperienceModel
    {
        public int ExperienceId { get; set; }
        public int PortfolioId { get; set; }
        public string Company { get; set; }
        public string Position { get; set; }
        public string Location { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrentJob { get; set; }
        public string Description { get; set; }
        public string Technologies { get; set; }
    }

    public class EducationModel
    {
        public int EducationId { get; set; }
        public int PortfolioId { get; set; }
        public string Institution { get; set; }
        public string Degree { get; set; }
        public string FieldOfStudy { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrentlyStudying { get; set; }
        public string Grade { get; set; }
        public string Description { get; set; }
    }

    public class ProjectModel
    {
        public int ProjectId { get; set; }
        public int PortfolioId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Technologies { get; set; }
        public string LiveUrl { get; set; }
        public string GitHubUrl { get; set; }
        public string ImagePath { get; set; }
        public string Category { get; set; }
        public bool IsFeatured { get; set; }
        public int SortOrder { get; set; }
    }

    public class CertificationModel
    {
        public int CertificationId { get; set; }
        public int PortfolioId { get; set; }
        public string CertName { get; set; }
        public string IssuingOrg { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string CredentialId { get; set; }
        public string CertUrl { get; set; }
        public string ImagePath { get; set; }
    }

    public class ServiceModel
    {
        public int ServiceId { get; set; }
        public int PortfolioId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
    }

    public class TestimonialModel
    {
        public int TestimonialId { get; set; }
        public int PortfolioId { get; set; }
        public string ClientName { get; set; }
        public string ClientTitle { get; set; }
        public string ClientCompany { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }
        public string ImagePath { get; set; }
    }
}

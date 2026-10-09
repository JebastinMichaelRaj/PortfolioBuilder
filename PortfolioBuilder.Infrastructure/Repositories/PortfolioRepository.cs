using Dapper;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Data;
using PortfolioBuilder.Infrastructure.Interfaces;

namespace PortfolioBuilder.Infrastructure.Repositories
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly IDbConnectionFactory _db;
        public PortfolioRepository(IDbConnectionFactory db) => _db = db;

        public async Task<PortfolioModel> GetByUserIdAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            using var multi = await conn.QueryMultipleAsync("EXEC sp_GetPortfolioByUserId @UserId", new { UserId = userId });

            var portfolio = await multi.ReadFirstOrDefaultAsync<PortfolioModel>();
            if (portfolio == null) return null;

            portfolio.Skills        = (await multi.ReadAsync<SkillModel>()).ToList();
            portfolio.Experiences   = (await multi.ReadAsync<ExperienceModel>()).ToList();
            portfolio.Educations    = (await multi.ReadAsync<EducationModel>()).ToList();
            portfolio.Projects      = (await multi.ReadAsync<ProjectModel>()).ToList();
            portfolio.Certifications= (await multi.ReadAsync<CertificationModel>()).ToList();
            portfolio.Services      = (await multi.ReadAsync<ServiceModel>()).ToList();
            portfolio.Testimonials  = (await multi.ReadAsync<TestimonialModel>()).ToList();
            return portfolio;
        }

        public async Task<PortfolioModel> GetByIdAsync(int portfolioId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<PortfolioModel>(
                "SELECT * FROM Portfolios WHERE PortfolioId=@PortfolioId", new { PortfolioId = portfolioId });
        }

        public async Task<PortfolioModel> GetBySlugAsync(string slug)
        {
            using var conn = _db.CreateConnection();
            var portfolio = await conn.QueryFirstOrDefaultAsync<PortfolioModel>(
                "SELECT * FROM Portfolios WHERE SlugUrl=@SlugUrl AND IsPublished=1", new { SlugUrl = slug });
            if (portfolio != null)
            {
                portfolio.Skills        = (await GetSkillsByPortfolioAsync(portfolio.PortfolioId)).ToList();
                portfolio.Experiences   = (await conn.QueryAsync<ExperienceModel>("SELECT * FROM Experiences WHERE PortfolioId=@Id ORDER BY StartDate DESC", new { Id = portfolio.PortfolioId })).ToList();
                portfolio.Educations    = (await conn.QueryAsync<EducationModel>("SELECT * FROM Educations WHERE PortfolioId=@Id ORDER BY StartDate DESC", new { Id = portfolio.PortfolioId })).ToList();
                portfolio.Projects      = (await conn.QueryAsync<ProjectModel>("SELECT * FROM Projects WHERE PortfolioId=@Id ORDER BY SortOrder", new { Id = portfolio.PortfolioId })).ToList();
                portfolio.Certifications= (await conn.QueryAsync<CertificationModel>("SELECT * FROM Certifications WHERE PortfolioId=@Id", new { Id = portfolio.PortfolioId })).ToList();
                portfolio.Services      = (await conn.QueryAsync<ServiceModel>("SELECT * FROM Services WHERE PortfolioId=@Id ORDER BY SortOrder", new { Id = portfolio.PortfolioId })).ToList();
                portfolio.Testimonials  = (await conn.QueryAsync<TestimonialModel>("SELECT * FROM Testimonials WHERE PortfolioId=@Id", new { Id = portfolio.PortfolioId })).ToList();
            }
            return portfolio;
        }

        public async Task<int> CreateAsync(PortfolioModel p)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Portfolios (UserId,FullName,Title,TagLine,Email,Phone,Location,Website,
                  LinkedInUrl,GitHubUrl,TwitterUrl,AboutMe,ProfileImagePath,ThemeColor,FontFamily,TemplateName,IsPublished,SlugUrl)
                  VALUES (@UserId,@FullName,@Title,@TagLine,@Email,@Phone,@Location,@Website,
                  @LinkedInUrl,@GitHubUrl,@TwitterUrl,@AboutMe,@ProfileImagePath,@ThemeColor,@FontFamily,@TemplateName,@IsPublished,@SlugUrl);
                  SELECT SCOPE_IDENTITY();", p);
        }

        public async Task<bool> UpdateAsync(PortfolioModel p)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                @"UPDATE Portfolios SET FullName=@FullName, Title=@Title, TagLine=@TagLine, Email=@Email,
                  Phone=@Phone, Location=@Location, Website=@Website, LinkedInUrl=@LinkedInUrl,
                  GitHubUrl=@GitHubUrl, TwitterUrl=@TwitterUrl, AboutMe=@AboutMe,
                  ProfileImagePath=@ProfileImagePath, ThemeColor=@ThemeColor, FontFamily=@FontFamily,
                  TemplateName=@TemplateName, UpdatedAt=GETDATE()
                  WHERE PortfolioId=@PortfolioId", p);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int portfolioId)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync("DELETE FROM Portfolios WHERE PortfolioId=@Id", new { Id = portfolioId });
            return rows > 0;
        }

        public async Task<bool> PublishAsync(int portfolioId, bool publish)
        {
            using var conn = _db.CreateConnection();
            var rows = await conn.ExecuteAsync(
                "UPDATE Portfolios SET IsPublished=@Publish, UpdatedAt=GETDATE() WHERE PortfolioId=@Id",
                new { Publish = publish, Id = portfolioId });
            return rows > 0;
        }

        // ---- Skills ----
        public async Task<IEnumerable<SkillModel>> GetSkillsByPortfolioAsync(int portfolioId)
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<SkillModel>(
                "SELECT * FROM Skills WHERE PortfolioId=@Id ORDER BY SortOrder", new { Id = portfolioId });
        }

        public async Task<int> AddSkillAsync(SkillModel s)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Skills (PortfolioId,SkillName,Percentage,Category,SortOrder) VALUES (@PortfolioId,@SkillName,@Percentage,@Category,@SortOrder); SELECT SCOPE_IDENTITY();", s);
        }

        public async Task<bool> UpdateSkillAsync(SkillModel s)
        {
            using var conn = _db.CreateConnection();
            var r = await conn.ExecuteAsync(
                "UPDATE Skills SET SkillName=@SkillName,Percentage=@Percentage,Category=@Category,SortOrder=@SortOrder WHERE SkillId=@SkillId", s);
            return r > 0;
        }

        public async Task<bool> DeleteSkillAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Skills WHERE SkillId=@Id", new { Id = id }) > 0;
        }

        // ---- Experiences ----
        public async Task<int> AddExperienceAsync(ExperienceModel e)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Experiences (PortfolioId,Company,Position,Location,StartDate,EndDate,IsCurrentJob,Description,Technologies)
                  VALUES (@PortfolioId,@Company,@Position,@Location,@StartDate,@EndDate,@IsCurrentJob,@Description,@Technologies);
                  SELECT SCOPE_IDENTITY();", e);
        }

        public async Task<bool> UpdateExperienceAsync(ExperienceModel e)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Experiences SET Company=@Company,Position=@Position,Location=@Location,StartDate=@StartDate,EndDate=@EndDate,IsCurrentJob=@IsCurrentJob,Description=@Description,Technologies=@Technologies WHERE ExperienceId=@ExperienceId", e) > 0;
        }

        public async Task<bool> DeleteExperienceAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Experiences WHERE ExperienceId=@Id", new { Id = id }) > 0;
        }

        // ---- Educations ----
        public async Task<int> AddEducationAsync(EducationModel e)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Educations (PortfolioId,Institution,Degree,FieldOfStudy,StartDate,EndDate,IsCurrentlyStudying,Grade,Description)
                  VALUES (@PortfolioId,@Institution,@Degree,@FieldOfStudy,@StartDate,@EndDate,@IsCurrentlyStudying,@Grade,@Description);
                  SELECT SCOPE_IDENTITY();", e);
        }

        public async Task<bool> UpdateEducationAsync(EducationModel e)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Educations SET Institution=@Institution,Degree=@Degree,FieldOfStudy=@FieldOfStudy,StartDate=@StartDate,EndDate=@EndDate,IsCurrentlyStudying=@IsCurrentlyStudying,Grade=@Grade,Description=@Description WHERE EducationId=@EducationId", e) > 0;
        }

        public async Task<bool> DeleteEducationAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Educations WHERE EducationId=@Id", new { Id = id }) > 0;
        }

        // ---- Projects ----
        public async Task<int> AddProjectAsync(ProjectModel p)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Projects (PortfolioId,Title,Description,Technologies,LiveUrl,GitHubUrl,ImagePath,Category,IsFeatured,SortOrder)
                  VALUES (@PortfolioId,@Title,@Description,@Technologies,@LiveUrl,@GitHubUrl,@ImagePath,@Category,@IsFeatured,@SortOrder);
                  SELECT SCOPE_IDENTITY();", p);
        }

        public async Task<bool> UpdateProjectAsync(ProjectModel p)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Projects SET Title=@Title,Description=@Description,Technologies=@Technologies,LiveUrl=@LiveUrl,GitHubUrl=@GitHubUrl,ImagePath=@ImagePath,Category=@Category,IsFeatured=@IsFeatured,SortOrder=@SortOrder WHERE ProjectId=@ProjectId", p) > 0;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Projects WHERE ProjectId=@Id", new { Id = id }) > 0;
        }

        // ---- Certifications ----
        public async Task<int> AddCertificationAsync(CertificationModel c)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO Certifications (PortfolioId,CertName,IssuingOrg,IssueDate,ExpiryDate,CredentialId,CertUrl,ImagePath)
                  VALUES (@PortfolioId,@CertName,@IssuingOrg,@IssueDate,@ExpiryDate,@CredentialId,@CertUrl,@ImagePath);
                  SELECT SCOPE_IDENTITY();", c);
        }

        public async Task<bool> UpdateCertificationAsync(CertificationModel c)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Certifications SET CertName=@CertName,IssuingOrg=@IssuingOrg,IssueDate=@IssueDate,ExpiryDate=@ExpiryDate,CredentialId=@CredentialId,CertUrl=@CertUrl,ImagePath=@ImagePath WHERE CertificationId=@CertificationId", c) > 0;
        }

        public async Task<bool> DeleteCertificationAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Certifications WHERE CertificationId=@Id", new { Id = id }) > 0;
        }

        // ---- Services ----
        public async Task<int> AddServiceAsync(ServiceModel s)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Services (PortfolioId,Title,Description,Icon,SortOrder) VALUES (@PortfolioId,@Title,@Description,@Icon,@SortOrder); SELECT SCOPE_IDENTITY();", s);
        }

        public async Task<bool> UpdateServiceAsync(ServiceModel s)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Services SET Title=@Title,Description=@Description,Icon=@Icon,SortOrder=@SortOrder WHERE ServiceId=@ServiceId", s) > 0;
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Services WHERE ServiceId=@Id", new { Id = id }) > 0;
        }

        // ---- Testimonials ----
        public async Task<int> AddTestimonialAsync(TestimonialModel t)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(
                "INSERT INTO Testimonials (PortfolioId,ClientName,ClientTitle,ClientCompany,Message,Rating,ImagePath) VALUES (@PortfolioId,@ClientName,@ClientTitle,@ClientCompany,@Message,@Rating,@ImagePath); SELECT SCOPE_IDENTITY();", t);
        }

        public async Task<bool> UpdateTestimonialAsync(TestimonialModel t)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync(
                "UPDATE Testimonials SET ClientName=@ClientName,ClientTitle=@ClientTitle,ClientCompany=@ClientCompany,Message=@Message,Rating=@Rating,ImagePath=@ImagePath WHERE TestimonialId=@TestimonialId", t) > 0;
        }

        public async Task<bool> DeleteTestimonialAsync(int id)
        {
            using var conn = _db.CreateConnection();
            return await conn.ExecuteAsync("DELETE FROM Testimonials WHERE TestimonialId=@Id", new { Id = id }) > 0;
        }
    }
}

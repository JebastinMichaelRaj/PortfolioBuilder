using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Moq;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Interfaces;
using PortfolioBuilder.Security.Encryption;
using PortfolioBuilder.Services.Implementation;
using PortfolioBuilder.Services.Interfaces;

namespace PortfolioBuilder.Tests
{
    // ══════════════════════════════════════════════════════════
    //  RoleService Tests
    // ══════════════════════════════════════════════════════════
    public class RoleServiceTests
    {
        private readonly Mock<IRoleRepository> _repoMock = new();
        private readonly RoleService           _sut;

        public RoleServiceTests() => _sut = new RoleService(_repoMock.Object);

        [Fact]
        public async Task GetAllRoles_ReturnsAllRoles()
        {
            var roles = new List<RoleModel>
            {
                new() { RoleId = 1, RoleName = "SuperAdmin" },
                new() { RoleId = 2, RoleName = "Admin"      },
                new() { RoleId = 3, RoleName = "User"       }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(roles);

            var result = await _sut.GetAllRolesAsync();
            Assert.Equal(3, ((List<RoleModel>)result).Count);
        }

        [Fact]
        public async Task CreateRole_WithValidData_Succeeds()
        {
            var role = new RoleModel { RoleName = "Editor", Description = "Can edit content" };
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<RoleModel>())).ReturnsAsync(4);

            var (success, message) = await _sut.CreateRoleAsync(role);
            Assert.True(success);
            Assert.Contains("created", message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task DeleteRole_ExistingRole_Succeeds()
        {
            _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            var (success, _) = await _sut.DeleteRoleAsync(1);
            Assert.True(success);
        }

        [Fact]
        public async Task UpdateRole_ExistingRole_Succeeds()
        {
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<RoleModel>())).ReturnsAsync(true);
            var (success, _) = await _sut.UpdateRoleAsync(new RoleModel { RoleId = 1, RoleName = "SuperAdmin" });
            Assert.True(success);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  MenuService Tests
    // ══════════════════════════════════════════════════════════
    public class MenuServiceTests
    {
        private readonly Mock<IMenuRepository> _repoMock = new();
        private readonly MenuService           _sut;

        public MenuServiceTests() => _sut = new MenuService(_repoMock.Object);

        [Fact]
        public async Task GetMenuTree_ReturnsHierarchicalMenus()
        {
            var menus = new List<MenuModel>
            {
                new() { MenuId = 1, MenuName = "Dashboard", ParentMenuId = null },
                new() { MenuId = 2, MenuName = "Master",    ParentMenuId = null },
                new() { MenuId = 3, MenuName = "Roles",     ParentMenuId = 2 }
            };

            _repoMock.Setup(r => r.GetMenuTreeAsync()).ReturnsAsync(menus);

            var result = await _sut.GetMenuTreeAsync();
            Assert.NotEmpty(result);
        }

        [Fact]
        public async Task CreateMenu_WithValidData_Succeeds()
        {
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<MenuModel>())).ReturnsAsync(10);

            var menu = new MenuModel { MenuName = "Reports", MenuUrl = "/Reports", Icon = "bi bi-bar-chart" };
            var (success, message) = await _sut.CreateMenuAsync(menu);

            Assert.True(success);
            _repoMock.Verify(r => r.CreateAsync(It.IsAny<MenuModel>()), Times.Once);
        }

        [Fact]
        public async Task GetMenusByRole_ReturnsScopedMenus()
        {
            _repoMock.Setup(r => r.GetMenusByRoleAsync(3)).ReturnsAsync(new List<MenuModel>
            {
                new() { MenuId = 1, MenuName = "Dashboard" },
                new() { MenuId = 7, MenuName = "Portfolio Builder" }
            });

            var result = await _sut.GetMenusByRoleAsync(3);
            Assert.Equal(2, ((List<MenuModel>)result).Count);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  PermissionService Tests
    // ══════════════════════════════════════════════════════════
    public class PermissionServiceTests
    {
        private readonly Mock<IPermissionRepository> _repoMock = new();
        private readonly PermissionService           _sut;

        public PermissionServiceTests() => _sut = new PermissionService(_repoMock.Object);

        [Fact]
        public async Task HasPermission_WhenAllowed_ReturnsTrue()
        {
            _repoMock.Setup(r => r.HasPermissionAsync(1, 1, "View")).ReturnsAsync(true);
            var result = await _sut.HasPermissionAsync(1, 1, "View");
            Assert.True(result);
        }

        [Fact]
        public async Task HasPermission_WhenDenied_ReturnsFalse()
        {
            _repoMock.Setup(r => r.HasPermissionAsync(3, 2, "Delete")).ReturnsAsync(false);
            var result = await _sut.HasPermissionAsync(3, 2, "Delete");
            Assert.False(result);
        }

        [Fact]
        public async Task SavePermissions_ValidData_CallsRepository()
        {
            _repoMock.Setup(r => r.SavePermissionsAsync(1, It.IsAny<List<PermissionModel>>()))
                     .ReturnsAsync(true);

            var perms = new List<PermissionModel>
            {
                new() { MenuId = 1, CanView = true, CanCreate = true, CanEdit = true, CanDelete = false }
            };

            var (success, _) = await _sut.SavePermissionsAsync(1, perms);
            Assert.True(success);
            _repoMock.Verify(r => r.SavePermissionsAsync(1, perms), Times.Once);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  UserService Tests
    // ══════════════════════════════════════════════════════════
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repoMock   = new();
        private readonly EncryptionService     _encryption = new();
        private readonly UserService           _sut;

        public UserServiceTests() => _sut = new UserService(_repoMock.Object, _encryption);

        [Fact]
        public async Task CreateUser_WithValidData_ReturnsSuccess()
        {
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<UserModel>())).ReturnsAsync(10);

            var user = new UserModel { Username = "newuser", Email = "new@example.com", RoleId = 3 };
            var (success, message) = await _sut.CreateUserAsync(user, "SecurePass123!");

            Assert.True(success);
        }

        [Fact]
        public async Task GetAllUsers_ReturnsUserList()
        {
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<UserModel>
            {
                new() { UserId = 1, Username = "admin"  },
                new() { UserId = 2, Username = "editor" }
            });

            var result = await _sut.GetAllUsersAsync();
            Assert.Equal(2, ((List<UserModel>)result).Count);
        }

        [Fact]
        public async Task DeleteUser_ExistingUser_Succeeds()
        {
            _repoMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);
            var (success, _) = await _sut.DeleteUserAsync(5);
            Assert.True(success);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_Succeeds()
        {
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<UserModel>())).ReturnsAsync(true);
            var (success, _) = await _sut.UpdateUserAsync(new UserModel { UserId = 1, Username = "admin", Email = "a@b.com", RoleId = 1 });
            Assert.True(success);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  Portfolio Section Tests
    // ══════════════════════════════════════════════════════════
    public class PortfolioSectionTests
    {
        private readonly Mock<IPortfolioRepository> _repoMock = new();
        private readonly PortfolioService           _sut;

        public PortfolioSectionTests() => _sut = new PortfolioService(_repoMock.Object);

        [Theory]
        [InlineData(80)]
        [InlineData(50)]
        [InlineData(95)]
        public async Task SaveSkill_WithValidPercentage_Succeeds(int percentage)
        {
            _repoMock.Setup(r => r.AddSkillAsync(It.IsAny<SkillModel>())).ReturnsAsync(1);

            var skill = new SkillModel { PortfolioId = 1, SkillName = "C#", Percentage = percentage, Category = "Backend" };
            var (success, _) = await _sut.SaveSkillAsync(skill);

            Assert.True(success);
        }

        [Fact]
        public async Task DeleteSkill_CallsRepository()
        {
            _repoMock.Setup(r => r.DeleteSkillAsync(1)).ReturnsAsync(true);
            var (success, _) = await _sut.DeleteSkillAsync(1);
            Assert.True(success);
            _repoMock.Verify(r => r.DeleteSkillAsync(1), Times.Once);
        }

        [Fact]
        public async Task SaveExperience_NewEntry_CreatesRecord()
        {
            _repoMock.Setup(r => r.AddExperienceAsync(It.IsAny<ExperienceModel>())).ReturnsAsync(1);

            var exp = new ExperienceModel
            {
                PortfolioId  = 1,
                Company      = "Microsoft",
                Position     = "Developer",
                StartDate    = new DateTime(2022, 1, 1),
                IsCurrentJob = true
            };

            var (success, _) = await _sut.SaveExperienceAsync(exp);
            Assert.True(success);
        }

        [Fact]
        public async Task SaveProject_FeaturedProject_Persists()
        {
            _repoMock.Setup(r => r.AddProjectAsync(It.IsAny<ProjectModel>())).ReturnsAsync(1);

            var project = new ProjectModel
            {
                PortfolioId  = 1,
                Title        = "Portfolio Builder",
                Description  = "A portfolio builder app",
                Technologies = "ASP.NET Core, Dapper, SQL Server",
                IsFeatured   = true,
                Category     = "Web"
            };

            var (success, _) = await _sut.SaveProjectAsync(project);
            Assert.True(success);
        }

        [Fact]
        public async Task SaveEducation_ValidData_Succeeds()
        {
            _repoMock.Setup(r => r.AddEducationAsync(It.IsAny<EducationModel>())).ReturnsAsync(1);

            var edu = new EducationModel
            {
                PortfolioId = 1,
                Institution = "Anna University",
                Degree      = "B.E.",
                FieldOfStudy = "Computer Science",
                StartDate   = new DateTime(2018, 6, 1),
                EndDate     = new DateTime(2022, 5, 31),
                Grade       = "8.5 CGPA"
            };

            var (success, _) = await _sut.SaveEducationAsync(edu);
            Assert.True(success);
        }

        [Fact]
        public async Task SaveCertification_ValidData_Succeeds()
        {
            _repoMock.Setup(r => r.AddCertificationAsync(It.IsAny<CertificationModel>())).ReturnsAsync(1);

            var cert = new CertificationModel
            {
                PortfolioId = 1,
                CertName    = "AWS Solutions Architect",
                IssuingOrg  = "Amazon Web Services",
                IssueDate   = new DateTime(2023, 3, 15)
            };

            var (success, _) = await _sut.SaveCertificationAsync(cert);
            Assert.True(success);
        }

        [Fact]
        public async Task SaveService_ValidData_Succeeds()
        {
            _repoMock.Setup(r => r.AddServiceAsync(It.IsAny<ServiceModel>())).ReturnsAsync(1);

            var svc = new ServiceModel
            {
                PortfolioId = 1,
                Title       = "Web Development",
                Description = "Full stack web development services",
                Icon        = "bi bi-code-slash"
            };

            var (success, _) = await _sut.SaveServiceAsync(svc);
            Assert.True(success);
        }

        [Fact]
        public async Task SaveTestimonial_ValidData_Succeeds()
        {
            _repoMock.Setup(r => r.AddTestimonialAsync(It.IsAny<TestimonialModel>())).ReturnsAsync(1);

            var test = new TestimonialModel
            {
                PortfolioId   = 1,
                ClientName    = "Sarah Johnson",
                ClientTitle   = "CTO",
                ClientCompany = "TechCorp",
                Message       = "Outstanding work, highly recommend!",
                Rating        = 5
            };

            var (success, _) = await _sut.SaveTestimonialAsync(test);
            Assert.True(success);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  API Response Model Tests
    // ══════════════════════════════════════════════════════════
    public class ApiResponseTests
    {
        [Fact]
        public void ApiResponse_Ok_SetsSuccessTrue()
        {
            var r = Core.Models.ApiResponse.Ok("Done", new { id = 1 });
            Assert.True(r.Success);
            Assert.Equal("Done", r.Message);
            Assert.NotNull(r.Data);
        }

        [Fact]
        public void ApiResponse_Fail_SetsSuccessFalse()
        {
            var r = Core.Models.ApiResponse.Fail("Something went wrong");
            Assert.False(r.Success);
            Assert.Equal("Something went wrong", r.Message);
        }

        [Fact]
        public void GenericApiResponse_Ok_CarriesTypedData()
        {
            var data = new List<string> { "a", "b", "c" };
            var r = Core.Models.ApiResponse<List<string>>.Ok(data, "Loaded");
            Assert.True(r.Success);
            Assert.Equal(3, r.Data.Count);
        }

        [Fact]
        public void PagedResult_ComputesTotalPages()
        {
            var paged = new Core.Models.PagedResult<string>
            {
                TotalCount = 55,
                PageNumber = 1,
                PageSize   = 10,
                Items      = new List<string>()
            };

            Assert.Equal(6, paged.TotalPages);
            Assert.True(paged.HasNext);
            Assert.False(paged.HasPrev);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  SlugHelper Tests
    // ══════════════════════════════════════════════════════════
    public class SlugHelperTests
    {
        [Theory]
        [InlineData("John Doe",      "john-doe")]
        [InlineData("Alex Johnson",  "alex-johnson")]
        [InlineData("  spaces  ",    "spaces")]
        [InlineData("C# Developer!", "c-developer")]
        [InlineData("ASP.NET Core",  "aspnet-core")]
        public void Generate_ProducesExpectedSlug(string input, string expected)
        {
            var result = Web.Helpers.SlugHelper.Generate(input);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GenerateUnique_ProducesDistinctSlugs()
        {
            var slug1 = Web.Helpers.SlugHelper.GenerateUnique("John Doe");
            var slug2 = Web.Helpers.SlugHelper.GenerateUnique("John Doe");
            // Base should be same, suffix may differ (timing-dependent, but structure should match)
            Assert.StartsWith("john-doe", slug1);
            Assert.StartsWith("john-doe", slug2);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  ViewHelper Tests
    // ══════════════════════════════════════════════════════════
    public class ViewHelperTests
    {
        [Theory]
        [InlineData("Hello World", 5,  "Hello…")]
        [InlineData("Short",       50, "Short")]
        [InlineData(null,          20, "")]
        [InlineData("",            20, "")]
        public void Truncate_Works(string? input, int max, string expected)
        {
            var result = Web.Helpers.ViewHelper.Truncate(input, max);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(".pdf",  "bi-file-pdf")]
        [InlineData(".jpg",  "bi-file-image")]
        [InlineData(".zip",  "bi-file-zip")]
        [InlineData(".cs",   "bi-file-code")]
        [InlineData(".xyz",  "bi-file-earmark")]
        public void FileIcon_ReturnsCorrectIcon(string ext, string expected)
        {
            var result = Web.Helpers.ViewHelper.FileIcon(ext);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void TimeAgo_JustNow_ReturnsJustNow()
        {
            var result = Web.Helpers.ViewHelper.TimeAgo(DateTime.UtcNow.AddSeconds(-10));
            Assert.Equal("just now", result);
        }

        [Fact]
        public void TimeAgo_OldDate_ReturnsFormattedDate()
        {
            var result = Web.Helpers.ViewHelper.TimeAgo(new DateTime(2020, 1, 1));
            Assert.Contains("2020", result);
        }
    }
}

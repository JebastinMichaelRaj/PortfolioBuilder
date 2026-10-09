using System;
using Xunit;
using Moq;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Interfaces;
using PortfolioBuilder.Security.Encryption;
using PortfolioBuilder.Services.Implementation;

namespace PortfolioBuilder.Tests
{
    // ══════════════════════════════════════════════════════════
    //  EncryptionService Tests
    // ══════════════════════════════════════════════════════════
    public class EncryptionServiceTests
    {
        private readonly EncryptionService _sut = new();

        [Fact]
        public void Encrypt_ThenDecrypt_ReturnsOriginalString()
        {
            const string plain = "Hello, Portfolio Builder!";
            var encrypted = _sut.Encrypt(plain);
            var decrypted = _sut.Decrypt(encrypted);
            Assert.Equal(plain, decrypted);
        }

        [Fact]
        public void Encrypt_ProducesDifferentOutputThanInput()
        {
            const string plain = "test1234";
            Assert.NotEqual(plain, _sut.Encrypt(plain));
        }

        [Fact]
        public void HashPassword_WithVerify_SucceedsWithCorrectPassword()
        {
            const string password = "Admin@123";
            var hash = _sut.HashPassword(password, out var salt);
            Assert.True(_sut.VerifyPassword(password, hash, salt));
        }

        [Fact]
        public void HashPassword_WithVerify_FailsWithWrongPassword()
        {
            const string password = "Admin@123";
            var hash = _sut.HashPassword(password, out var salt);
            Assert.False(_sut.VerifyPassword("WrongPassword", hash, salt));
        }

        [Fact]
        public void GenerateSalt_ProducesUniqueValues()
        {
            var salt1 = _sut.GenerateSalt();
            var salt2 = _sut.GenerateSalt();
            Assert.NotEqual(salt1, salt2);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void Encrypt_NullOrEmpty_ReturnsInput(string input)
        {
            Assert.Equal(input, _sut.Encrypt(input));
        }
    }

    // ══════════════════════════════════════════════════════════
    //  AuthService Tests
    // ══════════════════════════════════════════════════════════
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock = new();
        private readonly EncryptionService     _encryption   = new();
        private readonly AuthService           _sut;

        public AuthServiceTests()
        {
            _sut = new AuthService(_userRepoMock.Object, _encryption);
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithValidCredentials_ReturnsSuccess()
        {
            const string password = "Admin@123";
            var hash = _encryption.HashPassword(password, out var salt);

            var user = new UserModel
            {
                UserId       = 1,
                Username     = "testuser",
                Email        = "test@example.com",
                PasswordHash = hash,
                PasswordSalt = salt,
                RoleId       = 1,
                RoleName     = "SuperAdmin",
                IsActive     = true
            };

            _userRepoMock.Setup(r => r.GetByUsernameAsync("testuser"))
                         .ReturnsAsync(user);
            _userRepoMock.Setup(r => r.UpdateLastLoginAsync(1))
                         .ReturnsAsync(true);

            var (success, message, returnedUser) = await _sut.LoginAsync("testuser", password);

            Assert.True(success);
            Assert.NotNull(returnedUser);
            Assert.Equal("testuser", returnedUser.Username);
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithWrongPassword_ReturnsFailure()
        {
            var hash = _encryption.HashPassword("correct", out var salt);

            _userRepoMock.Setup(r => r.GetByUsernameAsync("testuser"))
                         .ReturnsAsync(new UserModel
                         {
                             UserId = 1, Username = "testuser",
                             PasswordHash = hash, PasswordSalt = salt,
                             IsActive = true
                         });

            var (success, message, _) = await _sut.LoginAsync("testuser", "wrong");

            Assert.False(success);
            Assert.Contains("Invalid", message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithInactiveUser_ReturnsFailure()
        {
            _userRepoMock.Setup(r => r.GetByUsernameAsync("inactive"))
                         .ReturnsAsync(new UserModel { UserId = 2, Username = "inactive", IsActive = false });

            var (success, message, _) = await _sut.LoginAsync("inactive", "any");

            Assert.False(success);
            Assert.Contains("deactivated", message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async System.Threading.Tasks.Task Login_WithUnknownUser_ReturnsFailure()
        {
            _userRepoMock.Setup(r => r.GetByUsernameAsync(It.IsAny<string>()))
                         .ReturnsAsync((UserModel)null);

            var (success, _, _) = await _sut.LoginAsync("nobody", "pass");
            Assert.False(success);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  PortfolioService Tests
    // ══════════════════════════════════════════════════════════
    public class PortfolioServiceTests
    {
        private readonly Mock<IPortfolioRepository> _repoMock = new();
        private readonly PortfolioService           _sut;

        public PortfolioServiceTests()
        {
            _sut = new PortfolioService(_repoMock.Object);
        }

        [Fact]
        public async System.Threading.Tasks.Task SavePortfolio_NewPortfolio_CreatesAndReturnsId()
        {
            _repoMock.Setup(r => r.CreateAsync(It.IsAny<PortfolioModel>()))
                     .ReturnsAsync(42);

            var model = new PortfolioModel { PortfolioId = 0, UserId = 1, FullName = "Test User" };
            var (success, message, id) = await _sut.SavePortfolioAsync(model);

            Assert.True(success);
            Assert.Equal(42, id);
        }

        [Fact]
        public async System.Threading.Tasks.Task SavePortfolio_ExistingPortfolio_UpdatesSuccessfully()
        {
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<PortfolioModel>()))
                     .ReturnsAsync(true);

            var model = new PortfolioModel { PortfolioId = 5, UserId = 1, FullName = "Test User" };
            var (success, _, id) = await _sut.SavePortfolioAsync(model);

            Assert.True(success);
            Assert.Equal(5, id);
        }

        [Fact]
        public async System.Threading.Tasks.Task GenerateSlug_ProducesLowerCaseHyphenated()
        {
            var slug = await _sut.GenerateSlugAsync("John Doe");
            Assert.StartsWith("john-doe", slug);
        }

        [Fact]
        public async System.Threading.Tasks.Task PublishPortfolio_CallsRepository()
        {
            _repoMock.Setup(r => r.PublishAsync(1, true)).ReturnsAsync(true);
            var (success, _) = await _sut.PublishPortfolioAsync(1, true);
            Assert.True(success);
            _repoMock.Verify(r => r.PublishAsync(1, true), Times.Once);
        }
    }

    // ══════════════════════════════════════════════════════════
    //  SecurityHelper Tests
    // ══════════════════════════════════════════════════════════
    public class SecurityHelperTests
    {
        [Theory]
        [InlineData("Hello World",  "hello-world")]
        [InlineData("Alex Johnson", "alex-johnson")]
        [InlineData("  spaces  ",   "spaces")]
        [InlineData("C# Developer","c-developer")]
        public void ToSlug_ProducesExpectedOutput(string input, string expected)
        {
            var result = PortfolioBuilder.Security.Helpers.SecurityHelper.ToSlug(input);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void GenerateSecureToken_ProducesUniqueTokens()
        {
            var t1 = PortfolioBuilder.Security.Helpers.SecurityHelper.GenerateSecureToken();
            var t2 = PortfolioBuilder.Security.Helpers.SecurityHelper.GenerateSecureToken();
            Assert.NotEqual(t1, t2);
        }

        [Fact]
        public void SecureEquals_SameStrings_ReturnsTrue()
        {
            Assert.True(PortfolioBuilder.Security.Helpers.SecurityHelper.SecureEquals("abc", "abc"));
        }

        [Fact]
        public void SecureEquals_DifferentStrings_ReturnsFalse()
        {
            Assert.False(PortfolioBuilder.Security.Helpers.SecurityHelper.SecureEquals("abc", "xyz"));
        }

        [Fact]
        public void IsAllowedExtension_ValidExtension_ReturnsTrue()
        {
            Assert.True(PortfolioBuilder.Security.Helpers.SecurityHelper.IsAllowedExtension("photo.jpg", "jpg", "png", "webp"));
        }

        [Fact]
        public void IsAllowedExtension_InvalidExtension_ReturnsFalse()
        {
            Assert.False(PortfolioBuilder.Security.Helpers.SecurityHelper.IsAllowedExtension("virus.exe", "jpg", "png", "webp"));
        }
    }
}

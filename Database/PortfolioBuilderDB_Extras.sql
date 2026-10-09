-- =============================================
-- Portfolio Builder — Additional SQL Objects
-- Run AFTER PortfolioBuilderDB.sql
-- =============================================

USE PortfolioBuilderDB;
GO

-- ── Indexes for performance ──
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Portfolios_UserId')
    CREATE INDEX IX_Portfolios_UserId  ON Portfolios(UserId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Portfolios_SlugUrl')
    CREATE UNIQUE INDEX IX_Portfolios_SlugUrl ON Portfolios(SlugUrl) WHERE SlugUrl IS NOT NULL;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Users_Email')
    CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Skills_PortfolioId')
    CREATE INDEX IX_Skills_PortfolioId ON Skills(PortfolioId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Projects_PortfolioId')
    CREATE INDEX IX_Projects_PortfolioId ON Projects(PortfolioId);
GO

-- ── sp_GetPortfolioStats ──
CREATE OR ALTER PROCEDURE sp_GetPortfolioStats
    @UserId INT
AS
BEGIN
    SELECT
        (SELECT COUNT(*) FROM Portfolios WHERE UserId = @UserId) AS TotalPortfolios,
        (SELECT COUNT(*) FROM Portfolios WHERE UserId = @UserId AND IsPublished = 1) AS PublishedCount,
        (SELECT COUNT(*) FROM Skills s INNER JOIN Portfolios p ON s.PortfolioId = p.PortfolioId WHERE p.UserId = @UserId) AS SkillCount,
        (SELECT COUNT(*) FROM Projects pj INNER JOIN Portfolios p ON pj.PortfolioId = p.PortfolioId WHERE p.UserId = @UserId) AS ProjectCount,
        (SELECT COUNT(*) FROM Experiences e INNER JOIN Portfolios p ON e.PortfolioId = p.PortfolioId WHERE p.UserId = @UserId) AS ExperienceCount;
END
GO

-- ── sp_GetAllUsers (with role names) ──
CREATE OR ALTER PROCEDURE sp_GetAllUsers
AS
BEGIN
    SELECT u.*, r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleId = r.RoleId
    ORDER BY u.CreatedAt DESC;
END
GO

-- ── sp_UpdateUserPassword ──
CREATE OR ALTER PROCEDURE sp_UpdateUserPassword
    @UserId   INT,
    @NewHash  NVARCHAR(1000),
    @NewSalt  NVARCHAR(500)
AS
BEGIN
    UPDATE Users
    SET PasswordHash = @NewHash,
        PasswordSalt = @NewSalt,
        UpdatedAt    = GETDATE()
    WHERE UserId = @UserId;
END
GO

-- ── sp_PublishPortfolio ──
CREATE OR ALTER PROCEDURE sp_PublishPortfolio
    @PortfolioId INT,
    @Publish     BIT
AS
BEGIN
    UPDATE Portfolios
    SET IsPublished = @Publish,
        UpdatedAt   = GETDATE()
    WHERE PortfolioId = @PortfolioId;

    SELECT PortfolioId, IsPublished, SlugUrl FROM Portfolios WHERE PortfolioId = @PortfolioId;
END
GO

-- ── sp_SearchPortfolios (for admin) ──
CREATE OR ALTER PROCEDURE sp_SearchPortfolios
    @SearchTerm NVARCHAR(200) = NULL,
    @Page       INT = 1,
    @PageSize   INT = 20
AS
BEGIN
    DECLARE @Offset INT = (@Page - 1) * @PageSize;

    SELECT p.*, u.Username, u.Email AS UserEmail,
           ROW_NUMBER() OVER(ORDER BY p.CreatedAt DESC) AS RowNum,
           COUNT(*) OVER() AS TotalCount
    FROM Portfolios p
    INNER JOIN Users u ON p.UserId = u.UserId
    WHERE @SearchTerm IS NULL
       OR p.FullName LIKE '%' + @SearchTerm + '%'
       OR p.Title    LIKE '%' + @SearchTerm + '%'
       OR u.Username LIKE '%' + @SearchTerm + '%'
    ORDER BY p.CreatedAt DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO

-- ── sp_GetDashboardCounts (for SuperAdmin) ──
CREATE OR ALTER PROCEDURE sp_GetDashboardCounts
AS
BEGIN
    SELECT
        (SELECT COUNT(*) FROM Users WHERE IsActive = 1)                    AS ActiveUsers,
        (SELECT COUNT(*) FROM Roles WHERE IsActive = 1)                    AS TotalRoles,
        (SELECT COUNT(*) FROM Portfolios)                                  AS TotalPortfolios,
        (SELECT COUNT(*) FROM Portfolios WHERE IsPublished = 1)            AS LivePortfolios,
        (SELECT COUNT(*) FROM Menus WHERE IsActive = 1)                    AS TotalMenus,
        (SELECT COUNT(*) FROM Projects)                                    AS TotalProjects;
END
GO

-- ── View: vw_PortfolioSummary ──
CREATE OR ALTER VIEW vw_PortfolioSummary AS
SELECT
    p.PortfolioId, p.FullName, p.Title, p.IsPublished, p.SlugUrl,
    p.CreatedAt, p.UpdatedAt,
    u.Username, u.Email AS UserEmail, r.RoleName,
    (SELECT COUNT(*) FROM Skills    WHERE PortfolioId = p.PortfolioId) AS SkillCount,
    (SELECT COUNT(*) FROM Projects  WHERE PortfolioId = p.PortfolioId) AS ProjectCount,
    (SELECT COUNT(*) FROM Experiences WHERE PortfolioId = p.PortfolioId) AS ExpCount
FROM Portfolios p
INNER JOIN Users u ON p.UserId = u.UserId
INNER JOIN Roles r ON u.RoleId = r.RoleId;
GO

PRINT 'Additional SQL objects created successfully.';
GO

-- =============================================
-- Portfolio Builder - SQL Server Database Script
-- =============================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'PortfolioBuilderDB')
    CREATE DATABASE PortfolioBuilderDB;
GO

USE PortfolioBuilderDB;
GO

-- =============================================
-- MASTER TABLES
-- =============================================

-- Roles Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
CREATE TABLE Roles (
    RoleId      INT IDENTITY(1,1) PRIMARY KEY,
    RoleName    NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    IsActive    BIT NOT NULL DEFAULT 1,
    CreatedAt   DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt   DATETIME2
);
GO

-- Menus Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Menus')
CREATE TABLE Menus (
    MenuId       INT IDENTITY(1,1) PRIMARY KEY,
    MenuName     NVARCHAR(100) NOT NULL,
    MenuUrl      NVARCHAR(300),
    Icon         NVARCHAR(100),
    ParentMenuId INT NULL REFERENCES Menus(MenuId),
    SortOrder    INT NOT NULL DEFAULT 0,
    IsActive     BIT NOT NULL DEFAULT 1,
    CreatedAt    DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
CREATE TABLE Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(100) NOT NULL UNIQUE,
    Email         NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(1000) NOT NULL,
    PasswordSalt  NVARCHAR(500) NOT NULL,
    RoleId        INT NOT NULL REFERENCES Roles(RoleId),
    IsActive      BIT NOT NULL DEFAULT 1,
    CreatedAt     DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt     DATETIME2,
    CreatedBy     NVARCHAR(100),
    LastLoginAt   DATETIME2
);
GO

-- Permissions Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Permissions')
CREATE TABLE Permissions (
    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId       INT NOT NULL REFERENCES Roles(RoleId),
    MenuId       INT NOT NULL REFERENCES Menus(MenuId),
    CanView      BIT NOT NULL DEFAULT 0,
    CanCreate    BIT NOT NULL DEFAULT 0,
    CanEdit      BIT NOT NULL DEFAULT 0,
    CanDelete    BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_RoleMenu UNIQUE(RoleId, MenuId)
);
GO

-- =============================================
-- PORTFOLIO TABLES
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Portfolios')
CREATE TABLE Portfolios (
    PortfolioId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId           INT NOT NULL REFERENCES Users(UserId),
    FullName         NVARCHAR(200) NOT NULL,
    Title            NVARCHAR(200),
    TagLine          NVARCHAR(500),
    Email            NVARCHAR(200),
    Phone            NVARCHAR(50),
    Location         NVARCHAR(300),
    Website          NVARCHAR(500),
    LinkedInUrl      NVARCHAR(500),
    GitHubUrl        NVARCHAR(500),
    TwitterUrl       NVARCHAR(500),
    AboutMe          NVARCHAR(MAX),
    ProfileImagePath NVARCHAR(500),
    ThemeColor       NVARCHAR(50) DEFAULT '#6C63FF',
    FontFamily       NVARCHAR(100) DEFAULT 'Poppins',
    TemplateName     NVARCHAR(100) DEFAULT 'Modern',
    IsPublished      BIT NOT NULL DEFAULT 0,
    SlugUrl          NVARCHAR(300) UNIQUE,
    CreatedAt        DATETIME2 NOT NULL DEFAULT GETDATE(),
    UpdatedAt        DATETIME2
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Skills')
CREATE TABLE Skills (
    SkillId      INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId  INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    SkillName    NVARCHAR(100) NOT NULL,
    Percentage   INT NOT NULL DEFAULT 0 CHECK (Percentage BETWEEN 0 AND 100),
    Category     NVARCHAR(100),
    SortOrder    INT DEFAULT 0
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Experiences')
CREATE TABLE Experiences (
    ExperienceId INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId  INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    Company      NVARCHAR(200) NOT NULL,
    Position     NVARCHAR(200) NOT NULL,
    Location     NVARCHAR(300),
    StartDate    DATE NOT NULL,
    EndDate      DATE,
    IsCurrentJob BIT NOT NULL DEFAULT 0,
    Description  NVARCHAR(MAX),
    Technologies NVARCHAR(500)
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Educations')
CREATE TABLE Educations (
    EducationId          INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId          INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    Institution          NVARCHAR(300) NOT NULL,
    Degree               NVARCHAR(200) NOT NULL,
    FieldOfStudy         NVARCHAR(200),
    StartDate            DATE NOT NULL,
    EndDate              DATE,
    IsCurrentlyStudying  BIT NOT NULL DEFAULT 0,
    Grade                NVARCHAR(50),
    Description          NVARCHAR(MAX)
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
CREATE TABLE Projects (
    ProjectId   INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    Title       NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Technologies NVARCHAR(500),
    LiveUrl     NVARCHAR(500),
    GitHubUrl   NVARCHAR(500),
    ImagePath   NVARCHAR(500),
    Category    NVARCHAR(100),
    IsFeatured  BIT NOT NULL DEFAULT 0,
    SortOrder   INT DEFAULT 0
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Certifications')
CREATE TABLE Certifications (
    CertificationId INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId     INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    CertName        NVARCHAR(300) NOT NULL,
    IssuingOrg      NVARCHAR(200),
    IssueDate       DATE NOT NULL,
    ExpiryDate      DATE,
    CredentialId    NVARCHAR(200),
    CertUrl         NVARCHAR(500),
    ImagePath       NVARCHAR(500)
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Services')
CREATE TABLE Services (
    ServiceId   INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    Title       NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Icon        NVARCHAR(100),
    SortOrder   INT DEFAULT 0
);
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Testimonials')
CREATE TABLE Testimonials (
    TestimonialId INT IDENTITY(1,1) PRIMARY KEY,
    PortfolioId   INT NOT NULL REFERENCES Portfolios(PortfolioId) ON DELETE CASCADE,
    ClientName    NVARCHAR(200) NOT NULL,
    ClientTitle   NVARCHAR(200),
    ClientCompany NVARCHAR(200),
    Message       NVARCHAR(MAX),
    Rating        INT DEFAULT 5 CHECK (Rating BETWEEN 1 AND 5),
    ImagePath     NVARCHAR(500)
);
GO

-- =============================================
-- SEED DATA
-- =============================================

-- Seed Roles
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'SuperAdmin')
BEGIN
    INSERT INTO Roles (RoleName, Description) VALUES
    ('SuperAdmin', 'Full system access'),
    ('Admin',      'Administrative access'),
    ('User',       'Standard user access');
END
GO

-- Seed Menus
IF NOT EXISTS (SELECT 1 FROM Menus WHERE MenuName = 'Dashboard')
BEGIN
    INSERT INTO Menus (MenuName, MenuUrl, Icon, ParentMenuId, SortOrder) VALUES
    ('Dashboard',    '/Home/Dashboard',          'bi-speedometer2',    NULL, 1),
    ('Master',       '#',                         'bi-grid-3x3-gap',   NULL, 2),
    ('Roles',        '/Master/Roles',             'bi-shield-lock',     2,   1),
    ('Menus',        '/Master/Menus',             'bi-list-ul',         2,   2),
    ('Users',        '/Master/Users',             'bi-people',          2,   3),
    ('Permissions',  '/Master/Permissions',       'bi-key',             2,   4),
    ('Portfolio',    '/Portfolio/Builder',         'bi-person-vcard',   NULL, 3),
    ('My Portfolio', '/Portfolio/MyPortfolio',    'bi-briefcase',       NULL, 4),
    ('Preview',      '/Portfolio/Preview',        'bi-eye',             NULL, 5);
END
GO

-- Seed default SuperAdmin user (Password: Admin@123)
-- Hash is computed at application startup via EncryptionService
IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'superadmin')
BEGIN
    INSERT INTO Users (Username, Email, PasswordHash, PasswordSalt, RoleId, IsActive, CreatedBy)
    VALUES ('superadmin', 'admin@portfoliobuilder.com',
            'PLACEHOLDER_HASH', 'PLACEHOLDER_SALT', 1, 1, 'System');
END
GO

-- Seed full permissions for SuperAdmin on all menus
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE RoleId = 1)
BEGIN
    INSERT INTO Permissions (RoleId, MenuId, CanView, CanCreate, CanEdit, CanDelete)
    SELECT 1, MenuId, 1, 1, 1, 1 FROM Menus;
END
GO

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- Get User by Username
CREATE OR ALTER PROCEDURE sp_GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SELECT u.*, r.RoleName
    FROM Users u
    INNER JOIN Roles r ON u.RoleId = r.RoleId
    WHERE u.Username = @Username AND u.IsActive = 1;
END
GO

-- Get Permissions by Role
CREATE OR ALTER PROCEDURE sp_GetPermissionsByRole
    @RoleId INT
AS
BEGIN
    SELECT p.*, m.MenuName, m.MenuUrl, r.RoleName
    FROM Permissions p
    INNER JOIN Menus m ON p.MenuId = m.MenuId
    INNER JOIN Roles r ON p.RoleId = r.RoleId
    WHERE p.RoleId = @RoleId AND m.IsActive = 1;
END
GO

-- Get full portfolio with all related data
CREATE OR ALTER PROCEDURE sp_GetPortfolioByUserId
    @UserId INT
AS
BEGIN
    SELECT * FROM Portfolios WHERE UserId = @UserId;
    
    SELECT s.* FROM Skills s
    INNER JOIN Portfolios p ON s.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY s.SortOrder;

    SELECT e.* FROM Experiences e
    INNER JOIN Portfolios p ON e.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY e.StartDate DESC;

    SELECT ed.* FROM Educations ed
    INNER JOIN Portfolios p ON ed.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY ed.StartDate DESC;

    SELECT proj.* FROM Projects proj
    INNER JOIN Portfolios p ON proj.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY proj.SortOrder;

    SELECT cert.* FROM Certifications cert
    INNER JOIN Portfolios p ON cert.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY cert.IssueDate DESC;

    SELECT svc.* FROM Services svc
    INNER JOIN Portfolios p ON svc.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId ORDER BY svc.SortOrder;

    SELECT t.* FROM Testimonials t
    INNER JOIN Portfolios p ON t.PortfolioId = p.PortfolioId
    WHERE p.UserId = @UserId;
END
GO

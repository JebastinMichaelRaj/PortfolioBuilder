# 🗂️ Portfolio Builder

> A full-featured **ASP.NET Core 8** portfolio/resume builder with role-based access control, AES-256 security, Dapper ORM, SQL Server, SweetAlert2, and one-click ZIP download.

---

## 🏗️ Architecture & Project Structure

```
PortfolioBuilder/
│
├── PortfolioBuilder.Core/              ← Domain Models (POCOs)
│   └── Models/
│       ├── UserModel.cs                ← User, Role, Menu, Permission models
│       └── PortfolioModel.cs           ← Portfolio + all section models
│
├── PortfolioBuilder.Security/          ← AES-256 Encryption / Password Hashing
│   └── Encryption/
│       └── EncryptionService.cs        ← IEncryptionService + AES-CBC impl
│
├── PortfolioBuilder.Infrastructure/    ← Data Access (Dapper, NO EF)
│   ├── Data/
│   │   └── SqlConnectionFactory.cs     ← IDbConnectionFactory
│   ├── Interfaces/
│   │   └── IRepositories.cs            ← All repository contracts
│   └── Repositories/
│       ├── UserRepository.cs           ← User, Role, Menu, Permission repos
│       └── PortfolioRepository.cs      ← Portfolio + all sections repo
│
├── PortfolioBuilder.Services/          ← Business Logic Layer
│   ├── Interfaces/
│   │   └── IServices.cs                ← All service contracts
│   └── Implementation/
│       ├── Services.cs                 ← Auth, User, Role, Menu, Permission, Portfolio
│       └── PortfolioExportService.cs   ← ZIP export with HTML/CSS/JS generation
│
├── PortfolioBuilder.Web/               ← ASP.NET Core MVC
│   ├── Controllers/
│   │   ├── Controllers.cs              ← Base, Account, Home, Portfolio
│   │   └── MasterController.cs         ← Roles, Menus, Users, Permissions
│   ├── Filters/
│   │   └── AuthorizeSessionAttribute   ← Session-based auth filter
│   ├── ViewModels/
│   │   └── ViewModels.cs               ← Login, Register, Dashboard VMs
│   ├── Views/
│   │   ├── Shared/_Layout.cshtml       ← Master layout with sidebar
│   │   ├── Account/Login.cshtml        ← Beautiful login page
│   │   ├── Account/Register.cshtml     ← Registration
│   │   ├── Home/Dashboard.cshtml       ← Dashboard with stats
│   │   ├── Master/
│   │   │   ├── Roles.cshtml
│   │   │   ├── Menus.cshtml
│   │   │   ├── Users.cshtml
│   │   │   └── Permissions.cshtml
│   │   └── Portfolio/
│   │       ├── Builder.cshtml          ← Multi-tab portfolio builder
│   │       └── Preview.cshtml          ← Full live preview
│   ├── wwwroot/
│   │   ├── uploads/profiles/           ← Profile image uploads
│   │   ├── css/, js/                   ← Static assets
│   └── Program.cs                      ← DI + routing + startup seed
│
└── Database/
    └── PortfolioBuilderDB.sql          ← Complete SQL Server script
```

---

## ⚙️ Setup Instructions

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server 2019+ (or SQL Server Express / LocalDB)
- Visual Studio 2022 or VS Code

### 2. Database Setup
```sql
-- Run the full script in SQL Server Management Studio
-- File: Database/PortfolioBuilderDB.sql
```

### 3. Update Connection String
Edit `PortfolioBuilder.Web/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioBuilderDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 4. Run the Application
```bash
cd PortfolioBuilder.Web
dotnet run
```

### 5. Default Login
| Field    | Value          |
|----------|---------------|
| Username | `superadmin`  |
| Password | `Admin@123`   |

---

## 🌟 Features

### Portfolio Builder
- ✅ Multi-tab builder: Basic Info, Skills, Experience, Education, Projects, Certifications, Services, Testimonials, Theme, Publish
- ✅ Live preview with animated portfolio page
- ✅ Profile image upload (JPG/PNG/WebP, max 5MB)
- ✅ Theme color picker + font selector
- ✅ One-click **Download as ZIP** — contains `index.html`, `assets/css/style.css`, `assets/js/main.js`, `vendor/`, `images/`, `README.md`
- ✅ Publish / Unpublish with public shareable URL

### Master Management
- ✅ **Roles** — Create, edit, delete roles
- ✅ **Menus** — Dynamic menu management with parent/child hierarchy
- ✅ **Users** — Full CRUD with role assignment
- ✅ **Permissions** — Fine-grained: View, Create, Edit, Delete per role per menu

### Security
- ✅ **AES-256-CBC** encryption for sensitive data
- ✅ **SHA-512 + random salt** password hashing
- ✅ Session-based authentication with `[AuthorizeSession]` filter
- ✅ HttpOnly, Secure, SameSite=Strict cookies
- ✅ Input validation and parameterized queries (no SQL injection)

### Tech Stack
| Layer       | Technology                          |
|-------------|-------------------------------------|
| Backend     | ASP.NET Core 8 MVC                  |
| ORM         | **Dapper** (NO Entity Framework)    |
| Database    | SQL Server                          |
| Security    | AES-256, SHA-512, System.Security   |
| Frontend    | HTML5, CSS3, JavaScript, jQuery     |
| UI Library  | Bootstrap 5.3, Bootstrap Icons      |
| Alerts      | **SweetAlert2**                     |
| AJAX        | jQuery AJAX                         |
| Fonts       | Google Fonts (dynamic)              |
| Export      | System.IO.Compression (ZIP)         |

---

## 📁 Downloaded Portfolio ZIP Structure

When a user clicks **Download ZIP**, they receive:

```
portfolio_123.zip
├── index.html              ← Complete single-page portfolio
├── assets/
│   ├── css/
│   │   └── style.css       ← Themed CSS with CSS variables
│   └── js/
│       └── main.js         ← Animations, typed text, scroll effects
├── vendor/
│   └── README.txt          ← CDN bootstrap download instructions
├── images/
│   └── .gitkeep            ← Place your images here
└── README.md               ← Deployment guide
```

---

## 🔐 Role-Based Access Control

```
SuperAdmin → Full access to all features
Admin      → Access to user management, portfolios
User       → Only portfolio builder access
```

Permissions are stored per Role + Menu combination with 4 flags:
`CanView`, `CanCreate`, `CanEdit`, `CanDelete`

---

## 🚀 Deployment

```bash
# Publish
dotnet publish -c Release -o ./publish

# Or with Docker (add Dockerfile)
docker build -t portfolio-builder .
docker run -p 80:8080 portfolio-builder
```

---

## 📌 Notes

- No Entity Framework — all data access via **Dapper** with raw SQL and stored procedures
- All passwords hashed with SHA-512 + random 32-byte salt
- AES-256-CBC encryption available for any sensitive data field
- AJAX throughout with SweetAlert2 for all notifications
- Portfolio preview is fully standalone (no server dependency)

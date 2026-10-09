# 🛠️ Portfolio Builder — Complete Setup Guide

## ── Step 1: Prerequisites ──────────────────────────────

| Tool | Version | Download |
|------|---------|----------|
| .NET SDK | **8.0+** | https://dotnet.microsoft.com/download |
| SQL Server | 2019+ / Express / LocalDB | https://www.microsoft.com/sql-server |
| SQL Server Management Studio | Any | https://aka.ms/ssms |
| Visual Studio / VS Code | 2022 / Latest | https://visualstudio.microsoft.com |

---

## ── Step 2: Database Setup ─────────────────────────────

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Open `Database/PortfolioBuilderDB.sql` and execute **F5**
4. Open `Database/PortfolioBuilderDB_Extras.sql` and execute **F5**
5. Verify `PortfolioBuilderDB` database and all tables are created

---

## ── Step 3: Configure Connection String ────────────────

Edit `PortfolioBuilder.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PortfolioBuilderDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Common server names:**
- LocalDB: `(localdb)\\MSSQLLocalDB`
- SQL Express: `.\SQLEXPRESS`
- Full SQL Server: `localhost` or `SERVER_NAME`

---

## ── Step 4: Open Solution ──────────────────────────────

```
File → Open → Solution → PortfolioBuilder.sln
```

Or from terminal:
```bash
cd PortfolioBuilder
code .         # VS Code
# or
start PortfolioBuilder.sln  # Visual Studio
```

---

## ── Step 5: Restore & Run ──────────────────────────────

```bash
cd PortfolioBuilder.Web
dotnet restore
dotnet run
```

Or in Visual Studio: **Press F5**

The app starts at: `https://localhost:7xxx`

---

## ── Step 6: First Login ─────────────────────────────────

| Field    | Value         |
|----------|--------------|
| URL      | `/Account/Login` |
| Username | `superadmin` |
| Password | `Admin@123`  |

> ⚠️ **Change this password immediately** after first login via Profile → Change Password.

---

## ── Step 7: Build Your First Portfolio ─────────────────

1. Login → Dashboard
2. Click **"Build Portfolio"** or sidebar **Portfolio Builder**
3. Fill in **Basic Info** tab → Save
4. Add **Skills**, **Experience**, **Education**, **Projects**
5. Go to **Theme** tab → pick your color
6. Go to **Publish** tab → click **Publish Now**
7. Click **Download ZIP** to get your offline portfolio

---

## ── Project Structure Quick Reference ─────────────────

```
PortfolioBuilder.Core/          Core domain models & enums (no dependencies)
PortfolioBuilder.Security/      AES-256 encryption + password hashing
PortfolioBuilder.Infrastructure/ Dapper repositories + SQL connection factory
PortfolioBuilder.Services/      Business logic services + ZIP export
PortfolioBuilder.Web/
  ├── Controllers/
  │   ├── Controllers.cs         BaseController, Account, Home, Portfolio
  │   └── MasterController.cs   Roles, Menus, Users, Permissions
  ├── Filters/
  │   └── AuthorizeSessionAttribute
  ├── ViewModels/                All MVC ViewModels
  ├── Views/
  │   ├── Account/               Login, Register, Profile
  │   ├── Home/                  Dashboard, Error
  │   ├── Master/                Roles, Menus, Users, Permissions
  │   ├── Portfolio/             Builder, Preview, PublicPortfolio
  │   └── Shared/                _Layout.cshtml
  └── wwwroot/
      ├── css/                   site.css, portfolio-public.css
      ├── js/                    portfolio.js
      └── uploads/profiles/      User uploaded profile photos
Database/
  ├── PortfolioBuilderDB.sql      Main schema + seed data
  └── PortfolioBuilderDB_Extras.sql  Indexes, extra procs, views
```

---

## ── Security Notes ──────────────────────────────────────

- Passwords: **SHA-512 + random 32-byte salt** (PBKDF2-equivalent strength)
- Sessions: **HttpOnly + Secure + SameSite=Strict** cookies
- Data at rest: **AES-256-CBC** via `EncryptionService`
- SQL: **Dapper parameterized queries** — no string concatenation
- File uploads: Extension whitelist + 5MB size limit
- Session expiry: 8 hours (configurable)

---

## ── Tech Stack ──────────────────────────────────────────

| Layer | Technology |
|-------|-----------|
| Backend Framework | ASP.NET Core 8 MVC |
| ORM | **Dapper** (zero Entity Framework) |
| Database | Microsoft SQL Server |
| Security | AES-256, SHA-512, System.Security.Cryptography |
| Frontend | HTML5, CSS3, Vanilla JS + jQuery |
| CSS Framework | Bootstrap 5.3 |
| Icons | Bootstrap Icons 1.11 |
| Alerts / Dialogs | **SweetAlert2** |
| AJAX | jQuery AJAX |
| Fonts | Google Fonts |
| Export | System.IO.Compression (ZIP) |

---

## ── Role & Permission System ────────────────────────────

Three built-in roles:

| Role | Access Level |
|------|-------------|
| `SuperAdmin` | Full access to everything |
| `Admin` | User management + portfolios |
| `User` | Portfolio builder only |

Permissions are **per Role × Menu** with 4 flags:
`CanView` · `CanCreate` · `CanEdit` · `CanDelete`

Configure at: **Master → Permissions**

---

## ── Downloaded ZIP Contents ────────────────────────────

When you click **Download ZIP**, you receive a complete static website:

```
portfolio_123.zip
├── index.html          Complete portfolio (open in any browser)
├── assets/
│   ├── css/style.css   Themed CSS with your chosen color/font
│   └── js/main.js      Typed text, scroll animations, skill bars
├── vendor/README.txt   Bootstrap CDN download instructions
├── images/.gitkeep     Drop your photos here
└── README.md           Hosting/deployment guide
```

**Deploy anywhere:**
- GitHub Pages (free)
- Netlify / Vercel (free)
- Any web hosting (upload the folder)

---

## ── Troubleshooting ─────────────────────────────────────

| Problem | Solution |
|---------|---------|
| SQL connection failed | Check connection string, ensure SQL Server is running |
| Login with default creds fails | Check if seed ran — look for startup log "Default admin password seeded" |
| Image upload fails | Ensure `wwwroot/uploads/profiles` folder exists and is writable |
| Session expiring fast | Increase `SessionTimeout` in appsettings.json |
| Download ZIP empty | Save portfolio basic info first before downloading |

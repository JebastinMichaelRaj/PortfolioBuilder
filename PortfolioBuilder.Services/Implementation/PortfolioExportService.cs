using System.IO.Compression;
using System.Text;
using Dapper;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Infrastructure.Data;
using PortfolioBuilder.Infrastructure.Interfaces;
using PortfolioBuilder.Services.Interfaces;

namespace PortfolioBuilder.Services.Implementation
{
    public class PortfolioExportService : IPortfolioExportService
    {
        private readonly IPortfolioRepository _repo;
        private readonly IDbConnectionFactory _db;

        public PortfolioExportService(IPortfolioRepository repo, IDbConnectionFactory db)
        {
            _repo = repo;
            _db   = db;
        }

        public async Task<byte[]> ExportPortfolioAsZipAsync(int portfolioId)
        {
            var p = await _repo.GetByIdAsync(portfolioId)
                ?? throw new InvalidOperationException("Portfolio not found.");

            // Load ALL related data
            using var conn = _db.CreateConnection();
            p.Skills         = (await conn.QueryAsync<SkillModel>(        "SELECT * FROM Skills          WHERE PortfolioId=@Id ORDER BY SortOrder",  new{Id=portfolioId})).ToList();
            p.Experiences    = (await conn.QueryAsync<ExperienceModel>(   "SELECT * FROM Experiences     WHERE PortfolioId=@Id ORDER BY StartDate DESC", new{Id=portfolioId})).ToList();
            p.Educations     = (await conn.QueryAsync<EducationModel>(    "SELECT * FROM Educations      WHERE PortfolioId=@Id ORDER BY StartDate DESC", new{Id=portfolioId})).ToList();
            p.Projects       = (await conn.QueryAsync<ProjectModel>(      "SELECT * FROM Projects        WHERE PortfolioId=@Id ORDER BY SortOrder",  new{Id=portfolioId})).ToList();
            p.Certifications = (await conn.QueryAsync<CertificationModel>("SELECT * FROM Certifications  WHERE PortfolioId=@Id ORDER BY IssueDate DESC", new{Id=portfolioId})).ToList();
            p.Services       = (await conn.QueryAsync<ServiceModel>(      "SELECT * FROM Services        WHERE PortfolioId=@Id ORDER BY SortOrder",  new{Id=portfolioId})).ToList();
            p.Testimonials   = (await conn.QueryAsync<TestimonialModel>(  "SELECT * FROM Testimonials    WHERE PortfolioId=@Id", new{Id=portfolioId})).ToList();

            using var ms  = new MemoryStream();
            using var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true);

            Add(zip, "index.html",           Html(p));
            Add(zip, "assets/css/style.css", Css(p));
            Add(zip, "assets/js/main.js",    Js(p));
            Add(zip, "vendor/README.txt",    VendorReadme());
            Add(zip, "images/.gitkeep",      "# Place your profile and project images here");
            Add(zip, "README.md",            Readme(p));

            zip.Dispose();
            return ms.ToArray();
        }

        private static void Add(ZipArchive zip, string path, string content)
        {
            var e = zip.CreateEntry(path, CompressionLevel.Optimal);
            using var w = new StreamWriter(e.Open(), Encoding.UTF8);
            w.Write(content);
        }

        // ═══════════════════════════════════════
        // HTML
        // ═══════════════════════════════════════
        private static string Html(PortfolioModel p)
        {
            var theme = p.ThemeColor ?? "#7c3aed";
            var font  = p.FontFamily ?? "Poppins";
            var sb    = new StringBuilder();

            sb.Append($@"<!DOCTYPE html>
<html lang=""en"">
<head>
  <meta charset=""UTF-8""><meta name=""viewport"" content=""width=device-width,initial-scale=1.0"">
  <title>{E(p.FullName)} | {E(p.Title)}</title>
  <meta name=""description"" content=""{E(p.TagLine)}"">
  <link href=""https://fonts.googleapis.com/css2?family={Uri.EscapeDataString(font)}:wght@300;400;500;600;700;800&display=swap"" rel=""stylesheet"">
  <link rel=""stylesheet"" href=""https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css"">
  <link rel=""stylesheet"" href=""assets/css/style.css"">
</head>
<body>
<nav class=""navbar"" id=""navbar"">
  <div class=""container nav-inner"">
    <a href=""#home"" class=""brand"">{E(p.FullName?.Split(' ')[0])}<span>.</span></a>
    <ul class=""nav-links"">
      <li><a href=""#about"">About</a></li>
      {(p.Skills?.Count > 0 ? "<li><a href=\"#skills\">Skills</a></li>" : "")}
      {(p.Experiences?.Count > 0 ? "<li><a href=\"#experience\">Experience</a></li>" : "")}
      {(p.Projects?.Count > 0 ? "<li><a href=\"#projects\">Projects</a></li>" : "")}
      {(p.Services?.Count > 0 ? "<li><a href=\"#services\">Services</a></li>" : "")}
      <li><a href=""#contact"">Contact</a></li>
    </ul>
    <button class=""menu-toggle"" id=""menuToggle""><i class=""bi bi-list""></i></button>
  </div>
</nav>

<section class=""hero"" id=""home"">
  <div class=""hero-glow""></div>
  <div class=""container hero-grid"">
    <div class=""hero-text"">
      <p class=""hero-label"">Hello, I'm</p>
      <h1 class=""hero-name"">{E(p.FullName)}</h1>
      <div class=""hero-role"" id=""typedRole"" data-roles=""{E(p.Title)}|Developer|Creator"">{E(p.Title)}</div>
      <p class=""hero-bio"">{E(p.TagLine)}</p>
      <div class=""hero-btns"">
        <a href=""#contact"" class=""btn btn-primary""><i class=""bi bi-envelope-fill""></i> Hire Me</a>
        {(p.Projects?.Count > 0 ? "<a href=\"#projects\" class=\"btn btn-outline\"><i class=\"bi bi-folder2-open\"></i> My Work</a>" : "")}
      </div>
      <div class=""socials"">
        {Soc(p.LinkedInUrl,"bi-linkedin")}{Soc(p.GitHubUrl,"bi-github")}{Soc(p.TwitterUrl,"bi-twitter-x")}{Soc(p.Website,"bi-globe")}
      </div>
    </div>
    <div class=""hero-avatar"">
      <div class=""avatar-ring"">
        {(string.IsNullOrEmpty(p.ProfileImagePath)
            ? "<div class=\"avatar-ph\"><i class=\"bi bi-person-fill\"></i></div>"
            : $"<img src=\"{E(p.ProfileImagePath)}\" alt=\"{E(p.FullName)}\" loading=\"eager\">")}
      </div>
      <div class=""status-badge""><span class=""pulse""></span>Available for work</div>
    </div>
  </div>
</section>

<section class=""section section-alt"" id=""about"">
  <div class=""container"">
    <h2 class=""section-title"">About <span>Me</span></h2><div class=""section-line""></div>
    <div class=""about-grid"">
      <div class=""about-text""><p>{E(p.AboutMe)}</p></div>
      <div class=""about-facts"">
        {Fact("bi-envelope-fill", p.Email)}{Fact("bi-telephone-fill", p.Phone)}
        {Fact("bi-geo-alt-fill",  p.Location)}{Fact("bi-globe", p.Website)}
      </div>
    </div>
  </div>
</section>");

            // Skills
            if (p.Skills?.Count > 0)
            {
                sb.Append("<section class=\"section\" id=\"skills\"><div class=\"container\"><h2 class=\"section-title\">My <span>Skills</span></h2><div class=\"section-line\"></div><div class=\"skills-grid\">");
                foreach (var s in p.Skills.OrderByDescending(x => x.Percentage))
                    sb.Append($"<div class=\"skill-card\"><div class=\"skill-header\"><span>{E(s.SkillName)}</span><span class=\"pct\">{s.Percentage}%</span></div><div class=\"skill-track\"><div class=\"skill-fill\" style=\"width:{s.Percentage}%\" data-width=\"{s.Percentage}%\"></div></div>{(s.Category != null ? $"<p class=\"skill-cat\">{E(s.Category)}</p>" : "")}</div>");
                sb.Append("</div></div></section>");
            }

            // Experience
            if (p.Experiences?.Count > 0)
            {
                sb.Append("<section class=\"section section-alt\" id=\"experience\"><div class=\"container\"><h2 class=\"section-title\">Work <span>Experience</span></h2><div class=\"section-line\"></div><div class=\"timeline\">");
                foreach (var ex in p.Experiences.OrderByDescending(x => x.StartDate))
                {
                    var end = ex.IsCurrentJob ? "<strong style=\"color:var(--primary)\">Present</strong>" : E(ex.EndDate?.ToString("MMM yyyy"));
                    sb.Append($"<div class=\"tl-item\"><div class=\"tl-dot\"><i class=\"bi bi-briefcase-fill\"></i></div><div class=\"tl-body\"><h4>{E(ex.Position)}</h4><p class=\"tl-co\">{E(ex.Company)} — {E(ex.Location)}</p><p class=\"tl-meta\">{E(ex.StartDate.ToString("MMM yyyy"))} – {end}</p><p>{E(ex.Description)}</p>{Tags(ex.Technologies)}</div></div>");
                }
                sb.Append("</div></div></section>");
            }

            // Education
            if (p.Educations?.Count > 0)
            {
                sb.Append("<section class=\"section\" id=\"education\"><div class=\"container\"><h2 class=\"section-title\">My <span>Education</span></h2><div class=\"section-line\"></div><div class=\"timeline\">");
                foreach (var ed in p.Educations.OrderByDescending(x => x.StartDate))
                {
                    var end = ed.IsCurrentlyStudying ? "<strong style=\"color:var(--primary)\">Present</strong>" : E(ed.EndDate?.ToString("MMM yyyy"));
                    sb.Append($"<div class=\"tl-item\"><div class=\"tl-dot\"><i class=\"bi bi-mortarboard-fill\"></i></div><div class=\"tl-body\"><h4>{E(ed.Degree)}{(ed.FieldOfStudy != null ? " in " + E(ed.FieldOfStudy) : "")}</h4><p class=\"tl-co\">{E(ed.Institution)}</p><p class=\"tl-meta\">{E(ed.StartDate.ToString("MMM yyyy"))} – {end}{(ed.Grade != null ? $" | {E(ed.Grade)}" : "")}</p>{(ed.Description != null ? $"<p>{E(ed.Description)}</p>" : "")}</div></div>");
                }
                sb.Append("</div></div></section>");
            }

            // Projects
            if (p.Projects?.Count > 0)
            {
                sb.Append("<section class=\"section section-alt\" id=\"projects\"><div class=\"container\"><h2 class=\"section-title\">My <span>Projects</span></h2><div class=\"section-line\"></div><div class=\"projects-grid\">");
                foreach (var pr in p.Projects.OrderBy(x => x.SortOrder))
                {
                    var img = string.IsNullOrEmpty(pr.ImagePath) ? "<div class=\"proj-img-ph\"><i class=\"bi bi-code-slash\"></i></div>" : $"<img src=\"{E(pr.ImagePath)}\" alt=\"{E(pr.Title)}\" loading=\"lazy\">";
                    sb.Append($"<div class=\"proj-card\"{(pr.IsFeatured?" style=\"border-color:var(--primary)\"":" ")}>{(pr.IsFeatured ? "<span class=\"feat-badge\">⭐ Featured</span>" : "")}<div class=\"proj-img\">{img}</div><div class=\"proj-body\"><h4>{E(pr.Title)}</h4>{(pr.Category != null ? $"<p class=\"proj-cat\">{E(pr.Category)}</p>" : "")}<p>{E(pr.Description)}</p>{(pr.Technologies != null ? $"<p class=\"proj-tech\"><i class=\"bi bi-stack\"></i> {E(pr.Technologies)}</p>" : "")}<div class=\"proj-links\">{(pr.LiveUrl != null ? $"<a href=\"{E(pr.LiveUrl)}\" target=\"_blank\" rel=\"noopener\"><i class=\"bi bi-box-arrow-up-right\"></i> Live</a>" : "")}{(pr.GitHubUrl != null ? $"<a href=\"{E(pr.GitHubUrl)}\" target=\"_blank\" rel=\"noopener\"><i class=\"bi bi-github\"></i> Code</a>" : "")}</div></div></div>");
                }
                sb.Append("</div></div></section>");
            }

            // Certifications
            if (p.Certifications?.Count > 0)
            {
                sb.Append("<section class=\"section\" id=\"certifications\"><div class=\"container\"><h2 class=\"section-title\">My <span>Certifications</span></h2><div class=\"section-line\"></div><div class=\"certs-grid\">");
                foreach (var c in p.Certifications.OrderByDescending(x => x.IssueDate))
                    sb.Append($"<div class=\"cert-card\"><div class=\"cert-icon\"><i class=\"bi bi-patch-check-fill\"></i></div><h5>{E(c.CertName)}</h5><p class=\"cert-org\">{E(c.IssuingOrg)}</p><p class=\"cert-date\">{c.IssueDate:MMM yyyy}{(c.ExpiryDate.HasValue ? " – " + c.ExpiryDate.Value.ToString("MMM yyyy") : "")}</p>{(c.CertUrl != null ? $"<a href=\"{E(c.CertUrl)}\" target=\"_blank\" class=\"cert-link\">View →</a>" : "")}</div>");
                sb.Append("</div></div></section>");
            }

            // Services
            if (p.Services?.Count > 0)
            {
                sb.Append("<section class=\"section section-alt\" id=\"services\"><div class=\"container\"><h2 class=\"section-title\">My <span>Services</span></h2><div class=\"section-line\"></div><div class=\"services-grid\">");
                foreach (var sv in p.Services.OrderBy(x => x.SortOrder))
                    sb.Append($"<div class=\"svc-card\"><div class=\"svc-icon\"><i class=\"{E(sv.Icon ?? "bi bi-gear-fill")}\"></i></div><h4>{E(sv.Title)}</h4><p>{E(sv.Description)}</p></div>");
                sb.Append("</div></div></section>");
            }

            // Testimonials
            if (p.Testimonials?.Count > 0)
            {
                sb.Append("<section class=\"section\" id=\"testimonials\"><div class=\"container\"><h2 class=\"section-title\">What <span>They Say</span></h2><div class=\"section-line\"></div><div class=\"test-grid\">");
                foreach (var t in p.Testimonials)
                    sb.Append($"<div class=\"test-card\"><div class=\"test-stars\">{string.Concat(Enumerable.Repeat("★", t.Rating))}{string.Concat(Enumerable.Repeat("☆", 5 - t.Rating))}</div><p>&ldquo;{E(t.Message)}&rdquo;</p><div class=\"test-author\"><div class=\"test-av\">{E(t.ClientName?[0].ToString().ToUpper())}</div><div><strong>{E(t.ClientName)}</strong><span>{E(t.ClientTitle)}{(t.ClientCompany != null ? " · " + E(t.ClientCompany) : "")}</span></div></div></div>");
                sb.Append("</div></div></section>");
            }

            // Contact + Footer
            sb.Append($@"
<section class=""section section-alt"" id=""contact"">
  <div class=""container"">
    <h2 class=""section-title"">Get In <span>Touch</span></h2><div class=""section-line""></div>
    <div class=""contact-grid"">
      {Crd("bi-envelope-fill","Email",   p.Email,    p.Email    != null ? $"mailto:{p.Email}"  : null)}
      {Crd("bi-telephone-fill","Phone",  p.Phone,    p.Phone    != null ? $"tel:{p.Phone}"     : null)}
      {Crd("bi-geo-alt-fill","Location", p.Location, null)}
    </div>
  </div>
</section>
<footer class=""footer"">
  <p>© {DateTime.Now.Year} <strong>{E(p.FullName)}</strong> &nbsp;·&nbsp; Built with Portfolio Builder</p>
</footer>
<script src=""assets/js/main.js""></script>
</body></html>");

            return sb.ToString();
        }

        // ═══════════════════════════════════════
        // CSS
        // ═══════════════════════════════════════
        private static string Css(PortfolioModel p)
        {
            var t = p.ThemeColor ?? "#7c3aed";
            var f = p.FontFamily ?? "Poppins";
            return $@"/* Portfolio Builder — {E(p.FullName)} — Theme: {t} */
:root{{--primary:{t};--font:'{f}',sans-serif;--bg:#0d0d0d;--bg2:#111;--surface:#1a1a1a;--text:#e8e8e8;--muted:#888;--border:rgba(255,255,255,.08);--radius:12px;}}
*,*::before,*::after{{box-sizing:border-box;margin:0;padding:0;}}
html{{scroll-behavior:smooth;}}
body{{font-family:var(--font);background:var(--bg);color:var(--text);line-height:1.7;overflow-x:hidden;}}
img{{max-width:100%;height:auto;}}
a{{color:var(--primary);}}
.container{{max-width:1200px;margin:0 auto;padding:0 2rem;}}
/* Navbar */
.navbar{{position:fixed;top:0;left:0;right:0;z-index:900;padding:1.1rem 0;transition:all .3s;}}
.navbar.scrolled{{background:rgba(13,13,13,.94);backdrop-filter:blur(20px);border-bottom:1px solid var(--border);padding:.75rem 0;}}
.nav-inner{{display:flex;align-items:center;justify-content:space-between;}}
.brand{{font-size:1.5rem;font-weight:800;color:var(--text);text-decoration:none;}}
.brand span{{color:var(--primary);}}
.nav-links{{display:flex;gap:2rem;list-style:none;}}
.nav-links a{{color:var(--muted);text-decoration:none;font-size:.875rem;font-weight:500;transition:color .2s;}}
.nav-links a:hover{{color:var(--primary);}}
.nav-links.open{{display:flex!important;flex-direction:column;position:absolute;top:60px;left:0;right:0;background:rgba(13,13,13,.97);padding:1rem 2rem;border-bottom:1px solid var(--border);gap:1rem;}}
.menu-toggle{{display:none;background:none;border:none;color:var(--text);font-size:1.4rem;cursor:pointer;}}
/* Sections */
.section{{padding:6rem 0;}}
.section-alt{{background:var(--bg2);}}
.section-title{{font-size:clamp(1.8rem,3.5vw,2.4rem);font-weight:900;margin-bottom:.4rem;}}
.section-title span{{color:var(--primary);}}
.section-line{{width:55px;height:3px;background:linear-gradient(90deg,{t},transparent);border-radius:99px;margin-bottom:2.5rem;}}
/* Buttons */
.btn{{padding:.7rem 1.75rem;border-radius:50px;font-weight:700;font-size:.875rem;text-decoration:none;display:inline-flex;align-items:center;gap:.4rem;transition:all .3s;border:none;cursor:pointer;font-family:var(--font);}}
.btn-primary{{background:{t};color:#fff;}}
.btn-primary:hover{{transform:translateY(-2px);box-shadow:0 12px 30px rgba(0,0,0,.3);color:#fff;}}
.btn-outline{{background:none;border:2px solid var(--border);color:var(--text);}}
.btn-outline:hover{{border-color:{t};color:{t};}}
/* Hero */
.hero{{min-height:100vh;display:flex;align-items:center;padding-top:80px;position:relative;overflow:hidden;}}
.hero-glow{{position:absolute;inset:0;pointer-events:none;background:radial-gradient(ellipse 65% 55% at 68% 48%,{t}22 0%,transparent 65%);}}
.hero-grid{{display:grid;grid-template-columns:1fr 420px;gap:4rem;align-items:center;position:relative;}}
.hero-label{{font-size:.76rem;font-weight:700;letter-spacing:3px;text-transform:uppercase;color:{t};margin-bottom:.4rem;}}
.hero-name{{font-size:clamp(2.5rem,5vw,4rem);font-weight:900;line-height:1.05;margin-bottom:.7rem;}}
.hero-role{{font-size:1.5rem;font-weight:600;color:{t};margin-bottom:1rem;min-height:2.1rem;}}
.hero-bio{{color:var(--muted);font-size:1rem;line-height:1.8;margin-bottom:1.75rem;max-width:500px;}}
.hero-btns{{display:flex;gap:.85rem;flex-wrap:wrap;margin-bottom:1.75rem;}}
.socials{{display:flex;gap:.7rem;}}
.socials a{{width:42px;height:42px;border-radius:50%;border:1px solid var(--border);display:flex;align-items:center;justify-content:center;color:var(--muted);text-decoration:none;font-size:1rem;transition:all .25s;}}
.socials a:hover{{border-color:{t};color:{t};transform:translateY(-3px);}}
.hero-avatar{{display:flex;justify-content:center;align-items:center;position:relative;}}
.avatar-ring{{width:370px;height:370px;border-radius:50%;border:2px solid {t}55;padding:10px;position:relative;}}
.avatar-ring img,.avatar-ring .avatar-ph{{width:100%;height:100%;border-radius:50%;object-fit:cover;}}
.avatar-ph{{background:{t}33;display:flex;align-items:center;justify-content:center;font-size:5rem;color:{t};}}
.status-badge{{position:absolute;bottom:14px;right:4px;background:var(--surface);border:1px solid var(--border);border-radius:10px;padding:.45rem .85rem;display:flex;align-items:center;gap:.5rem;font-size:.78rem;font-weight:600;}}
.pulse{{width:8px;height:8px;border-radius:50%;background:#10b981;animation:pulse 2s infinite;flex-shrink:0;}}
@keyframes pulse{{0%,100%{{box-shadow:0 0 0 0 rgba(16,185,129,.4)}}50%{{box-shadow:0 0 0 8px transparent}}}}
/* About */
.about-grid{{display:grid;grid-template-columns:1fr 1fr;gap:3.5rem;align-items:start;}}
.about-text p{{color:var(--muted);line-height:1.9;margin-bottom:1.25rem;}}
.about-facts{{display:grid;grid-template-columns:1fr 1fr;gap:.7rem;}}
.fact-item{{background:var(--surface);border:1px solid var(--border);border-radius:9px;padding:.75rem .95rem;display:flex;align-items:center;gap:.6rem;}}
.fact-item i{{color:{t};}}
.fact-item span,.fact-item a{{font-size:.82rem;color:var(--muted);word-break:break-word;text-decoration:none;}}
/* Skills */
.skills-grid{{display:grid;grid-template-columns:repeat(2,1fr);gap:1.2rem;}}
.skill-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.2rem 1.4rem;}}
.skill-header{{display:flex;justify-content:space-between;align-items:center;margin-bottom:.65rem;}}
.skill-header span{{font-weight:600;font-size:.88rem;}}
.pct{{color:{t};font-weight:700;font-size:.78rem;}}
.skill-track{{height:7px;background:rgba(255,255,255,.07);border-radius:99px;overflow:hidden;}}
.skill-fill{{height:100%;border-radius:99px;background:linear-gradient(90deg,{t},{t}88);width:0;transition:width 1.5s cubic-bezier(.4,0,.2,1) .3s;}}
.skill-cat{{font-size:.7rem;color:var(--muted);margin-top:.35rem;}}
/* Timeline */
.timeline{{position:relative;}}
.timeline::before{{content:'';position:absolute;left:16px;top:0;bottom:0;width:2px;background:var(--border);}}
.tl-item{{display:flex;gap:1.35rem;margin-bottom:1.75rem;}}
.tl-dot{{width:34px;height:34px;border-radius:50%;background:{t};flex-shrink:0;display:flex;align-items:center;justify-content:center;color:#fff;font-size:.82rem;box-shadow:0 0 0 4px {t}33;}}
.tl-body{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.2rem 1.4rem;flex:1;}}
.tl-body h4{{font-size:.975rem;font-weight:700;margin-bottom:.2rem;}}
.tl-co{{color:{t};font-size:.85rem;font-weight:600;margin-bottom:.2rem;}}
.tl-meta{{color:var(--muted);font-size:.76rem;margin-bottom:.65rem;}}
.tl-body p{{color:var(--muted);font-size:.85rem;line-height:1.7;}}
.tl-tags{{display:flex;flex-wrap:wrap;gap:.35rem;margin-top:.65rem;}}
.tl-tag{{background:{t}22;color:{t};font-size:.68rem;font-weight:600;padding:.18rem .55rem;border-radius:99px;}}
/* Projects */
.projects-grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:1.4rem;}}
.proj-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);overflow:hidden;transition:transform .3s,box-shadow .3s;position:relative;}}
.proj-card:hover{{transform:translateY(-8px);box-shadow:0 24px 60px rgba(0,0,0,.4);}}
.proj-img{{height:180px;background:{t}18;display:flex;align-items:center;justify-content:center;font-size:2.5rem;overflow:hidden;}}
.proj-img img{{width:100%;height:100%;object-fit:cover;}}
.proj-img-ph{{width:100%;height:100%;display:flex;align-items:center;justify-content:center;font-size:2.5rem;color:{t};}}
.proj-body{{padding:1.2rem 1.4rem;}}
.proj-body h4{{font-size:.94rem;font-weight:700;margin-bottom:.35rem;}}
.proj-cat{{font-size:.7rem;color:{t};font-weight:700;text-transform:uppercase;letter-spacing:.5px;margin-bottom:.3rem;}}
.proj-body p{{font-size:.82rem;color:var(--muted);line-height:1.6;margin-bottom:.65rem;}}
.proj-tech{{font-size:.7rem;color:{t};font-weight:600;margin-bottom:.65rem;}}
.proj-links{{display:flex;gap:.7rem;}}
.proj-links a{{font-size:.76rem;color:var(--muted);text-decoration:none;display:flex;align-items:center;gap:.3rem;transition:color .2s;}}
.proj-links a:hover{{color:{t};}}
.feat-badge{{position:absolute;top:.65rem;right:.65rem;background:{t};color:#fff;font-size:.62rem;font-weight:700;padding:.2rem .5rem;border-radius:99px;}}
/* Certifications */
.certs-grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:1.2rem;}}
.cert-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.2rem;}}
.cert-icon{{width:42px;height:42px;background:{t}18;border-radius:10px;display:flex;align-items:center;justify-content:center;color:{t};font-size:1.25rem;margin-bottom:.65rem;}}
.cert-card h5{{font-size:.88rem;font-weight:700;margin-bottom:.25rem;}}
.cert-org{{font-size:.78rem;color:{t};font-weight:600;}}
.cert-date{{font-size:.73rem;color:var(--muted);margin-top:.2rem;}}
.cert-link{{font-size:.76rem;color:{t};text-decoration:none;display:inline-block;margin-top:.5rem;}}
/* Services */
.services-grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:1.4rem;}}
.svc-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.85rem 1.5rem;text-align:center;transition:transform .3s,border-color .3s;}}
.svc-card:hover{{transform:translateY(-6px);border-color:{t}55;}}
.svc-icon{{width:62px;height:62px;background:{t}18;border-radius:50%;display:flex;align-items:center;justify-content:center;font-size:1.55rem;color:{t};margin:0 auto .9rem;}}
.svc-card h4{{font-size:.93rem;font-weight:700;margin-bottom:.45rem;}}
.svc-card p{{font-size:.83rem;color:var(--muted);line-height:1.7;}}
/* Testimonials */
.test-grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:1.4rem;}}
.test-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.65rem;position:relative;}}
.test-card::before{{content:'\201C';font-size:4rem;color:{t}33;position:absolute;top:.4rem;right:1.1rem;font-family:serif;line-height:1;}}
.test-stars{{color:#f59e0b;font-size:.9rem;margin-bottom:.65rem;letter-spacing:2px;}}
.test-card p{{font-size:.85rem;color:var(--muted);line-height:1.7;margin-bottom:1.1rem;}}
.test-author{{display:flex;align-items:center;gap:.7rem;}}
.test-av{{width:38px;height:38px;border-radius:50%;background:linear-gradient(135deg,{t},{t}88);display:flex;align-items:center;justify-content:center;font-weight:700;color:#fff;font-size:.85rem;flex-shrink:0;}}
.test-author strong{{font-size:.85rem;display:block;}}
.test-author span{{font-size:.73rem;color:var(--muted);}}
/* Contact */
.contact-grid{{display:grid;grid-template-columns:repeat(3,1fr);gap:1.4rem;}}
.contact-card{{background:var(--surface);border:1px solid var(--border);border-radius:var(--radius);padding:1.4rem;text-align:center;text-decoration:none;color:var(--text);transition:border-color .2s;display:block;}}
.contact-card:hover{{border-color:{t}55;color:var(--text);}}
.contact-card i{{font-size:1.45rem;color:{t};display:block;margin-bottom:.65rem;}}
.contact-card strong{{font-size:.88rem;display:block;margin-bottom:.25rem;}}
.contact-card span{{font-size:.83rem;color:var(--muted);}}
/* Footer */
.footer{{text-align:center;padding:1.75rem;background:var(--surface);border-top:1px solid var(--border);color:var(--muted);font-size:.82rem;}}
/* Animations */
.fade-up{{opacity:0;transform:translateY(28px);transition:opacity .6s ease,transform .6s ease;}}
.fade-up.visible{{opacity:1;transform:translateY(0);}}
/* Responsive */
@media(max-width:960px){{
  .hero-grid,.about-grid{{grid-template-columns:1fr;}}
  .hero-avatar{{display:flex;justify-content:center;}}
  .avatar-ring{{width:260px;height:260px;margin:0 auto;}}
  .skills-grid,.projects-grid,.certs-grid,.services-grid,.test-grid,.contact-grid{{grid-template-columns:1fr;}}
  .nav-links{{display:none;}}
  .menu-toggle{{display:block;}}
  .about-facts{{grid-template-columns:1fr;}}
}}
";
        }

        // ═══════════════════════════════════════
        // JavaScript
        // ═══════════════════════════════════════
        private static string Js(PortfolioModel p) => $@"/* Portfolio Builder — {E(p.FullName)} */
(function(){{
  'use strict';
  const nav=document.getElementById('navbar');
  if(nav) window.addEventListener('scroll',()=>nav.classList.toggle('scrolled',scrollY>60),{{passive:true}});
  document.getElementById('menuToggle')?.addEventListener('click',()=>document.querySelector('.nav-links')?.classList.toggle('open'));
  const el=document.getElementById('typedRole');
  if(el){{
    const roles=(el.dataset.roles||'Developer').split('|').filter(Boolean);
    let ri=0,ci=0,del=false;
    function tick(){{const cur=roles[ri];el.textContent=del?cur.slice(0,ci--):cur.slice(0,ci++);let t=del?55:105;if(!del&&ci>cur.length){{t=2200;del=true;}}else if(del&&ci<0){{del=false;ri=(ri+1)%roles.length;ci=0;t=400;}}setTimeout(tick,t);}}
    tick();
  }}
  const io=new IntersectionObserver(es=>es.forEach((e,i)=>{{if(e.isIntersecting){{setTimeout(()=>e.target.classList.add('visible'),i*75);io.unobserve(e.target);}}}},),{{threshold:0.1}});
  document.querySelectorAll('.tl-item,.skill-card,.proj-card,.cert-card,.svc-card,.test-card,.fact-item').forEach(el=>{{el.classList.add('fade-up');io.observe(el);}});
  const sio=new IntersectionObserver(es=>es.forEach(e=>{{if(e.isIntersecting){{e.target.querySelectorAll('.skill-fill').forEach(b=>{{const w=b.dataset.width||b.style.width;b.style.width='0';requestAnimationFrame(()=>setTimeout(()=>b.style.width=w,80));}});sio.unobserve(e.target);}}}},),{{threshold:0.2}});
  document.querySelectorAll('.skills-grid').forEach(g=>sio.observe(g));
  document.querySelectorAll('a[href^=""#""]').forEach(a=>{{a.addEventListener('click',e=>{{const t=document.querySelector(a.getAttribute('href'));if(!t)return;e.preventDefault();window.scrollTo({{top:t.getBoundingClientRect().top+scrollY-70,behavior:'smooth'}});document.querySelector('.nav-links')?.classList.remove('open');}});}});
}})();
";

        private static string VendorReadme() =>
@"# Vendor Dependencies

Bootstrap Icons are loaded from CDN (no local files needed for online use).

For OFFLINE use:
  1. Download: https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css
  2. Save as vendor/bootstrap-icons.css
  3. In index.html replace the CDN link with: <link rel=""stylesheet"" href=""vendor/bootstrap-icons.css"">
";

        private static string Readme(PortfolioModel p) =>
$@"# {p.FullName} — Portfolio

> {p.TagLine}

Generated on {DateTime.Now:dd MMM yyyy} by Portfolio Builder.

## Structure
```
index.html          Complete portfolio
assets/css/         Themed stylesheet
assets/js/          Animations & interactions
vendor/             CDN info
images/             Place your images here
```

## Deploy
- **GitHub Pages**: Push to repo → Settings → Pages → Source: main
- **Netlify**: Drag & drop at app.netlify.com/drop
- **Vercel**: Run `vercel` in this directory
";

        // ── Micro-helpers ──────────────────────────────────────────────
        private static string E(string? s) =>
            s == null ? "" : s.Replace("&","&amp;").Replace("<","&lt;").Replace(">","&gt;").Replace("\"","&quot;").Replace("'","&#39;");

        private static string Soc(string? url, string icon) =>
            string.IsNullOrEmpty(url) ? "" : $"<a href=\"{E(url)}\" target=\"_blank\" rel=\"noopener\"><i class=\"bi {icon}\"></i></a>";

        private static string Fact(string icon, string? val) =>
            string.IsNullOrEmpty(val) ? "" : $"<div class=\"fact-item\"><i class=\"bi {icon}\"></i><span>{E(val)}</span></div>";

        private static string Crd(string icon, string label, string? val, string? href)
        {
            if (string.IsNullOrEmpty(val)) return "";
            var tag = href != null ? "a" : "div";
            return $"<{tag} class=\"contact-card\"{(href != null ? $" href=\"{E(href)}\"" : "")}><i class=\"bi {icon}\"></i><strong>{label}</strong><span>{E(val)}</span></{tag}>";
        }

        private static string Tags(string? tech)
        {
            if (string.IsNullOrEmpty(tech)) return "";
            var tags = tech.Split(',').Select(t => $"<span class=\"tl-tag\">{E(t.Trim())}</span>");
            return $"<div class=\"tl-tags\">{string.Join("",tags)}</div>";
        }
    }
}

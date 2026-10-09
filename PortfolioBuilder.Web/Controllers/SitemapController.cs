using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Services.Interfaces;
using System.Text;

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>
    /// Generates XML sitemap for published portfolios — helps with SEO indexing.
    /// Accessible at /sitemap.xml without authentication.
    /// </summary>
    [Route("sitemap.xml")]
    public class SitemapController : Controller
    {
        private readonly IPortfolioService _portfolioService;

        public SitemapController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var sb = new StringBuilder();
            sb.AppendLine(@"<?xml version=""1.0"" encoding=""UTF-8""?>");
            sb.AppendLine(@"<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">");

            // Static pages
            sb.AppendLine(SitemapUrl(baseUrl, "/", "weekly", "0.9"));
            sb.AppendLine(SitemapUrl(baseUrl, "/Account/Register", "monthly", "0.7"));

            sb.AppendLine("</urlset>");

            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }

        private static string SitemapUrl(string baseUrl, string path, string changeFreq, string priority)
        {
            return $@"  <url>
    <loc>{baseUrl}{path}</loc>
    <changefreq>{changeFreq}</changefreq>
    <priority>{priority}</priority>
    <lastmod>{DateTime.UtcNow:yyyy-MM-dd}</lastmod>
  </url>";
        }
    }
}

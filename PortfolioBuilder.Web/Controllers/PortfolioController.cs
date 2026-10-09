using Microsoft.AspNetCore.Mvc;
using PortfolioBuilder.Core.Models;
using PortfolioBuilder.Services.Interfaces;
using PortfolioBuilder.Web.Filters;
using PortfolioBuilder.Web.Helpers;

namespace PortfolioBuilder.Web.Controllers
{
    /// <summary>
    /// Portfolio CRUD, preview, publish, export and public view.
    /// All actions are protected by [AuthorizeSession] except Public().
    /// </summary>
    [Route("[controller]/[action]")]
    public class PortfolioController : BaseController
    {
        private readonly IPortfolioService       _svc;
        private readonly IPortfolioExportService _export;
        private readonly IWebHostEnvironment     _env;

        public PortfolioController(IPortfolioService s, IPortfolioExportService e, IWebHostEnvironment env)
        {
            _svc    = s;
            _export = e;
            _env    = env;
        }

        [HttpGet, AuthorizeSession]
        public async Task<IActionResult> Builder()
            => View(await _svc.GetPortfolioByUserIdAsync(CurrentUserId));

        [HttpGet, AuthorizeSession]
        public async Task<IActionResult> MyPortfolio()
            => View(await _svc.GetPortfolioByUserIdAsync(CurrentUserId));

        [HttpGet, AuthorizeSession]
        public async Task<IActionResult> Preview()
            => View(await _svc.GetPortfolioByUserIdAsync(CurrentUserId));

        [HttpPost, AuthorizeSession]
        public async Task<IActionResult> SaveBasicInfo([FromBody] PortfolioModel model)
        {
            if (string.IsNullOrWhiteSpace(model?.FullName))
                return JsonFail("Full name is required.");
            model.UserId = CurrentUserId;
            var (success, message, id) = await _svc.SavePortfolioAsync(model);
            return Json(new { success, message, portfolioId = id });
        }

        [HttpPost, AuthorizeSession]
        public async Task<IActionResult> UploadImage(IFormFile file, int portfolioId)
        {
            var (valid, error) = FileHelper.ValidateImageFile(file);
            if (!valid) return Json(new { success = false, message = error });
            try
            {
                var path = await FileHelper.SaveUploadAsync(file, _env,
                    subfolder: "uploads/profiles",
                    prefix:    portfolioId.ToString());
                return Json(new { success = true, path });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        // Section CRUD — all authenticated
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveSkill        ([FromBody] SkillModel s)         => Json(await _svc.SaveSkillAsync(s));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteSkill      (int id)                          => Json(await _svc.DeleteSkillAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveExperience   ([FromBody] ExperienceModel e)    => Json(await _svc.SaveExperienceAsync(e));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteExperience (int id)                          => Json(await _svc.DeleteExperienceAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveEducation    ([FromBody] EducationModel e)     => Json(await _svc.SaveEducationAsync(e));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteEducation  (int id)                          => Json(await _svc.DeleteEducationAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveProject      ([FromBody] ProjectModel p)       => Json(await _svc.SaveProjectAsync(p));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteProject    (int id)                          => Json(await _svc.DeleteProjectAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveCertification([FromBody] CertificationModel c) => Json(await _svc.SaveCertificationAsync(c));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteCertification(int id)                        => Json(await _svc.DeleteCertificationAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveService      ([FromBody] ServiceModel s)       => Json(await _svc.SaveServiceAsync(s));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteService    (int id)                          => Json(await _svc.DeleteServiceAsync(id));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> SaveTestimonial  ([FromBody] TestimonialModel t)   => Json(await _svc.SaveTestimonialAsync(t));
        [HttpPost, AuthorizeSession] public async Task<IActionResult> DeleteTestimonial(int id)                          => Json(await _svc.DeleteTestimonialAsync(id));

        [HttpPost, AuthorizeSession]
        public async Task<IActionResult> Publish(int portfolioId, bool publish)
        {
            var (success, message) = await _svc.PublishPortfolioAsync(portfolioId, publish);
            return Json(new { success, message });
        }

        [HttpGet, AuthorizeSession]
        public async Task<IActionResult> Download(int portfolioId)
        {
            if (portfolioId <= 0) return BadRequest("Invalid ID. Save your portfolio first.");
            try
            {
                var bytes = await _export.ExportPortfolioAsZipAsync(portfolioId);
                return File(bytes, "application/zip", $"portfolio_{DateTime.Now:yyyyMMdd_HHmm}.zip");
            }
            catch (InvalidOperationException ex) { return NotFound(ex.Message); }
        }

        // Public portfolio — NO auth required
        [HttpGet, Route("/portfolio/{slug}")]
        public async Task<IActionResult> Public(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return NotFound();
            var portfolio = await _svc.GetPortfolioBySlugAsync(slug);
            return portfolio == null ? View("NotFound") : View("PublicPortfolio", portfolio);
        }
    }
}

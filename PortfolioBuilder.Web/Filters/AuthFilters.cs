using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PortfolioBuilder.Web.Filters
{
    /// <summary>
    /// Session-based authentication filter.
    /// Redirects to Login if the user has no active session.
    /// Apply at controller level or on individual actions.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");

            if (userId == null || userId == 0)
            {
                // Store the original URL so we can redirect after login
                var returnUrl = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
                context.Result = new RedirectToActionResult("Login", "Account",
                    new { returnUrl = returnUrl.ToString() });
                return;
            }

            base.OnActionExecuting(context);
        }
    }

    /// <summary>
    /// Role-based authorization filter.
    /// Specify a comma-separated list of allowed role names.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeRoleAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public AuthorizeRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId   = context.HttpContext.Session.GetInt32("UserId");
            var roleName = context.HttpContext.Session.GetString("RoleName") ?? string.Empty;

            if (userId == null || userId == 0)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (_roles.Length > 0 && !_roles.Contains(roleName, StringComparer.OrdinalIgnoreCase))
            {
                // Return 403 or redirect to a forbidden page
                context.Result = new ForbidResult();
                return;
            }

            base.OnActionExecuting(context);
        }
    }

    /// <summary>
    /// Anti-CSRF token validation for AJAX endpoints.
    /// Validates that the X-Requested-With header is present.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ValidateAjaxAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var isAjax = context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest";
            if (!isAjax)
            {
                context.Result = new BadRequestResult();
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AdminApp.Filters;

/// <summary>
/// Protects all AdminApp MVC actions with the existing session-based Admin/NhanVien login.
/// The login endpoints and error page remain reachable without an authenticated session.
/// </summary>
public sealed class AdminSessionAuthorizationFilter : IAsyncActionFilter
{
    private static readonly HashSet<string> AnonymousHomeActions = new(StringComparer.OrdinalIgnoreCase)
    {
        "Login",
        "LoginWithJWT",
        "Error"
    };

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var controller = context.RouteData.Values["controller"]?.ToString();
        var action = context.RouteData.Values["action"]?.ToString();

        if (string.Equals(controller, "Home", StringComparison.OrdinalIgnoreCase) &&
            action is not null && AnonymousHomeActions.Contains(action))
        {
            await next();
            return;
        }

        var session = context.HttpContext.Session;
        var token = session.GetString("AccessToken");
        var role = session.GetString("Result");
        var hasStaffAccess = !string.IsNullOrWhiteSpace(token) &&
            (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(role, "NhanVien", StringComparison.OrdinalIgnoreCase));

        if (hasStaffAccess)
        {
            await next();
            return;
        }

        var request = context.HttpContext.Request;
        var isAjaxRequest = string.Equals(
            request.Headers["X-Requested-With"].ToString(),
            "XMLHttpRequest",
            StringComparison.OrdinalIgnoreCase);

        if (isAjaxRequest || request.Headers["Accept"].Any(value =>
                value?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true))
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                success = false,
                message = "Phiên đăng nhập đã hết hạn hoặc bạn không có quyền truy cập."
            });
            return;
        }

        context.Result = new RedirectToActionResult("Login", "Home", null);
    }
}

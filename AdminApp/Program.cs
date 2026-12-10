using AdminApp.Filters;
namespace AdminApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var apiBaseUrl = builder.Configuration["UrlApiAdmin"];
        if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiUri) ||
            (apiUri.Scheme != Uri.UriSchemeHttps && apiUri.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidOperationException(
                "UrlApiAdmin phải là URL HTTP/HTTPS tuyệt đối hợp lệ (ví dụ https://localhost:7050).");
        }

        apiUri = new Uri(apiUri.AbsoluteUri.TrimEnd('/') + "/");
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddTransient<AdminApp.Services.SessionTokenHandler>();
        builder.Services.AddHttpClient("BeHat", client =>
        {
            client.BaseAddress = apiUri;
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }).AddHttpMessageHandler<AdminApp.Services.SessionTokenHandler>();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        });
        builder.Services.AddControllersWithViews(options =>
        {
            // Apply the existing Admin/NhanVien session rule consistently to every MVC screen/action.
            options.Filters.Add(new AdminSessionAuthorizationFilter());
        });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseSession();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}

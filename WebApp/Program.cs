using WebApp.Services.IServices;

namespace WebApp;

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
        builder.Services.AddTransient<WebApp.Services.SessionTokenHandler>();
        builder.Services.AddHttpClient("BeHat", client =>
        {
            client.BaseAddress = apiUri;
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }).AddHttpMessageHandler<WebApp.Services.SessionTokenHandler>();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        });
        builder.Services.AddControllersWithViews();
        builder.Services.AddScoped<IVNPayService, VNPayService>();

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

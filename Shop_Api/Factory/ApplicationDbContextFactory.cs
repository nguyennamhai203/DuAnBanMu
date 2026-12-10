using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Shop_Api.AppDbContext;

namespace Shop_Api.Factory;

/// <summary>
/// Allows EF Core tools to create the Code First DbContext without starting the API,
/// requiring a JWT secret, or running hosted services during migrations.
/// </summary>
public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var candidates = new[]
        {
            currentDirectory,
            Path.Combine(currentDirectory, "Shop_Api"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../"))
        };

        var projectDirectory = candidates.FirstOrDefault(path =>
            File.Exists(Path.Combine(path, "appsettings.json")));

        if (projectDirectory is null)
        {
            throw new InvalidOperationException(
                "Không tìm thấy Shop_Api/appsettings.json. Hãy chạy EF Core tools từ solution hoặc project Shop_Api.");
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(projectDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets<ApplicationDbContextFactory>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Chưa cấu hình ConnectionStrings:DefaultConnection cho EF Core migrations.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}

using Microsoft.AspNetCore.Identity;
using Shop_Models.Entities;

namespace Shop_Api.Seed;

/// <summary>
/// Khởi tạo các role cần thiết và tùy chọn tài khoản Admin đầu tiên.
/// Không chứa tài khoản/mật khẩu mặc định; thông tin Admin chỉ đọc từ User Secrets hoặc biến môi trường.
/// Database phải được tạo/cập nhật bằng EF Core migrations trước khi chạy ứng dụng.
/// </summary>
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ChucVu>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<NguoiDung>>();

        var roles = new (string Name, string Code, string DisplayName)[]
        {
            ("Admin", "ADMIN", "Quản trị viên"),
            ("NhanVien", "STAFF", "Nhân viên"),
            ("KhachHang", "CUSTOMER", "Khách hàng")
        };

        foreach (var role in roles)
        {
            if (await roleManager.RoleExistsAsync(role.Name))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new ChucVu
            {
                Name = role.Name,
                MaChucVu = $"{role.Code}-{Guid.NewGuid():N}",
                TenChucVu = role.DisplayName,
                TrangThai = 1
            });

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Không thể khởi tạo role {role.Name}: {errors}");
            }
        }

        var userName = configuration["SeedAdmin:UserName"];
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];

        var hasAnyAdminSetting = !string.IsNullOrWhiteSpace(userName) ||
                                 !string.IsNullOrWhiteSpace(email) ||
                                 !string.IsNullOrWhiteSpace(password);

        if (!hasAnyAdminSetting)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Cần cấu hình đầy đủ SeedAdmin:UserName, SeedAdmin:Email và SeedAdmin:Password.");
        }

        var admin = await userManager.FindByNameAsync(userName.Trim());
        if (admin is null)
        {
            admin = new NguoiDung
            {
                MaNguoiDung = $"ADMIN-{Guid.NewGuid():N}",
                TenNguoiDung = "Quản trị viên",
                UserName = userName.Trim(),
                Email = email.Trim(),
                EmailConfirmed = true,
                TrangThai = 1
            };

            var createResult = await userManager.CreateAsync(admin, password);
            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Không thể tạo tài khoản Admin: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Không thể gán quyền Admin: {errors}");
            }
        }
    }
}

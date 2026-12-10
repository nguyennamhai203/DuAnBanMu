using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shop_Models.Dto;
using Shop_Models.Entities;

namespace Shop_Api.AppDbContext;

/// <summary>
/// EF Core Code First context. Entity classes and this context define the database schema.
/// Create/update the database through the migrations in the Shop_Api project.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<NguoiDung, ChucVu, Guid>
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Anh> Anhs => Set<Anh>();
    public DbSet<ChatLieu> ChatLieus => Set<ChatLieu>();
    public DbSet<ChiTietKhuyenMai> ChiTietKhuyenMais => Set<ChiTietKhuyenMai>();
    public DbSet<ChiTietSanPham> ChiTietSanPhams => Set<ChiTietSanPham>();
    public DbSet<ChucVu> ChucVus => Set<ChucVu>();
    public DbSet<GioHang> GioHangs => Set<GioHang>();
    public DbSet<GioHangChiTiet> GioHangChiTiets => Set<GioHangChiTiet>();
    public DbSet<HoaDon> HoaDons => Set<HoaDon>();
    public DbSet<HoaDonChiTiet> HoaDonChiTiets => Set<HoaDonChiTiet>();
    public DbSet<Khuyenmai> KhuyenMais => Set<Khuyenmai>();
    public DbSet<Loai> Loais => Set<Loai>();
    public DbSet<MauSac> MauSacs => Set<MauSac>();
    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<PhuongThucThanhToan> PhuongThucThanhToans => Set<PhuongThucThanhToan>();
    public DbSet<PhuongThucTTChiTiet> PhuongThucTTChiTiets => Set<PhuongThucTTChiTiet>();
    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<SanPhamYeuThich> SanPhamYeuThichs => Set<SanPhamYeuThich>();
    public DbSet<ThongKe> ThongKes => Set<ThongKe>();
    public DbSet<ThuongHieu> ThuongHieus => Set<ThuongHieu>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<XuatXu> XuatXus => Set<XuatXu>();

    // Giữ nguyên bảng projection đã có trong các migration cũ để không làm lệch schema hiện tại.
    public DbSet<SanPhamYeuThichViewModel> SanPhamYeuThichViewModels => Set<SanPhamYeuThichViewModel>();
}

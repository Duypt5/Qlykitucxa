using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Data
{
    public class KtxDbContext : DbContext
    {
        public KtxDbContext(DbContextOptions<KtxDbContext> options) : base(options)
        {
        }

        public DbSet<QuyenHan> QuyenHan { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<SinhVien> SinhVien { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhuNha> KhuNha { get; set; }
        public DbSet<PhongO> PhongO { get; set; }
        public DbSet<DotDangKy> DotDangKy { get; set; }
        public DbSet<DangKyNoiTru> DangKyNoiTru { get; set; }
        public DbSet<HopDongNoiTru> HopDongNoiTru { get; set; }
        public DbSet<GiaHanHopDong> GiaHanHopDong { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<DangKyDichVuCaNhan> DangKyDichVuCaNhan { get; set; }
        public DbSet<ChiSoDichVuPhong> ChiSoDichVuPhong { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<ThanhToan> ThanhToan { get; set; }
        public DbSet<ThietBi> ThietBi { get; set; }
        public DbSet<ThietBiTrongPhong> ThietBiTrongPhong { get; set; }
        public DbSet<KhaiBaoHuHong> KhaiBaoHuHong { get; set; }
        public DbSet<YeuCauChuyenPhong> YeuCauChuyenPhong { get; set; }
        public DbSet<ViPham> ViPham { get; set; }
        public DbSet<LichSuThaoTac> LichSuThaoTac { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<QuyenHan>().ToTable("QuyenHan").HasKey(x => x.MaQuyen);
            modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan").HasKey(x => x.MaTaiKhoan);
            modelBuilder.Entity<SinhVien>().ToTable("SinhVien").HasKey(x => x.MaSinhVien);
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien").HasKey(x => x.MaNhanVien);
            modelBuilder.Entity<KhuNha>().ToTable("KhuNha").HasKey(x => x.MaKhuNha);
            modelBuilder.Entity<PhongO>().ToTable("PhongO").HasKey(x => x.MaPhong);
            modelBuilder.Entity<DotDangKy>().ToTable("DotDangKy").HasKey(x => x.MaDotDangKy);
            modelBuilder.Entity<DangKyNoiTru>().ToTable("DangKyNoiTru").HasKey(x => x.MaDangKy);
            modelBuilder.Entity<HopDongNoiTru>().ToTable("HopDongNoiTru").HasKey(x => x.MaHopDong);
            modelBuilder.Entity<GiaHanHopDong>().ToTable("GiaHanHopDong").HasKey(x => x.MaGiaHan);
            modelBuilder.Entity<DichVu>().ToTable("DichVu").HasKey(x => x.MaDichVu);
            modelBuilder.Entity<DangKyDichVuCaNhan>().ToTable("DangKyDichVuCaNhan").HasKey(x => x.MaDangKyDichVu);
            modelBuilder.Entity<ChiSoDichVuPhong>().ToTable("ChiSoDichVuPhong").HasKey(x => x.MaChiSo);
            modelBuilder.Entity<HoaDon>().ToTable("HoaDon").HasKey(x => x.MaHoaDon);
            modelBuilder.Entity<ChiTietHoaDon>().ToTable("ChiTietHoaDon").HasKey(x => x.MaChiTietHoaDon);
            modelBuilder.Entity<ThanhToan>().ToTable("ThanhToan").HasKey(x => x.MaThanhToan);
            modelBuilder.Entity<ThietBi>().ToTable("ThietBi").HasKey(x => x.MaThietBi);
            modelBuilder.Entity<ThietBiTrongPhong>().ToTable("ThietBiTrongPhong").HasKey(x => x.MaThietBiTrongPhong);
            modelBuilder.Entity<KhaiBaoHuHong>().ToTable("KhaiBaoHuHong").HasKey(x => x.MaKhaiBao);
            modelBuilder.Entity<YeuCauChuyenPhong>().ToTable("YeuCauChuyenPhong").HasKey(x => x.MaYeuCau);
            modelBuilder.Entity<ViPham>().ToTable("ViPham").HasKey(x => x.MaViPham);
            modelBuilder.Entity<LichSuThaoTac>().ToTable("LichSuThaoTac").HasKey(x => x.MaLichSu);

            modelBuilder.Entity<HoaDon>()
                .Property(x => x.TongTien)
                .HasComputedColumnSql("[TienPhong] + [TienDichVu] + [TienPhat]");

            modelBuilder.Entity<ChiTietHoaDon>()
                .Property(x => x.ThanhTien)
                .HasComputedColumnSql("[SoLuong] * [DonGia]");
        }
    }
}
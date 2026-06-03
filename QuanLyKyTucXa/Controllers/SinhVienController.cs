using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class SinhVienController : Controller
    {
        private readonly KtxDbContext _context;

        public SinhVienController(KtxDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            if (maTaiKhoan == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maQuyen != 2)
            {
                return RedirectToAction("KhongCoQuyen", "TaiKhoan");
            }

            CapNhatHopDongHetHanVaSoLuongPhong();

            var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);

            ViewBag.HoTen = HttpContext.Session.GetString("HoTen");
            ViewBag.SinhVien = sinhVien;

            if (sinhVien != null)
            {
                var hopDong = _context.HopDongNoiTru
                    .Where(x =>
                        x.MaSinhVien == sinhVien.MaSinhVien &&
                        x.TrangThai == "Đang hiệu lực" &&
                        x.NgayBatDau <= DateTime.Today &&
                        x.NgayKetThuc >= DateTime.Today)
                    .OrderByDescending(x => x.NgayTao)//sắp xếp hợp đông mới leeb 
                    .FirstOrDefault();

                ViewBag.HopDong = hopDong;
                ViewBag.PhongHienTai = hopDong == null
                    ? null
                    : _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);

                ViewBag.DonDangKyMoiNhat = _context.DangKyNoiTru
                    .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                    .OrderByDescending(x => x.NgayTao)
                    .FirstOrDefault();

                ViewBag.SoHoaDon = _context.HoaDon.Count(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.TrangThai != "Chờ gửi");

                ViewBag.SoViPham = _context.ViPham.Count(x => x.MaSinhVien == sinhVien.MaSinhVien);
                ViewBag.SoKhaiBaoHuHong = _context.KhaiBaoHuHong.Count(x => x.MaSinhVien == sinhVien.MaSinhVien);
            }

            ViewBag.DotDangMo = _context.DotDangKy
                .Where(x =>
                    x.DangMo == true &&
                    x.NgayBatDau <= DateTime.Today &&
                    x.NgayKetThuc >= DateTime.Today)
                .OrderBy(x => x.NgayKetThuc)
                .ToList();

            ViewBag.PhongConCho = _context.PhongO
                .Where(x =>
                    x.TrangThai != "Bảo trì" &&
                    x.SoLuongHienTai < x.SucChua)
                .OrderBy(x => x.TenPhong)
                .ToList();

            ViewBag.KhuNha = _context.KhuNha.ToList();

            return View();
        }

        private void CapNhatHopDongHetHanVaSoLuongPhong()
        {
            var homNay = DateTime.Today;

            var danhSachHopDong = _context.HopDongNoiTru.ToList();

            foreach (var hopDong in danhSachHopDong)
            {
                if (hopDong.NgayKetThuc.Date < homNay)
                {
                    hopDong.TrangThai = "Hết hiệu lực";
                }
                else if (hopDong.NgayBatDau.Date > homNay)
                {
                    hopDong.TrangThai = "Chờ hiệu lực";
                }
                else
                {
                    hopDong.TrangThai = "Đang hiệu lực";
                }
            }

            var danhSachPhong = _context.PhongO.ToList();

            foreach (var phong in danhSachPhong)
            {
                phong.SoLuongHienTai = _context.HopDongNoiTru.Count(x =>
                    x.MaPhong == phong.MaPhong &&
                    x.TrangThai == "Đang hiệu lực" &&
                    x.NgayBatDau <= homNay &&
                    x.NgayKetThuc >= homNay);

                if (phong.TrangThai != "Bảo trì")
                {
                    phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua
                        ? "Đã đầy"
                        : "Còn chỗ";
                }
            }

            _context.SaveChanges();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly KtxDbContext _context;

        public ThongKeController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult ViPham(int? thang, int? nam, string? tuKhoa)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int thangLoc = thang ?? DateTime.Today.Month;
            int namLoc = nam ?? DateTime.Today.Year;

            if (thangLoc < 1 || thangLoc > 12)
            {
                thangLoc = DateTime.Today.Month;
            }

            if (namLoc < 2000 || namLoc > 2100)
            {
                namLoc = DateTime.Today.Year;
            }

            var danhSachSinhVien = _context.SinhVien.ToList();
            var danhSachTaiKhoan = _context.TaiKhoan.ToList();
            var danhSachPhong = _context.PhongO.ToList();
            var danhSachHopDong = _context.HopDongNoiTru.ToList();

            var danhSachViPham = _context.ViPham
                .Where(x =>
                    x.NgayViPham.Month == thangLoc &&
                    x.NgayViPham.Year == namLoc)
                .OrderByDescending(x => x.NgayViPham)
                .ToList();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var key = tuKhoa.Trim().ToLower();

                danhSachViPham = danhSachViPham.Where(vp =>
                {
                    var sinhVien = danhSachSinhVien.FirstOrDefault(x => x.MaSinhVien == vp.MaSinhVien);
                    var taiKhoan = danhSachTaiKhoan.FirstOrDefault(x => x.MaTaiKhoan == sinhVien?.MaTaiKhoan);

                    var hoTen = taiKhoan?.HoTen?.ToLower() ?? "";
                    var maSinhVien = sinhVien?.MaSoSinhVien?.ToLower() ?? "";
                    var tieuDe = vp.TieuDe?.ToLower() ?? "";
                    var noiDung = vp.NoiDung?.ToLower() ?? "";

                    return hoTen.Contains(key)
                        || maSinhVien.Contains(key)
                        || tieuDe.Contains(key)
                        || noiDung.Contains(key);
                }).ToList();
            }

            ViewBag.Thang = thangLoc;
            ViewBag.Nam = namLoc;
            ViewBag.TuKhoa = tuKhoa ?? "";

            ViewBag.SinhVien = danhSachSinhVien;
            ViewBag.TaiKhoan = danhSachTaiKhoan;
            ViewBag.PhongO = danhSachPhong;
            ViewBag.HopDongNoiTru = danhSachHopDong;

            ViewBag.TongSoViPham = danhSachViPham.Count;
            ViewBag.TongSinhVienViPham = danhSachViPham
                .Select(x => x.MaSinhVien)
                .Distinct()
                .Count();

            ViewBag.TongTienPhat = danhSachViPham.Sum(x => x.SoTienPhat);

            ViewBag.SoViPhamCoTienPhat = danhSachViPham
                .Count(x => x.SoTienPhat > 0);

            return View(danhSachViPham);
        }

        public IActionResult DoanhThu(int? thang, int? nam, string? loaiHoaDon)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int thangLoc = thang ?? DateTime.Today.Month;
            int namLoc = nam ?? DateTime.Today.Year;

            if (thangLoc < 1 || thangLoc > 12)
            {
                thangLoc = DateTime.Today.Month;
            }

            if (namLoc < 2000 || namLoc > 2100)
            {
                namLoc = DateTime.Today.Year;
            }

            var query = _context.HoaDon
                .Where(x =>
                    x.Thang == thangLoc &&
                    x.Nam == namLoc);

            if (!string.IsNullOrWhiteSpace(loaiHoaDon))
            {
                loaiHoaDon = loaiHoaDon.Trim();
                query = query.Where(x => x.LoaiHoaDon == loaiHoaDon);
            }

            var danhSachHoaDon = query
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            var danhSachSinhVien = _context.SinhVien.ToList();
            var danhSachTaiKhoan = _context.TaiKhoan.ToList();
            var danhSachPhong = _context.PhongO.ToList();
            var danhSachThanhToan = _context.ThanhToan.ToList();

            var hoaDonDaThanhToan = danhSachHoaDon
                .Where(x => x.TrangThai == "Đã thanh toán")
                .ToList();

            var hoaDonChuaThu = danhSachHoaDon
                .Where(x =>
                    x.TrangThai == "Chưa thanh toán" ||
                    x.TrangThai == "Chờ xác nhận" ||
                    x.TrangThai == "Chờ thu tiền mặt")
                .ToList();

            var hoaDonChoGui = danhSachHoaDon
                .Where(x => x.TrangThai == "Chờ gửi")
                .ToList();

            ViewBag.Thang = thangLoc;
            ViewBag.Nam = namLoc;
            ViewBag.LoaiHoaDon = loaiHoaDon ?? "";

            ViewBag.SinhVien = danhSachSinhVien;
            ViewBag.TaiKhoan = danhSachTaiKhoan;
            ViewBag.PhongO = danhSachPhong;
            ViewBag.ThanhToan = danhSachThanhToan;

            ViewBag.TongHoaDon = danhSachHoaDon.Count;
            ViewBag.TongDoanhThuDaThu = hoaDonDaThanhToan.Sum(x => x.TongTien);
            ViewBag.TongTienChuaThu = hoaDonChuaThu.Sum(x => x.TongTien);
            ViewBag.TongTienChoGui = hoaDonChoGui.Sum(x => x.TongTien);

            ViewBag.DoanhThuTienPhong = hoaDonDaThanhToan
                .Where(x => x.LoaiHoaDon == "Tiền phòng" || x.LoaiHoaDon == "Nội trú")
                .Sum(x => x.TongTien);

            ViewBag.DoanhThuDichVu = hoaDonDaThanhToan
                .Where(x => x.LoaiHoaDon == "Dịch vụ cá nhân")
                .Sum(x => x.TongTien);

            ViewBag.DoanhThuViPham = hoaDonDaThanhToan
                .Where(x => x.LoaiHoaDon == "Vi phạm")
                .Sum(x => x.TongTien);

            ViewBag.DoanhThuDienNuoc = hoaDonDaThanhToan
                .Where(x => x.LoaiHoaDon == "Điện nước")
                .Sum(x => x.TongTien);

            return View(danhSachHoaDon);
        }
    }
}
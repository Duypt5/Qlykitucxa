using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class HoaDonController : Controller
    {
        private readonly KtxDbContext _context;

        public HoaDonController(KtxDbContext context)
        {
            _context = context;
        }

        private SinhVien? LaySinhVienDangNhap()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            if (maTaiKhoan == null || maQuyen != 2)
            {
                return null;
            }

            return _context.SinhVien.FirstOrDefault(x => x.MaTaiKhoan == maTaiKhoan);
        }

        public IActionResult Index(int? thang, int? nam)
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null)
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

            var danhSachHoaDon = _context.HoaDon
                .Where(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.Nam == namLoc &&
                    (x.Thang == 0 || x.Thang == thangLoc) &&
                    x.TrangThai != "Chờ gửi" &&
                    x.TrangThai != "Nháp")
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            ViewBag.Thang = thangLoc;
            ViewBag.Nam = namLoc;
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.ThanhToan = _context.ThanhToan.ToList();
            ViewBag.TongTienTatCa = danhSachHoaDon.Sum(x => x.TongTien);
            ViewBag.TongTienChuaThanhToan = danhSachHoaDon
                .Where(x => x.TrangThai == "Chưa thanh toán")
                .Sum(x => x.TongTien);

            return View(danhSachHoaDon);
        }

        public IActionResult ChiTiet(int id)
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x =>
                x.MaHoaDon == id &&
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai != "Chờ gửi" &&
                x.TrangThai != "Nháp");

            if (hoaDon == null)
            {
                TempData["Loi"] = "Không tìm thấy hóa đơn hoặc hóa đơn chưa được gửi cho bạn.";
                return RedirectToAction("Index");
            }

            var chiTiet = _context.ChiTietHoaDon
                .Where(x => x.MaHoaDon == id)
                .ToList();

            ViewBag.HoaDon = hoaDon;
            ViewBag.Phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hoaDon.MaPhong);
            ViewBag.ThanhToan = _context.ThanhToan
                .Where(x => x.MaHoaDon == hoaDon.MaHoaDon)
                .OrderByDescending(x => x.NgayThanhToan)
                .FirstOrDefault();

            return View(chiTiet);
        }

        [HttpGet]
        public IActionResult ThanhToan(int id)
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x =>
                x.MaHoaDon == id &&
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai != "Chờ gửi" &&
                x.TrangThai != "Nháp");

            if (hoaDon == null)
            {
                TempData["Loi"] = "Không tìm thấy hóa đơn hoặc hóa đơn chưa được gửi cho bạn.";
                return RedirectToAction("Index");
            }

            if (hoaDon.TrangThai == "Đã thanh toán")
            {
                TempData["Loi"] = "Hóa đơn này đã được thanh toán.";
                return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
            }

            if (hoaDon.TrangThai == "Chờ xác nhận")
            {
                TempData["Loi"] = "Bạn đã gửi thanh toán chuyển khoản. Vui lòng chờ admin xác nhận.";
                return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
            }

            if (hoaDon.TrangThai == "Chờ thu tiền mặt")
            {
                TempData["Loi"] = "Bạn đã chọn thanh toán tiền mặt. Vui lòng chờ admin thu tiền và xác nhận.";
                return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
            }

            if (hoaDon.TrangThai != "Chưa thanh toán")
            {
                TempData["Loi"] = "Hóa đơn này hiện không thể thanh toán.";
                return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
            }

            ViewBag.Phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hoaDon.MaPhong);
            return View(hoaDon);
        }

        [HttpPost]
        public IActionResult ThanhToan(int maHoaDon, string hinhThucThanhToan, string ghiChu, IFormFile? fileMinhChung)
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x =>
                x.MaHoaDon == maHoaDon &&
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai != "Chờ gửi" &&
                x.TrangThai != "Nháp");

            if (hoaDon == null)
            {
                TempData["Loi"] = "Không tìm thấy hóa đơn hoặc hóa đơn chưa được gửi cho bạn.";
                return RedirectToAction("Index");
            }

            if (hoaDon.TrangThai != "Chưa thanh toán")
            {
                TempData["Loi"] = "Hóa đơn này hiện không thể thanh toán.";
                return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
            }

            hinhThucThanhToan = hinhThucThanhToan?.Trim() ?? "";
            if (hinhThucThanhToan != "Chuyển khoản" && hinhThucThanhToan != "Tiền mặt")
            {
                TempData["Loi"] = "Vui lòng chọn hình thức thanh toán hợp lệ.";
                return RedirectToAction("ThanhToan", new { id = maHoaDon });
            }

            string? duongDanMinhChung = null;

            if (hinhThucThanhToan == "Chuyển khoản")
            {
                if (fileMinhChung == null || fileMinhChung.Length == 0)
                {
                    TempData["Loi"] = "Thanh toán chuyển khoản cần upload ảnh minh chứng.";
                    return RedirectToAction("ThanhToan", new { id = maHoaDon });
                }

                if (fileMinhChung.Length > 5 * 1024 * 1024)
                {
                    TempData["Loi"] = "Ảnh minh chứng không được vượt quá 5MB.";
                    return RedirectToAction("ThanhToan", new { id = maHoaDon });
                }

                var duoiFile = Path.GetExtension(fileMinhChung.FileName).ToLower();
                var duoiHopLe = new List<string> { ".jpg", ".jpeg", ".png", ".webp" };

                if (!duoiHopLe.Contains(duoiFile))
                {
                    TempData["Loi"] = "Minh chứng chỉ được dùng ảnh .jpg, .jpeg, .png, .webp.";
                    return RedirectToAction("ThanhToan", new { id = maHoaDon });
                }

                var contentTypesHopLe = new List<string> { "image/jpeg", "image/png", "image/webp" };
                if (!contentTypesHopLe.Contains(fileMinhChung.ContentType))
                {
                    TempData["Loi"] = "File upload không đúng định dạng ảnh.";
                    return RedirectToAction("ThanhToan", new { id = maHoaDon });
                }

                var thuMuc = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "thanh-toan");
                if (!Directory.Exists(thuMuc))
                {
                    Directory.CreateDirectory(thuMuc);
                }

                var tenFile = Guid.NewGuid().ToString() + duoiFile;
                var duongDanLuu = Path.Combine(thuMuc, tenFile);

                using (var stream = new FileStream(duongDanLuu, FileMode.Create))
                {
                    fileMinhChung.CopyTo(stream);
                }

                duongDanMinhChung = "/images/thanh-toan/" + tenFile;
            }

            var trangThaiMoi = hinhThucThanhToan == "Chuyển khoản" ? "Chờ xác nhận" : "Chờ thu tiền mặt";

            var thanhToan = new ThanhToan
            {
                MaHoaDon = hoaDon.MaHoaDon,
                NgayThanhToan = DateTime.Now,
                SoTien = hoaDon.TongTien,
                HinhThucThanhToan = hinhThucThanhToan,
                GhiChu = ghiChu,
                TrangThai = trangThaiMoi,
                MinhChungThanhToan = duongDanMinhChung
            };

            _context.ThanhToan.Add(thanhToan);
            hoaDon.TrangThai = trangThaiMoi;
            _context.SaveChanges();

            TempData["ThanhCong"] = trangThaiMoi == "Chờ xác nhận"
                ? "Gửi thanh toán chuyển khoản thành công. Vui lòng chờ admin xác nhận."
                : "Bạn đã chọn thanh toán tiền mặt. Vui lòng chờ admin thu tiền và xác nhận.";

            return RedirectToAction("Index", new { thang = hoaDon.Thang == 0 ? DateTime.Today.Month : hoaDon.Thang, nam = hoaDon.Nam });
        }
    }
}

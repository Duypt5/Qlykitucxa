using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace QuanLyKyTucXa.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly KtxDbContext _context;

        public TaiKhoanController(KtxDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string email, string matKhau)
        {
            email = email?.Trim() ?? "";
            matKhau = matKhau ?? "";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                TempData["Loi"] = "Vui lòng nhập đầy đủ email và mật khẩu.";
                return View();
            }

            var taiKhoan = _context.TaiKhoan
                .FirstOrDefault(x => x.Email == email && x.TrangThai == true);

            if (taiKhoan == null || !KiemTraMatKhau(matKhau, taiKhoan.MatKhau))
            {
                TempData["Loi"] = "Email hoặc mật khẩu không đúng.";
                return View();
            }

            if (!LaMatKhauDaBam(taiKhoan.MatKhau))
            {
                taiKhoan.MatKhau = BamMatKhau(matKhau);
                _context.SaveChanges();
            }

            HttpContext.Session.SetInt32("MaTaiKhoan", taiKhoan.MaTaiKhoan);
            HttpContext.Session.SetString("HoTen", taiKhoan.HoTen ?? "");
            HttpContext.Session.SetInt32("MaQuyen", taiKhoan.MaQuyen);

            if (taiKhoan.MaQuyen == 1)
            {
                return RedirectToAction("Index", "QuanTri");
            }

            if (taiKhoan.MaQuyen == 2)
            {
                return RedirectToAction("Index", "SinhVien");
            }

            if (taiKhoan.MaQuyen == 3)
            {
                return RedirectToAction("Index", "NhanVien");
            }

            return RedirectToAction("DangNhap");
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap", "TaiKhoan");
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(
            string hoTen,
            string email,
            string matKhau,
            string nhapLaiMatKhau,
            string soDienThoai,
            string maSoSinhVien,
            string gioiTinh,
            DateTime? ngaySinh,
            string lop,
            string khoa,
            string diaChi)
        {
            hoTen = hoTen?.Trim() ?? "";
            email = email?.Trim() ?? "";
            matKhau = matKhau ?? "";
            nhapLaiMatKhau = nhapLaiMatKhau ?? "";
            soDienThoai = soDienThoai?.Trim() ?? "";
            maSoSinhVien = maSoSinhVien?.Trim() ?? "";
            gioiTinh = gioiTinh?.Trim() ?? "";
            lop = lop?.Trim() ?? "";
            khoa = khoa?.Trim() ?? "";
            diaChi = diaChi?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                ViewBag.Loi = "Vui lòng nhập họ tên.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ViewBag.Loi = "Email không hợp lệ.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu phải có ít nhất 6 ký tự.";
                return View();
            }

            if (matKhau != nhapLaiMatKhau)
            {
                ViewBag.Loi = "Mật khẩu nhập lại không khớp.";
                return View();
            }

            if (!Regex.IsMatch(soDienThoai, @"^[0-9]{10}$"))
            {
                ViewBag.Loi = "Số điện thoại phải có đúng 10 chữ số.";
                return View();
            }

            if (!Regex.IsMatch(maSoSinhVien, @"^[1-9][0-9]{9}$"))
            {
                ViewBag.Loi = "Mã số sinh viên phải gồm đúng 10 chữ số và không được bắt đầu bằng 0.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(gioiTinh))
            {
                ViewBag.Loi = "Vui lòng chọn giới tính.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(lop))
            {
                ViewBag.Loi = "Vui lòng nhập lớp.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(khoa))
            {
                ViewBag.Loi = "Vui lòng nhập khoa.";
                return View();
            }

            if (_context.TaiKhoan.Any(x => x.Email == email))
            {
                ViewBag.Loi = "Email này đã được sử dụng.";
                return View();
            }

            if (_context.TaiKhoan.Any(x => x.SoDienThoai == soDienThoai))
            {
                ViewBag.Loi = "Số điện thoại này đã được sử dụng.";
                return View();
            }

            if (_context.SinhVien.Any(x => x.MaSoSinhVien == maSoSinhVien))
            {
                ViewBag.Loi = "Mã số sinh viên này đã tồn tại.";
                return View();
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var taiKhoan = new TaiKhoan
                {
                    HoTen = hoTen,
                    Email = email,
                    MatKhau = BamMatKhau(matKhau),
                    SoDienThoai = soDienThoai,
                    MaQuyen = 2,
                    TrangThai = true,
                    NgayTao = DateTime.Now
                };

                _context.TaiKhoan.Add(taiKhoan);
                _context.SaveChanges();

                var sinhVien = new SinhVien
                {
                    MaTaiKhoan = taiKhoan.MaTaiKhoan,
                    MaSoSinhVien = maSoSinhVien,
                    GioiTinh = gioiTinh,
                    NgaySinh = ngaySinh,
                    Lop = lop,
                    Khoa = khoa,
                    DiaChi = diaChi
                };

                _context.SinhVien.Add(sinhVien);
                _context.SaveChanges();

                transaction.Commit();

                TempData["ThanhCong"] = "Đăng ký tài khoản thành công. Bạn có thể đăng nhập ngay bây giờ.";
                return RedirectToAction("DangNhap");
            }
            catch (DbUpdateException)
            {
                transaction.Rollback();
                ViewBag.Loi = "Không thể đăng ký. Email, số điện thoại hoặc mã sinh viên có thể đã tồn tại.";
                return View();
            }
            catch
            {
                transaction.Rollback();
                ViewBag.Loi = "Có lỗi xảy ra khi đăng ký tài khoản. Vui lòng thử lại.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult QuenMatKhau()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult QuenMatKhau(
            string email,
            string soDienThoai,
            string maSoSinhVien,
            string matKhauMoi,
            string nhapLaiMatKhauMoi)
        {
            email = email?.Trim() ?? "";
            soDienThoai = soDienThoai?.Trim() ?? "";
            maSoSinhVien = maSoSinhVien?.Trim() ?? "";
            matKhauMoi = matKhauMoi ?? "";
            nhapLaiMatKhauMoi = nhapLaiMatKhauMoi ?? "";

            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ViewBag.Loi = "Email không hợp lệ.";
                return View();
            }

            if (!Regex.IsMatch(soDienThoai, @"^[0-9]{10}$"))
            {
                ViewBag.Loi = "Số điện thoại phải có đúng 10 chữ số.";
                return View();
            }

            if (!Regex.IsMatch(maSoSinhVien, @"^[1-9][0-9]{9}$"))
            {
                ViewBag.Loi = "Mã số sinh viên phải gồm đúng 10 chữ số và không được bắt đầu bằng 0.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }

            if (matKhauMoi != nhapLaiMatKhauMoi)
            {
                ViewBag.Loi = "Mật khẩu nhập lại không khớp.";
                return View();
            }

            var taiKhoan = _context.TaiKhoan
                .FirstOrDefault(x =>
                    x.Email == email &&
                    x.SoDienThoai == soDienThoai &&
                    x.TrangThai == true);

            if (taiKhoan == null)
            {
                ViewBag.Loi = "Thông tin xác minh không đúng. Vui lòng kiểm tra lại email và số điện thoại.";
                return View();
            }

            if (taiKhoan.MaQuyen != 2)
            {
                ViewBag.Loi = "Chức năng quên mật khẩu này chỉ áp dụng cho tài khoản sinh viên.";
                return View();
            }

            var sinhVien = _context.SinhVien.FirstOrDefault(x =>
                x.MaTaiKhoan == taiKhoan.MaTaiKhoan &&
                x.MaSoSinhVien == maSoSinhVien);

            if (sinhVien == null)
            {
                ViewBag.Loi = "Mã số sinh viên không khớp với tài khoản này.";
                return View();
            }

            taiKhoan.MatKhau = BamMatKhau(matKhauMoi);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Đặt lại mật khẩu thành công. Bạn có thể đăng nhập bằng mật khẩu mới.";
            return RedirectToAction("DangNhap");
        }

        public IActionResult KhongCoQuyen()
        {
            return View();
        }

        private static bool LaMatKhauDaBam(string matKhauDaLuu)
        {
            return !string.IsNullOrWhiteSpace(matKhauDaLuu) && matKhauDaLuu.StartsWith("PBKDF2$");
        }

        private static string BamMatKhau(string matKhau)
        {
            const int soLanLap = 100000;
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                matKhau,
                salt,
                soLanLap,
                HashAlgorithmName.SHA256);

            byte[] hash = pbkdf2.GetBytes(32);

            return "PBKDF2$" + soLanLap + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        private static bool KiemTraMatKhau(string matKhauNhap, string matKhauDaLuu)
        {
            if (string.IsNullOrWhiteSpace(matKhauDaLuu))
            {
                return false;
            }

            if (!LaMatKhauDaBam(matKhauDaLuu))
            {
                return matKhauNhap == matKhauDaLuu;
            }

            try
            {
                string[] parts = matKhauDaLuu.Split('$');

                if (parts.Length != 4)
                {
                    return false;
                }

                int soLanLap = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] hashDaLuu = Convert.FromBase64String(parts[3]);

                using var pbkdf2 = new Rfc2898DeriveBytes(
                    matKhauNhap,
                    salt,
                    soLanLap,
                    HashAlgorithmName.SHA256);

                byte[] hashNhap = pbkdf2.GetBytes(32);

                return CryptographicOperations.FixedTimeEquals(hashNhap, hashDaLuu);
            }
            catch
            {
                return false;
            }
        }
    }
}
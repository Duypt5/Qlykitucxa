using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;
using System.Text.RegularExpressions;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLySinhVienController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLySinhVienController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult Index(int? thang, int? nam, bool tatCa = false)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int thangLoc = thang ?? DateTime.Today.Month;
            int namLoc = nam ?? DateTime.Today.Year;

            var danhSachSinhVien = _context.SinhVien.ToList();
            var danhSachDangKy = _context.DangKyNoiTru.ToList();

            if (!tatCa)
            {
                var maSinhVienCoDangKyTrongThang = danhSachDangKy
                    .Where(x => x.NgayTao.Month == thangLoc && x.NgayTao.Year == namLoc)
                    .Select(x => x.MaSinhVien)
                    .Distinct() //laoij bỏ sv trùng 
                    .ToList();

                var maSinhVienCoHopDong = _context.HopDongNoiTru
                    .Where(x => x.TrangThai == "Đang hiệu lực")
                    .Select(x => x.MaSinhVien)
                    .Distinct()
                    .ToList();
                //lọc
                danhSachSinhVien = danhSachSinhVien
                    .Where(x =>
                        maSinhVienCoDangKyTrongThang.Contains(x.MaSinhVien) ||
                        maSinhVienCoHopDong.Contains(x.MaSinhVien))
                    .ToList();
            }

            ViewBag.Thang = thangLoc;
            ViewBag.Nam = namLoc;
            ViewBag.TatCa = tatCa;

            NapViewBag();

            return View(danhSachSinhVien);
        }

        [HttpGet]
        public IActionResult Sua(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == id);

            if (sinhVien == null)
            {
                return NotFound();
            }

            var taiKhoan = _context.TaiKhoan.FirstOrDefault(x => x.MaTaiKhoan == sinhVien.MaTaiKhoan);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            ViewBag.TaiKhoan = taiKhoan;

            return View(sinhVien);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sua(
            int maSinhVien,
            string hoTen,
            string email,
            string soDienThoai,
            string maSoSinhVien,
            string gioiTinh,
            DateTime? ngaySinh,
            string lop,
            string khoa,
            string diaChi,
            bool trangThai)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == maSinhVien);

            if (sinhVien == null)
            {
                return NotFound();
            }

            var taiKhoan = _context.TaiKhoan.FirstOrDefault(x => x.MaTaiKhoan == sinhVien.MaTaiKhoan);

            if (taiKhoan == null)
            {
                return NotFound();
            }

            hoTen = hoTen == null ? "" : hoTen.Trim();
            email = email == null ? "" : email.Trim();
            soDienThoai = soDienThoai == null ? "" : soDienThoai.Trim();
            maSoSinhVien = maSoSinhVien == null ? "" : maSoSinhVien.Trim();
            gioiTinh = gioiTinh == null ? "" : gioiTinh.Trim();
            lop = lop == null ? "" : lop.Trim();
            khoa = khoa == null ? "" : khoa.Trim();
            diaChi = diaChi == null ? "" : diaChi.Trim();

            KiemTraDuLieuSinhVien(
                maSinhVien,
                taiKhoan.MaTaiKhoan,
                hoTen,
                email,
                soDienThoai,
                maSoSinhVien,
                gioiTinh,
                ngaySinh,
                lop,
                khoa,
                diaChi
            );

            if (!ModelState.IsValid)
            {
                ViewBag.TaiKhoan = taiKhoan;
                return View(sinhVien);
            }

            taiKhoan.HoTen = hoTen;
            taiKhoan.Email = email;
            taiKhoan.SoDienThoai = soDienThoai;
            taiKhoan.TrangThai = trangThai;

            sinhVien.MaSoSinhVien = maSoSinhVien;
            sinhVien.GioiTinh = gioiTinh;
            sinhVien.NgaySinh = ngaySinh;
            sinhVien.Lop = lop;
            sinhVien.Khoa = khoa;
            sinhVien.DiaChi = diaChi;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật thông tin sinh viên thành công.";

            return RedirectToAction("Index", new
            {
                tatCa = true
            });
        }

        private void KiemTraDuLieuSinhVien(
            int maSinhVienDangSua,
            int maTaiKhoanDangSua,
            string hoTen,
            string email,
            string soDienThoai,
            string maSoSinhVien,
            string gioiTinh,
            DateTime? ngaySinh,
            string lop,
            string khoa,
            string diaChi)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                ModelState.AddModelError("", "Vui lòng nhập họ tên sinh viên.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "Vui lòng nhập email.");
            }
            else if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ModelState.AddModelError("", "Email không hợp lệ.");
            }
            else
            {
                var trungEmail = _context.TaiKhoan.Any(x =>
                    x.Email == email &&
                    x.MaTaiKhoan != maTaiKhoanDangSua);

                if (trungEmail)
                {
                    ModelState.AddModelError("", "Email này đã được sử dụng bởi tài khoản khác.");
                }
            }

            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                ModelState.AddModelError("", "Vui lòng nhập số điện thoại.");
            }
            else if (!Regex.IsMatch(soDienThoai, @"^0\d{9}$"))
            {
                ModelState.AddModelError("", "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
            }

            if (string.IsNullOrWhiteSpace(maSoSinhVien))
            {
                ModelState.AddModelError("", "Vui lòng nhập mã số sinh viên.");
            }
            else if (!Regex.IsMatch(maSoSinhVien, @"^[1-9]\d{9}$"))
            {
                ModelState.AddModelError("", "Mã số sinh viên phải gồm đúng 10 chữ số và không được bắt đầu bằng 0.");
            }
            else
            {
                var trungMaSinhVien = _context.SinhVien.Any(x =>
                    x.MaSoSinhVien == maSoSinhVien &&
                    x.MaSinhVien != maSinhVienDangSua);

                if (trungMaSinhVien)
                {
                    ModelState.AddModelError("", "Mã số sinh viên này đã tồn tại.");
                }
            }

            var gioiTinhHopLe = new List<string>
            {
                "Nam",
                "Nữ",
                "Khác"
            };

            if (string.IsNullOrWhiteSpace(gioiTinh) || !gioiTinhHopLe.Contains(gioiTinh))
            {
                ModelState.AddModelError("", "Giới tính không hợp lệ.");
            }

            if (ngaySinh == null)
            {
                ModelState.AddModelError("", "Vui lòng chọn ngày sinh.");
            }
            else if (ngaySinh.Value.Date >= DateTime.Today)
            {
                ModelState.AddModelError("", "Ngày sinh không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(lop))
            {
                ModelState.AddModelError("", "Vui lòng nhập lớp.");
            }

            if (string.IsNullOrWhiteSpace(khoa))
            {
                ModelState.AddModelError("", "Vui lòng nhập khoa.");
            }

            if (string.IsNullOrWhiteSpace(diaChi))
            {
                ModelState.AddModelError("", "Vui lòng nhập địa chỉ.");
            }
        }

        private void NapViewBag()
        {
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.DangKyNoiTru = _context.DangKyNoiTru.ToList();
            ViewBag.DotDangKy = _context.DotDangKy.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.HopDongNoiTru = _context.HopDongNoiTru.ToList();
            ViewBag.HoaDon = _context.HoaDon.ToList();
        }
    }
}
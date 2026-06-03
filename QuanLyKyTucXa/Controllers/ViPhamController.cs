using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class ViPhamController : Controller
    {
        private readonly KtxDbContext _context;

        public ViPhamController(KtxDbContext context)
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

        public IActionResult Index()
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.ViPham
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayViPham)
                .ToList();

            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();

            ViewBag.HoaDon = _context.HoaDon
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .ToList();

            ViewBag.ChiTietHoaDon = _context.ChiTietHoaDon.ToList();

            return View(danhSach);
        }
    }
}
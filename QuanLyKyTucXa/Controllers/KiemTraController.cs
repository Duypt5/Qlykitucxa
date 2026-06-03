using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class KiemTraController : Controller
    {
        private readonly KtxDbContext _context;

        public KiemTraController(KtxDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var soTaiKhoan = _context.TaiKhoan.Count();
            var soSinhVien = _context.SinhVien.Count();
            var soPhong = _context.PhongO.Count();

            ViewBag.SoTaiKhoan = soTaiKhoan;
            ViewBag.SoSinhVien = soSinhVien;
            ViewBag.SoPhong = soPhong;

            return View();
        }
    }
}
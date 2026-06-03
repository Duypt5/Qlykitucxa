using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class NhanVienController : Controller
    {
        private readonly KtxDbContext _context;

        public NhanVienController(KtxDbContext context)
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

            if (maQuyen != 3)
            {
                return RedirectToAction("KhongCoQuyen", "TaiKhoan");
            }

            ViewBag.HoTen = HttpContext.Session.GetString("HoTen");
            ViewBag.SoKhaiBaoHuHong = _context.KhaiBaoHuHong.Count(x => x.TrangThai == "Chờ xử lý");
            ViewBag.SoYeuCauChuyenPhong = _context.YeuCauChuyenPhong.Count(x => x.TrangThai == "Chờ duyệt");

            return View();
        }
    }
}
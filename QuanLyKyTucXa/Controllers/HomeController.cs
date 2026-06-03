using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class HomeController : Controller
    {
        private readonly KtxDbContext _context;

        public HomeController(KtxDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            ViewBag.MaTaiKhoan = maTaiKhoan;
            ViewBag.MaQuyen = maQuyen;

            var homNay = DateTime.Today;

            ViewBag.DotDangMo = _context.DotDangKy
                .Where(x =>
                    x.DangMo == true &&
                    x.NgayBatDau <= homNay &&
                    x.NgayKetThuc >= homNay)
                .OrderBy(x => x.NgayKetThuc)
                .ToList();

            ViewBag.PhongConCho = _context.PhongO
                .Where(x =>
                    x.TrangThai != "Bảo trì" &&
                    x.SoLuongHienTai < x.SucChua)
                .OrderBy(x => x.MaKhuNha)
                .ThenBy(x => x.TenPhong)
                .ToList();

            ViewBag.KhuNha = _context.KhuNha.ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyKhaiBaoHuHongController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyKhaiBaoHuHongController(KtxDbContext context)
        {

            _context = context;
        }

        private bool KiemTraAdminHoacNhanVien()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && (maQuyen == 1 || maQuyen == 3);
        }

        public IActionResult Index()
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.KhaiBaoHuHong
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapViewBag();

            return View(danhSach);
        }

        public IActionResult ChoXuLy()
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.KhaiBaoHuHong
                .Where(x => x.TrangThai == "Chờ xử lý")
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapViewBag();

            return View("Index", danhSach);
        }

        [HttpGet]
        public IActionResult XuLy(int id)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (id <= 0)
            {
                TempData["Loi"] = "Mã khai báo không hợp lệ.";
                return RedirectToAction("Index");
            }

            var khaiBao = _context.KhaiBaoHuHong.FirstOrDefault(x => x.MaKhaiBao == id);

            if (khaiBao == null)
            {
                TempData["Loi"] = "Không tìm thấy khai báo hư hỏng.";
                return RedirectToAction("Index");
            }

            NapViewBag();

            return View(khaiBao);
        }

        [HttpPost]
        public IActionResult XacNhanDaXuLy(int id)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (id <= 0)
            {
                TempData["Loi"] = "Mã khai báo không hợp lệ.";
                return RedirectToAction("Index");
            }

            var khaiBao = _context.KhaiBaoHuHong.FirstOrDefault(x => x.MaKhaiBao == id);

            if (khaiBao == null)
            {
                TempData["Loi"] = "Không tìm thấy khai báo hư hỏng.";
                return RedirectToAction("Index");
            }

            khaiBao.TrangThai = "Đã xử lý";
            khaiBao.GhiChuQuanLy = string.IsNullOrWhiteSpace(khaiBao.GhiChuQuanLy)
                ? "Đã xử lý xong khai báo hư hỏng."
                : khaiBao.GhiChuQuanLy;
            khaiBao.NgayXuLy = DateTime.Now;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã xác nhận xử lý xong khai báo.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult XuLy(int maKhaiBao, string trangThai, string ghiChuQuanLy)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maKhaiBao <= 0)
            {
                TempData["Loi"] = "Mã khai báo không hợp lệ.";
                return RedirectToAction("Index");
            }

            trangThai = trangThai?.Trim() ?? "";
            ghiChuQuanLy = ghiChuQuanLy?.Trim() ?? "";

            var cacTrangThaiHopLe = new List<string>
            {
                "Chờ xử lý",
                "Đang xử lý",
                "Đã xử lý",
                "Từ chối"
            };

            if (!cacTrangThaiHopLe.Contains(trangThai))
            {
                TempData["Loi"] = "Trạng thái xử lý không hợp lệ.";
                return RedirectToAction("XuLy", new { id = maKhaiBao });
            }

            if (trangThai == "Từ chối" && string.IsNullOrWhiteSpace(ghiChuQuanLy))
            {
                TempData["Loi"] = "Vui lòng nhập lý do từ chối.";
                return RedirectToAction("XuLy", new { id = maKhaiBao });
            }

            var khaiBao = _context.KhaiBaoHuHong.FirstOrDefault(x => x.MaKhaiBao == maKhaiBao);

            if (khaiBao == null)
            {
                TempData["Loi"] = "Không tìm thấy khai báo hư hỏng.";
                return RedirectToAction("Index");
            }

            khaiBao.TrangThai = trangThai;
            khaiBao.GhiChuQuanLy = ghiChuQuanLy;

            if (trangThai == "Đã xử lý" || trangThai == "Từ chối")
            {
                khaiBao.NgayXuLy = DateTime.Now;
            }
            else
            {
                khaiBao.NgayXuLy = null;
            }

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật xử lý khai báo hư hỏng thành công.";
            return RedirectToAction("Index");
        }

        private void NapViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.ThietBi = _context.ThietBi.ToList();
        }
    }
}
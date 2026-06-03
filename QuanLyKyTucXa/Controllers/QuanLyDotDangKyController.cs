using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyDotDangKyController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyDotDangKyController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult Index()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.DotDangKy
                .OrderByDescending(x => x.NgayBatDau)
                .ToList();

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var model = new DotDangKy
            {
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(1),
                DangMo = true
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Tao(DotDangKy model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            KiemTraDuLieu(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DotDangKy.Add(model);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Thêm đợt đăng ký thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Sua(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x => x.MaDotDangKy == id);

            if (dot == null)
            {
                return NotFound();
            }

            return View(dot);
        }

        [HttpPost]
        public IActionResult Sua(DotDangKy model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x => x.MaDotDangKy == model.MaDotDangKy);

            if (dot == null)
            {
                return NotFound();
            }

            KiemTraDuLieu(model);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            dot.TieuDe = model.TieuDe;
            dot.LoaiDot = model.LoaiDot;
            dot.NgayBatDau = model.NgayBatDau;
            dot.NgayKetThuc = model.NgayKetThuc;
            dot.DangMo = model.DangMo;
            dot.MoTa = model.MoTa;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật đợt đăng ký thành công.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DongDot(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x => x.MaDotDangKy == id);

            if (dot == null)
            {
                return NotFound();
            }

            dot.DangMo = false;
            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã đóng đợt đăng ký.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MoDot(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x => x.MaDotDangKy == id);

            if (dot == null)
            {
                return NotFound();
            }

            dot.DangMo = true;
            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã mở lại đợt đăng ký.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Xoa(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x => x.MaDotDangKy == id);

            if (dot == null)
            {
                return NotFound();
            }

            var coDuLieuLienQuan =
                _context.DangKyNoiTru.Any(x => x.MaDotDangKy == id) ||
                _context.GiaHanHopDong.Any(x => x.MaDotDangKy == id);

            if (coDuLieuLienQuan)
            {
                TempData["Loi"] = "Không thể xóa đợt này vì đã có đơn đăng ký hoặc yêu cầu gia hạn liên quan.";
                return RedirectToAction("Index");
            }

            _context.DotDangKy.Remove(dot);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Xóa đợt đăng ký thành công.";

            return RedirectToAction("Index");
        }

        private void KiemTraDuLieu(DotDangKy model)
        {
            if (string.IsNullOrWhiteSpace(model.TieuDe))
            {
                ModelState.AddModelError("", "Vui lòng nhập tiêu đề đợt đăng ký.");
            }

            var loaiHopLe = new List<string>
            {
                "Đăng ký mới",
                "Gia hạn"
            };

            if (string.IsNullOrWhiteSpace(model.LoaiDot) || !loaiHopLe.Contains(model.LoaiDot))
            {
                ModelState.AddModelError("", "Loại đợt không hợp lệ.");
            }

            if (model.NgayKetThuc < model.NgayBatDau)
            {
                ModelState.AddModelError("", "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
            }
        }
    }
}
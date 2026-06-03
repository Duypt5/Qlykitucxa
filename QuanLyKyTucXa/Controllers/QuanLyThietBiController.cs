using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyThietBiController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyThietBiController(KtxDbContext context)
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

            var danhSach = _context.ThietBi
                .OrderBy(x => x.TenThietBi)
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

            return View();
        }

        [HttpPost]
        public IActionResult Tao(ThietBi model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (string.IsNullOrWhiteSpace(model.TenThietBi))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên thiết bị.");
            }
            
            var trungTen = _context.ThietBi.Any(x => x.TenThietBi == model.TenThietBi);

            if (trungTen)
            {
                ModelState.AddModelError("", "Tên thiết bị đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.ThietBi.Add(model);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Thêm thiết bị thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Sua(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var thietBi = _context.ThietBi.FirstOrDefault(x => x.MaThietBi == id);

            if (thietBi == null)
            {
                return NotFound();
            }

            return View(thietBi);
        }

        [HttpPost]
        public IActionResult Sua(ThietBi model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var thietBi = _context.ThietBi.FirstOrDefault(x => x.MaThietBi == model.MaThietBi);

            if (thietBi == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(model.TenThietBi))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên thiết bị.");
            }

            var trungTen = _context.ThietBi.Any(x =>
                x.TenThietBi == model.TenThietBi &&
                x.MaThietBi != model.MaThietBi);

            if (trungTen)
            {
                ModelState.AddModelError("", "Tên thiết bị đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            thietBi.TenThietBi = model.TenThietBi;
            thietBi.MoTa = model.MoTa;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật thiết bị thành công.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Xoa(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var thietBi = _context.ThietBi.FirstOrDefault(x => x.MaThietBi == id);

            if (thietBi == null)
            {
                return NotFound();
            }

            var coLienQuan =
                _context.ThietBiTrongPhong.Any(x => x.MaThietBi == id) ||
                _context.KhaiBaoHuHong.Any(x => x.MaThietBi == id);

            if (coLienQuan)
            {
                TempData["Loi"] = "Không thể xóa thiết bị vì đã được phân bổ vào phòng hoặc có khai báo hư hỏng liên quan.";
                return RedirectToAction("Index");
            }

            _context.ThietBi.Remove(thietBi);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Xóa thiết bị thành công.";

            return RedirectToAction("Index");
        }

        public IActionResult PhanBo()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.ThietBiTrongPhong
                .OrderBy(x => x.MaPhong)
                .ToList();

            NapViewBagPhanBo();

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult ThemPhanBo()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            NapDropdownPhanBo();

            var model = new ThietBiTrongPhong
            {
                SoLuong = 1,
                TrangThai = "Tốt"
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult ThemPhanBo(ThietBiTrongPhong model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            KiemTraPhanBo(model);

            var daTonTai = _context.ThietBiTrongPhong.Any(x =>
                x.MaPhong == model.MaPhong &&
                x.MaThietBi == model.MaThietBi);

            if (daTonTai)
            {
                ModelState.AddModelError("", "Thiết bị này đã được phân bổ trong phòng. Hãy sửa số lượng thay vì thêm mới.");
            }

            if (!ModelState.IsValid)
            {
                NapDropdownPhanBo();
                return View(model);
            }

            _context.ThietBiTrongPhong.Add(model);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Phân bổ thiết bị vào phòng thành công.";

            return RedirectToAction("PhanBo");
        }

        [HttpGet]
        public IActionResult SuaPhanBo(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phanBo = _context.ThietBiTrongPhong.FirstOrDefault(x => x.MaThietBiTrongPhong == id);

            if (phanBo == null)
            {
                return NotFound();
            }

            NapDropdownPhanBo();

            return View(phanBo);
        }

        [HttpPost]
        public IActionResult SuaPhanBo(ThietBiTrongPhong model)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phanBo = _context.ThietBiTrongPhong.FirstOrDefault(x => x.MaThietBiTrongPhong == model.MaThietBiTrongPhong);

            if (phanBo == null)
            {
                return NotFound();
            }

            KiemTraPhanBo(model);

            if (!ModelState.IsValid)
            {
                NapDropdownPhanBo();
                return View(model);
            }

            phanBo.MaPhong = model.MaPhong;
            phanBo.MaThietBi = model.MaThietBi;
            phanBo.SoLuong = model.SoLuong;
            phanBo.TrangThai = model.TrangThai;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật phân bổ thiết bị thành công.";

            return RedirectToAction("PhanBo");
        }

        [HttpPost]
        public IActionResult XoaPhanBo(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phanBo = _context.ThietBiTrongPhong.FirstOrDefault(x => x.MaThietBiTrongPhong == id);

            if (phanBo == null)
            {
                return NotFound();
            }

            _context.ThietBiTrongPhong.Remove(phanBo);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Xóa phân bổ thiết bị thành công.";

            return RedirectToAction("PhanBo");
        }

        private void NapViewBagPhanBo()
        {
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.ThietBi = _context.ThietBi.ToList();
        }

        private void NapDropdownPhanBo()
        {
            ViewBag.MaPhong = new SelectList(_context.PhongO.OrderBy(x => x.TenPhong).ToList(), "MaPhong", "TenPhong");
            ViewBag.MaThietBi = new SelectList(_context.ThietBi.OrderBy(x => x.TenThietBi).ToList(), "MaThietBi", "TenThietBi");
        }

        private void KiemTraPhanBo(ThietBiTrongPhong model)
        {
            if (model.MaPhong <= 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn phòng.");
            }

            if (model.MaThietBi <= 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn thiết bị.");
            }

            if (model.SoLuong <= 0)
            {
                ModelState.AddModelError("", "Số lượng phải lớn hơn 0.");
            }

            var trangThaiHopLe = new List<string>
            {
                "Tốt",
                "Hư hỏng",
                "Đang sửa",
                "Mất"
            };

            if (string.IsNullOrWhiteSpace(model.TrangThai) || !trangThaiHopLe.Contains(model.TrangThai))
            {
                ModelState.AddModelError("", "Trạng thái thiết bị không hợp lệ.");
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class KhaiBaoHuHongController : Controller
    {
        private readonly KtxDbContext _context;

        public KhaiBaoHuHongController(KtxDbContext context)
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

        private HopDongNoiTru? LayHopDongHienTai(int maSinhVien)
        {
            return _context.HopDongNoiTru
                .Where(x => x.MaSinhVien == maSinhVien && x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();
        }

        public IActionResult Index()
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.KhaiBaoHuHong
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.ThietBi = _context.ThietBi.ToList();

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hopDong = LayHopDongHienTai(sinhVien.MaSinhVien);

            if (hopDong == null)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên không thể khai báo hư hỏng.";
                return RedirectToAction("Index");
            }

            NapDropdownThietBiTheoPhong(hopDong.MaPhong);

            ViewBag.HopDong = hopDong;
            ViewBag.Phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);

            return View();
        }

        [HttpPost]
        public IActionResult Tao(KhaiBaoHuHong model)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hopDong = LayHopDongHienTai(sinhVien.MaSinhVien);

            if (hopDong == null)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(model.TieuDe))
            {
                ModelState.AddModelError("", "Vui lòng nhập tiêu đề khai báo.");
            }

            if (string.IsNullOrWhiteSpace(model.NoiDung))
            {
                ModelState.AddModelError("", "Vui lòng nhập nội dung mô tả hư hỏng.");
            }

            if (!ModelState.IsValid)
            {
                NapDropdownThietBiTheoPhong(hopDong.MaPhong);
                ViewBag.HopDong = hopDong;
                ViewBag.Phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);
                return View(model);
            }

            var khaiBao = new KhaiBaoHuHong
            {
                MaSinhVien = sinhVien.MaSinhVien,
                MaPhong = hopDong.MaPhong,
                MaThietBi = model.MaThietBi,
                TieuDe = model.TieuDe,
                NoiDung = model.NoiDung,
                TrangThai = "Chờ xử lý",
                NgayTao = DateTime.Now
            };

            _context.KhaiBaoHuHong.Add(khaiBao);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Gửi khai báo hư hỏng thành công.";

            return RedirectToAction("Index");
        }

        private void NapDropdownThietBiTheoPhong(int maPhong)
        {
            var danhSach = (
                from tbp in _context.ThietBiTrongPhong
                join tb in _context.ThietBi on tbp.MaThietBi equals tb.MaThietBi
                where tbp.MaPhong == maPhong
                select new
                {
                    tb.MaThietBi,
                    HienThi = tb.TenThietBi + " - Số lượng: " + tbp.SoLuong
                }
            ).ToList();

            ViewBag.MaThietBi = new SelectList(danhSach, "MaThietBi", "HienThi");
        }
    }
}
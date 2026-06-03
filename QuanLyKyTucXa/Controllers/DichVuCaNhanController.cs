using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class DichVuCaNhanController : Controller
    {
        private readonly KtxDbContext _context;

        public DichVuCaNhanController(KtxDbContext context)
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

            var danhSach = _context.DangKyDichVuCaNhan
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayDangKy)
                .ToList();

            ViewBag.DichVu = _context.DichVu
                .Where(x => x.LoaiDichVu == "Cá nhân")
                .ToList();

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

            var coHopDong = _context.HopDongNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Đang hiệu lực" &&
                x.NgayBatDau <= DateTime.Today &&
                x.NgayKetThuc >= DateTime.Today);

            if (!coHopDong)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên chưa thể đăng ký dịch vụ.";
                return RedirectToAction("Index");
            }

            NapDropdownDichVu();

            return View();
        }

        [HttpPost]
        public IActionResult Tao(int maDichVu)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var coHopDong = _context.HopDongNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Đang hiệu lực" &&
                x.NgayBatDau <= DateTime.Today &&
                x.NgayKetThuc >= DateTime.Today);

            if (!coHopDong)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên chưa thể đăng ký dịch vụ.";
                return RedirectToAction("Index");
            }

            if (maDichVu <= 0)
            {
                TempData["Loi"] = "Vui lòng chọn dịch vụ.";
                return RedirectToAction("Tao");
            }

            var dichVu = _context.DichVu.FirstOrDefault(x =>
                x.MaDichVu == maDichVu &&
                x.LoaiDichVu == "Cá nhân" &&
                x.DangSuDung == true);

            if (dichVu == null)
            {
                TempData["Loi"] = "Dịch vụ không hợp lệ hoặc đã ngừng sử dụng.";
                return RedirectToAction("Tao");
            }

            var daDangKy = _context.DangKyDichVuCaNhan.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.MaDichVu == maDichVu &&
                (
                    x.TrangThai == "Chờ duyệt" ||
                    x.TrangThai == "Đang sử dụng"
                ));

            if (daDangKy)
            {
                TempData["Loi"] = "Bạn đã đăng ký dịch vụ này hoặc đang chờ duyệt.";
                return RedirectToAction("Index");
            }

            var dangKy = new DangKyDichVuCaNhan
            {
                MaSinhVien = sinhVien.MaSinhVien,
                MaDichVu = maDichVu,
                NgayDangKy = DateTime.Now,
                TrangThai = "Chờ duyệt"
            };

            _context.DangKyDichVuCaNhan.Add(dangKy);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Gửi yêu cầu đăng ký dịch vụ thành công. Vui lòng chờ admin duyệt.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Huy(int id)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dangKy = _context.DangKyDichVuCaNhan.FirstOrDefault(x =>
                x.MaDangKyDichVu == id &&
                x.MaSinhVien == sinhVien.MaSinhVien);

            if (dangKy == null)
            {
                return NotFound();
            }

            if (dangKy.TrangThai == "Đang sử dụng" || dangKy.TrangThai == "Chờ duyệt")
            {
                dangKy.TrangThai = "Đã hủy";
                _context.SaveChanges();

                TempData["ThanhCong"] = "Hủy dịch vụ thành công.";
            }
            else
            {
                TempData["Loi"] = "Dịch vụ này không thể hủy.";
            }

            return RedirectToAction("Index");
        }

        private void NapDropdownDichVu()
        {
            var danhSach = _context.DichVu
                .Where(x =>
                    x.LoaiDichVu == "Cá nhân" &&
                    x.DangSuDung == true)
                .OrderBy(x => x.TenDichVu)
                .Select(x => new
                {
                    x.MaDichVu,
                    HienThi = x.TenDichVu
                              + " - "
                              + x.DonGia.ToString("N0")
                              + " đ / "
                              + x.DonViTinh
                })
                .ToList();

            ViewBag.MaDichVu = new SelectList(
                danhSach,
                "MaDichVu",
                "HienThi"
            );
        }
    }
}
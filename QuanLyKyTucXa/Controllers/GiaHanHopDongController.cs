using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class GiaHanHopDongController : Controller
    {
        private readonly KtxDbContext _context;

        public GiaHanHopDongController(KtxDbContext context)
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

            var hopDong = _context.HopDongNoiTru
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien && x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();

            var danhSachGiaHan = _context.GiaHanHopDong
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            ViewBag.HopDong = hopDong;
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.DotDangKy = _context.DotDangKy.ToList();

            return View(danhSachGiaHan);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hopDong = _context.HopDongNoiTru
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien && x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();

            if (hopDong == null)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên không thể gia hạn.";
                return RedirectToAction("Index");
            }

            var daCoYeuCauChoDuyet = _context.GiaHanHopDong.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoYeuCauChoDuyet)
            {
                TempData["Loi"] = "Bạn đã có một yêu cầu gia hạn đang chờ duyệt.";
                return RedirectToAction("Index");
            }

            NapDuLieuDropdown();

            var model = new GiaHanHopDong
            {
                MaHopDong = hopDong.MaHopDong,
                MaSinhVien = sinhVien.MaSinhVien,
                NgayKetThucMoi = hopDong.NgayKetThuc.AddYears(1)
            };

            ViewBag.HopDong = hopDong;
            ViewBag.Phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);

            return View(model);
        }

        [HttpPost]
        public IActionResult Tao(GiaHanHopDong model)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hopDong = _context.HopDongNoiTru.FirstOrDefault(x =>
                x.MaHopDong == model.MaHopDong &&
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Đang hiệu lực");

            if (hopDong == null)
            {
                ModelState.AddModelError("", "Không tìm thấy hợp đồng đang hiệu lực.");
            }

            var dotGiaHan = _context.DotDangKy.FirstOrDefault(x =>
                x.MaDotDangKy == model.MaDotDangKy &&
                x.LoaiDot == "Gia hạn" &&
                x.DangMo == true &&
                x.NgayBatDau <= DateTime.Today &&
                x.NgayKetThuc >= DateTime.Today);

            if (dotGiaHan == null)
            {
                ModelState.AddModelError("", "Đợt gia hạn không hợp lệ hoặc đã đóng.");
            }

            // Gia hạn hợp đồng bắt buộc là 1 năm.
            // Không lấy ngày sinh viên tự sửa từ form, luôn tính theo hợp đồng hiện tại.
            if (hopDong != null)
            {
                model.NgayKetThucMoi = hopDong.NgayKetThuc.AddYears(1);
            }

            var daCoYeuCauChoDuyet = _context.GiaHanHopDong.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoYeuCauChoDuyet)
            {
                ModelState.AddModelError("", "Bạn đã có một yêu cầu gia hạn đang chờ duyệt.");
            }

            if (!ModelState.IsValid)
            {
                NapDuLieuDropdown();
                ViewBag.HopDong = hopDong;
                ViewBag.Phong = hopDong == null ? null : _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);
                return View(model);
            }

            var giaHan = new GiaHanHopDong
            {
                MaHopDong = hopDong!.MaHopDong,
                MaSinhVien = sinhVien.MaSinhVien,
                MaDotDangKy = model.MaDotDangKy,
                NgayKetThucMoi = hopDong!.NgayKetThuc.AddYears(1),
                LyDo = model.LyDo,
                TrangThai = "Chờ duyệt",
                NgayTao = DateTime.Now
            };

            _context.GiaHanHopDong.Add(giaHan);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Gửi yêu cầu gia hạn hợp đồng thành công.";

            return RedirectToAction("Index");
        }

        private void NapDuLieuDropdown()
        {
            var danhSachDot = _context.DotDangKy
                .Where(x =>
                    x.LoaiDot == "Gia hạn" &&
                    x.DangMo == true &&
                    x.NgayBatDau <= DateTime.Today &&
                    x.NgayKetThuc >= DateTime.Today)
                .OrderByDescending(x => x.NgayBatDau)
                .ToList();

            ViewBag.MaDotDangKy = new SelectList(danhSachDot, "MaDotDangKy", "TieuDe");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class DangKyNoiTruController : Controller
    {
        private readonly KtxDbContext _context;

        public DangKyNoiTruController(KtxDbContext context)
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

            var danhSach = _context.DangKyNoiTru
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            ViewBag.SinhVien = sinhVien;
            ViewBag.DotDangKy = _context.DotDangKy.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao(int? maPhong)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var daCoHopDong = _context.HopDongNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Đang hiệu lực");

            if (daCoHopDong)
            {
                TempData["Loi"] = "Bạn đã có hợp đồng nội trú đang hiệu lực, không cần đăng ký mới.";
                return RedirectToAction("Index", "SinhVien");
            }

            var daCoDonChoDuyet = _context.DangKyNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoDonChoDuyet)
            {
                TempData["Loi"] = "Bạn đã có một đơn đăng ký đang chờ duyệt.";
                return RedirectToAction("Index", "SinhVien");
            }

            NapDuLieuDropdown(sinhVien);

            var model = new DangKyNoiTru
            {
                MaSinhVien = sinhVien.MaSinhVien,
                NgayTao = DateTime.Now,
                TrangThai = "Chờ duyệt"
            };

            if (maPhong != null)
            {
                var phong = _context.PhongO.FirstOrDefault(x =>
                    x.MaPhong == maPhong &&
                    x.SoLuongHienTai < x.SucChua &&
                    x.TrangThai != "Bảo trì" &&
                    (
                        string.IsNullOrEmpty(x.GioiTinhPhong) ||
                        x.GioiTinhPhong == "Khác" ||
                        x.GioiTinhPhong == sinhVien.GioiTinh
                    ));

                if (phong != null)
                {
                    model.MaPhongMuonO = phong.MaPhong;
                    ViewBag.PhongDaChon = phong;
                    ViewBag.KhuNhaDaChon = _context.KhuNha.FirstOrDefault(x => x.MaKhuNha == phong.MaKhuNha);
                }
                else
                {
                    TempData["Loi"] = "Phòng bạn chọn không hợp lệ, đã đầy, đang bảo trì hoặc không phù hợp giới tính.";
                    return RedirectToAction("Index", "SinhVien");
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Tao(DangKyNoiTru model)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var daCoHopDong = _context.HopDongNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Đang hiệu lực");

            if (daCoHopDong)
            {
                ModelState.AddModelError("", "Bạn đã có hợp đồng nội trú đang hiệu lực.");
            }

            var daCoDonChoDuyet = _context.DangKyNoiTru.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoDonChoDuyet)
            {
                ModelState.AddModelError("", "Bạn đã có một đơn đăng ký đang chờ duyệt.");
            }

            var dot = _context.DotDangKy.FirstOrDefault(x =>
                x.MaDotDangKy == model.MaDotDangKy &&
                x.LoaiDot == "Đăng ký mới" &&
                x.DangMo == true &&
                x.NgayBatDau <= DateTime.Today &&
                x.NgayKetThuc >= DateTime.Today);

            if (dot == null)
            {
                ModelState.AddModelError("", "Đợt đăng ký không hợp lệ hoặc đã đóng.");
            }

            var phong = _context.PhongO.FirstOrDefault(x =>
                x.MaPhong == model.MaPhongMuonO &&
                x.SoLuongHienTai < x.SucChua &&
                x.TrangThai != "Bảo trì" &&
                (
                    string.IsNullOrEmpty(x.GioiTinhPhong) ||
                    x.GioiTinhPhong == "Khác" ||
                    x.GioiTinhPhong == sinhVien.GioiTinh
                ));

            if (phong == null)
            {
                ModelState.AddModelError("", "Phòng không hợp lệ, đã đầy, đang bảo trì hoặc không phù hợp giới tính.");
            }

            if (string.IsNullOrWhiteSpace(model.LyDo))
            {
                ModelState.AddModelError("", "Vui lòng nhập lý do đăng ký nội trú.");
            }

            if (!ModelState.IsValid)
            {
                NapDuLieuDropdown(sinhVien);

                if (phong != null)
                {
                    ViewBag.PhongDaChon = phong;
                    ViewBag.KhuNhaDaChon = _context.KhuNha.FirstOrDefault(x => x.MaKhuNha == phong.MaKhuNha);
                }

                return View(model);
            }

            var dangKy = new DangKyNoiTru
            {
                MaSinhVien = sinhVien.MaSinhVien,
                MaDotDangKy = model.MaDotDangKy,
                MaPhongMuonO = model.MaPhongMuonO,
                LyDo = model.LyDo,
                TrangThai = "Chờ duyệt",
                NgayTao = DateTime.Now
            };

            _context.DangKyNoiTru.Add(dangKy);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Gửi đơn đăng ký nội trú thành công. Vui lòng chờ quản lý duyệt.";

            return RedirectToAction("Index", "SinhVien");
        }

        private void NapDuLieuDropdown(SinhVien sinhVien)
        {
            var danhSachDot = _context.DotDangKy
                .Where(x =>
                    x.LoaiDot == "Đăng ký mới" &&
                    x.DangMo == true &&
                    x.NgayBatDau <= DateTime.Today &&
                    x.NgayKetThuc >= DateTime.Today)
                .OrderByDescending(x => x.NgayBatDau)
                .ToList();

            var danhSachPhong = _context.PhongO
                .Where(x =>
                    x.SoLuongHienTai < x.SucChua &&
                    x.TrangThai != "Bảo trì" &&
                    (
                        string.IsNullOrEmpty(x.GioiTinhPhong) ||
                        x.GioiTinhPhong == "Khác" ||
                        x.GioiTinhPhong == sinhVien.GioiTinh
                    ))
                .OrderBy(x => x.TenPhong)
                .Select(x => new
                {
                    x.MaPhong,
                    HienThi = x.TenPhong
                        + " - "
                        + (x.GioiTinhPhong ?? "Không phân loại")
                        + " - Còn "
                        + (x.SucChua - x.SoLuongHienTai)
                        + " chỗ - "
                        + x.GiaPhongThang.ToString("N0")
                        + " đ/năm"
                })
                .ToList();

            ViewBag.MaDotDangKy = new SelectList(danhSachDot, "MaDotDangKy", "TieuDe");
            ViewBag.MaPhongMuonO = new SelectList(danhSachPhong, "MaPhong", "HienThi");
        }
    }
}
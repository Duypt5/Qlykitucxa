using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class ChuyenPhongController : Controller
    {
        private readonly KtxDbContext _context;

        public ChuyenPhongController(KtxDbContext context)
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

            var danhSach = _context.YeuCauChuyenPhong
                .Where(x => x.MaSinhVien == sinhVien.MaSinhVien)
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            ViewBag.PhongO = _context.PhongO.ToList();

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

            var hopDongHienTai = _context.HopDongNoiTru
                .Where(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();

            if (hopDongHienTai == null)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên không thể yêu cầu chuyển phòng.";
                return RedirectToAction("Index");
            }

            var phongHienTai = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDongHienTai.MaPhong);

            if (phongHienTai == null)
            {
                TempData["Loi"] = "Không tìm thấy phòng hiện tại của bạn.";
                return RedirectToAction("Index");
            }

            var daCoYeuCauChoDuyet = _context.YeuCauChuyenPhong.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoYeuCauChoDuyet)
            {
                TempData["Loi"] = "Bạn đang có yêu cầu chuyển phòng chờ duyệt, không thể gửi thêm yêu cầu mới.";
                return RedirectToAction("Index");
            }

            NapDropdownPhongMuonChuyen(phongHienTai, sinhVien);

            ViewBag.PhongHienTai = phongHienTai;
            ViewBag.HopDongHienTai = hopDongHienTai;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Tao(int maPhongMuonChuyen, string lyDo)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hopDongHienTai = _context.HopDongNoiTru
                .Where(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();

            if (hopDongHienTai == null)
            {
                TempData["Loi"] = "Bạn chưa có hợp đồng nội trú đang hiệu lực nên không thể yêu cầu chuyển phòng.";
                return RedirectToAction("Index");
            }

            var phongHienTai = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDongHienTai.MaPhong);

            if (phongHienTai == null)
            {
                TempData["Loi"] = "Không tìm thấy phòng hiện tại của bạn.";
                return RedirectToAction("Index");
            }

            var phongMuonChuyen = _context.PhongO.FirstOrDefault(x => x.MaPhong == maPhongMuonChuyen);

            if (phongMuonChuyen == null)
            {
                TempData["Loi"] = "Vui lòng chọn phòng muốn chuyển.";
                return RedirectToAction("Tao");
            }

            if (phongMuonChuyen.MaPhong == phongHienTai.MaPhong)
            {
                TempData["Loi"] = "Bạn đang ở phòng này, vui lòng chọn phòng khác.";
                return RedirectToAction("Tao");
            }

            if (phongMuonChuyen.TrangThai == "Bảo trì")
            {
                TempData["Loi"] = "Phòng muốn chuyển đang bảo trì.";
                return RedirectToAction("Tao");
            }

            if (phongMuonChuyen.SoLuongHienTai >= phongMuonChuyen.SucChua)
            {
                TempData["Loi"] = "Phòng muốn chuyển đã đầy.";
                return RedirectToAction("Tao");
            }

            if (phongMuonChuyen.GiaPhongThang != phongHienTai.GiaPhongThang)
            {
                TempData["Loi"] = "Chỉ được chuyển sang phòng có cùng giá phòng năm với phòng hiện tại.";
                return RedirectToAction("Tao");
            }

            if (phongMuonChuyen.GioiTinhPhong != "Khác" &&
                phongMuonChuyen.GioiTinhPhong != sinhVien.GioiTinh)
            {
                TempData["Loi"] = "Phòng muốn chuyển không phù hợp với giới tính của bạn.";
                return RedirectToAction("Tao");
            }

            if (string.IsNullOrWhiteSpace(lyDo))
            {
                TempData["Loi"] = "Vui lòng nhập lý do chuyển phòng.";
                return RedirectToAction("Tao");
            }

            var daCoYeuCauChoDuyet = _context.YeuCauChuyenPhong.Any(x =>
                x.MaSinhVien == sinhVien.MaSinhVien &&
                x.TrangThai == "Chờ duyệt");

            if (daCoYeuCauChoDuyet)
            {
                TempData["Loi"] = "Bạn đang có yêu cầu chuyển phòng chờ duyệt.";
                return RedirectToAction("Index");
            }

            var yeuCau = new YeuCauChuyenPhong
            {
                MaSinhVien = sinhVien.MaSinhVien,
                MaPhongHienTai = phongHienTai.MaPhong,
                MaPhongMuonChuyen = phongMuonChuyen.MaPhong,
                LyDo = lyDo.Trim(),
                TrangThai = "Chờ duyệt",
                GhiChuQuanLy = "",
                NgayTao = DateTime.Now,
                NgayXuLy = null
            };

            _context.YeuCauChuyenPhong.Add(yeuCau);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Gửi yêu cầu chuyển phòng thành công. Vui lòng chờ quản trị viên duyệt.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Huy(int id)
        {
            var sinhVien = LaySinhVienDangNhap();

            if (sinhVien == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var yeuCau = _context.YeuCauChuyenPhong.FirstOrDefault(x =>
                x.MaYeuCau == id &&
                x.MaSinhVien == sinhVien.MaSinhVien);

            if (yeuCau == null)
            {
                return NotFound();
            }

            if (yeuCau.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ có thể hủy yêu cầu đang chờ duyệt.";
                return RedirectToAction("Index");
            }

            yeuCau.TrangThai = "Đã hủy";
            yeuCau.NgayXuLy = DateTime.Now;
            yeuCau.GhiChuQuanLy = "Sinh viên tự hủy yêu cầu.";

            _context.SaveChanges();

            TempData["ThanhCong"] = "Hủy yêu cầu chuyển phòng thành công.";

            return RedirectToAction("Index");
        }

        private void NapDropdownPhongMuonChuyen(PhongO phongHienTai, SinhVien sinhVien)
        {
            var danhSachPhong = _context.PhongO
                .Where(x =>
                    x.MaPhong != phongHienTai.MaPhong &&
                    x.TrangThai != "Bảo trì" &&
                    x.SoLuongHienTai < x.SucChua &&
                    x.GiaPhongThang == phongHienTai.GiaPhongThang &&
                    (x.GioiTinhPhong == "Khác" || x.GioiTinhPhong == sinhVien.GioiTinh))
                .OrderBy(x => x.TenPhong)
                .Select(x => new
                {
                    x.MaPhong,
                    HienThi = x.TenPhong
                        + " - "
                        + x.LoaiPhong
                        + " - còn "
                        + (x.SucChua - x.SoLuongHienTai)
                        + " chỗ - "
                        + x.GiaPhongThang.ToString("N0")
                        + " đ/năm"
                })
                .ToList();

            ViewBag.MaPhongMuonChuyen = new SelectList(
                danhSachPhong,
                "MaPhong",
                "HienThi"
            );
        }
    }
}
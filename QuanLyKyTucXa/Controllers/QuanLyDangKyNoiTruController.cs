using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyDangKyNoiTruController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyDangKyNoiTruController(KtxDbContext context)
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

            CapNhatHopDongHetHanVaSoLuongPhong();

            var danhSach = _context.DangKyNoiTru
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapViewBag();
            return View(danhSach);
        }

        public IActionResult ChoDuyet()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            CapNhatHopDongHetHanVaSoLuongPhong();

            var danhSach = _context.DangKyNoiTru
                .Where(x => x.TrangThai == "Chờ duyệt")
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapViewBag();
            return View("Index", danhSach);
        }

        [HttpGet]
        public IActionResult Duyet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (id <= 0)
            {
                TempData["Loi"] = "Mã đơn đăng ký không hợp lệ.";
                return RedirectToAction("Index");
            }

            var don = _context.DangKyNoiTru.FirstOrDefault(x => x.MaDangKy == id);
            if (don == null)
            {
                TempData["Loi"] = "Không tìm thấy đơn đăng ký nội trú.";
                return RedirectToAction("Index");
            }

            if (don.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ đơn đang chờ duyệt mới được duyệt.";
                return RedirectToAction("Index");
            }

            ViewBag.SinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == don.MaSinhVien);
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.Phong = don.MaPhongMuonO == null ? null : _context.PhongO.FirstOrDefault(x => x.MaPhong == don.MaPhongMuonO.Value);

            return View(don);
        }

        [HttpPost]
        public IActionResult Duyet(int maDangKy, DateTime ngayBatDau, DateTime ngayKetThuc, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maDangKy <= 0)
            {
                TempData["Loi"] = "Mã đơn đăng ký không hợp lệ.";
                return RedirectToAction("Index");
            }

            // Hệ thống quy định hợp đồng nội trú bắt buộc là 1 năm.
            // Admin chỉ chọn ngày bắt đầu, ngày kết thúc luôn tự động = ngày bắt đầu + 1 năm.
            ngayBatDau = ngayBatDau.Date;
            ngayKetThuc = ngayBatDau.AddYears(1);

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                CapNhatHopDongHetHanVaSoLuongPhong();

                var don = _context.DangKyNoiTru.FirstOrDefault(x => x.MaDangKy == maDangKy);
                if (don == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy đơn đăng ký nội trú.";
                    return RedirectToAction("Index");
                }

                if (don.TrangThai != "Chờ duyệt")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Đơn này đã được xử lý trước đó.";
                    return RedirectToAction("Index");
                }

                var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == don.MaSinhVien);
                if (sinhVien == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy sinh viên.";
                    return RedirectToAction("Index");
                }

                if (don.MaPhongMuonO == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Đơn đăng ký chưa chọn phòng.";
                    return RedirectToAction("Index");
                }

                var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == don.MaPhongMuonO.Value);
                if (phong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy phòng sinh viên đăng ký.";
                    return RedirectToAction("Index");
                }

                if (phong.TrangThai == "Bảo trì")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Phòng đang bảo trì, không thể duyệt.";
                    return RedirectToAction("Index");
                }

                var daCoHopDong = _context.HopDongNoiTru.Any(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.TrangThai == "Đang hiệu lực" &&
                    x.NgayBatDau <= DateTime.Today &&
                    x.NgayKetThuc >= DateTime.Today);

                if (daCoHopDong)
                {
                    don.TrangThai = "Từ chối";
                    don.GhiChuQuanLy = "Sinh viên đã có hợp đồng nội trú đang hiệu lực nên không thể đăng ký thêm.";
                    don.NgayDuyet = DateTime.Now;
                    _context.SaveChanges();
                    transaction.Commit();
                    TempData["Loi"] = "Sinh viên đã có hợp đồng nội trú. Hệ thống đã từ chối đơn và lưu lý do.";
                    return RedirectToAction("Index");
                }

                phong.SoLuongHienTai = _context.HopDongNoiTru.Count(x =>
                    x.MaPhong == phong.MaPhong &&
                    x.TrangThai == "Đang hiệu lực" &&
                    x.NgayBatDau <= DateTime.Today &&
                    x.NgayKetThuc >= DateTime.Today);

                if (phong.SoLuongHienTai >= phong.SucChua)
                {
                    don.TrangThai = "Từ chối";
                    don.GhiChuQuanLy = "Phòng sinh viên đăng ký đã đủ số lượng, không thể duyệt.";
                    don.NgayDuyet = DateTime.Now;
                    phong.TrangThai = "Đã đầy";
                    _context.SaveChanges();
                    transaction.Commit();
                    TempData["Loi"] = "Phòng đã đầy. Hệ thống đã từ chối đơn và lưu lý do.";
                    return RedirectToAction("Index");
                }

                var hopDong = new HopDongNoiTru
                {
                    MaSinhVien = sinhVien.MaSinhVien,
                    MaPhong = phong.MaPhong,
                    NgayBatDau = ngayBatDau,
                    NgayKetThuc = ngayKetThuc,
                    TrangThai = "Đang hiệu lực",
                    NgayTao = DateTime.Now
                };

                _context.HopDongNoiTru.Add(hopDong);

                don.TrangThai = "Đã duyệt";
                don.GhiChuQuanLy = string.IsNullOrWhiteSpace(ghiChuQuanLy)
                    ? "Duyệt đăng ký nội trú. Vui lòng tạo hóa đơn và gửi cho sinh viên."
                    : ghiChuQuanLy.Trim();
                don.NgayDuyet = DateTime.Now;

                phong.SoLuongHienTai++;
                if (phong.TrangThai != "Bảo trì")
                {
                    phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua ? "Đã đầy" : "Còn chỗ";
                }

                _context.SaveChanges();
                transaction.Commit();

                TempData["ThanhCong"] = "Duyệt đăng ký nội trú thành công. Bước tiếp theo: bấm Tạo hóa đơn, sau đó vào Quản lý hóa đơn để Gửi HĐ cho sinh viên.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể duyệt đơn: " + ex.Message;
                return RedirectToAction("Duyet", new { id = maDangKy });
            }
        }

        [HttpGet]
        public IActionResult TuChoi(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var don = _context.DangKyNoiTru.FirstOrDefault(x => x.MaDangKy == id);
            if (don == null)
            {
                return NotFound();
            }

            return View(don);
        }

        [HttpPost]
        public IActionResult TuChoi(int maDangKy, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var don = _context.DangKyNoiTru.FirstOrDefault(x => x.MaDangKy == maDangKy);
            if (don == null)
            {
                return NotFound();
            }

            ghiChuQuanLy = ghiChuQuanLy?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(ghiChuQuanLy))
            {
                TempData["Loi"] = "Vui lòng nhập lý do từ chối.";
                return RedirectToAction("TuChoi", new { id = maDangKy });
            }

            if (don.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Đơn này đã được xử lý trước đó.";
                return RedirectToAction("Index");
            }

            don.TrangThai = "Từ chối";
            don.GhiChuQuanLy = ghiChuQuanLy;
            don.NgayDuyet = DateTime.Now;
            _context.SaveChanges();

            TempData["ThanhCong"] = "Từ chối đơn đăng ký thành công. Sinh viên có thể xem lý do.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult TaoHoaDonNoiTru(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var don = _context.DangKyNoiTru.FirstOrDefault(x => x.MaDangKy == id);
                if (don == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy đơn đăng ký.";
                    return RedirectToAction("Index");
                }

                if (don.TrangThai != "Đã duyệt")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Chỉ đơn đã duyệt mới được tạo hóa đơn.";
                    return RedirectToAction("Index");
                }

                var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == don.MaSinhVien);
                if (sinhVien == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy sinh viên.";
                    return RedirectToAction("Index");
                }

                if (don.MaPhongMuonO == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Đơn không có phòng muốn ở.";
                    return RedirectToAction("Index");
                }

                var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == don.MaPhongMuonO.Value);
                if (phong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy phòng.";
                    return RedirectToAction("Index");
                }

                // Hóa đơn nội trú/tiền phòng thu theo năm.
                // Quy ước Thang = 0 nghĩa là hóa đơn cả năm.
                int thang = 0;
                int nam = DateTime.Today.Year;

                var daCoHoaDonNoiTru = _context.HoaDon.Any(x =>
                    x.MaSinhVien == sinhVien.MaSinhVien &&
                    x.Thang == 0 &&
                    x.Nam == nam &&
                    (x.LoaiHoaDon == "Nội trú" || x.LoaiHoaDon == "Tiền phòng"));

                if (daCoHoaDonNoiTru)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Sinh viên này đã có hóa đơn nội trú/tiền phòng trong năm hiện tại.";
                    return RedirectToAction("Index");
                }

                var hoaDon = new HoaDon
                {
                    MaSinhVien = sinhVien.MaSinhVien,
                    MaPhong = phong.MaPhong,
                    Thang = thang,
                    Nam = nam,
                    TienPhong = phong.GiaPhongThang,
                    TienDichVu = 0,
                    TienPhat = 0,
                    LoaiHoaDon = "Nội trú",
                    TrangThai = "Chờ gửi",
                    NgayTao = DateTime.Now
                };

                _context.HoaDon.Add(hoaDon);
                _context.SaveChanges();

                _context.ChiTietHoaDon.Add(new ChiTietHoaDon
                {
                    MaHoaDon = hoaDon.MaHoaDon,
                    NoiDung = "Hóa đơn nội trú cả năm " + nam + " - Phòng " + phong.TenPhong,
                    SoLuong = 1,
                    DonGia = phong.GiaPhongThang
                });

                don.GhiChuQuanLy = "Đã tạo hóa đơn nội trú. Hóa đơn đang Chờ gửi, admin cần vào Quản lý hóa đơn để gửi cho sinh viên.";

                _context.SaveChanges();
                transaction.Commit();

                TempData["ThanhCong"] = "Tạo hóa đơn nội trú cả năm thành công. Hãy vào Quản lý hóa đơn và bấm Gửi HĐ để sinh viên thấy.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể tạo hóa đơn nội trú: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        private void NapViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.DotDangKy = _context.DotDangKy.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.HoaDon = _context.HoaDon.ToList();
            ViewBag.HopDongNoiTru = _context.HopDongNoiTru.ToList();
        }

        private void CapNhatHopDongHetHanVaSoLuongPhong()
        {
            var homNay = DateTime.Today;

            var hopDongHetHan = _context.HopDongNoiTru
                .Where(x => x.TrangThai == "Đang hiệu lực" && x.NgayKetThuc < homNay)
                .ToList();

            foreach (var hopDong in hopDongHetHan)
            {
                hopDong.TrangThai = "Hết hiệu lực";
            }

            var danhSachPhong = _context.PhongO.ToList();
            foreach (var phong in danhSachPhong)
            {
                phong.SoLuongHienTai = _context.HopDongNoiTru.Count(x =>
                    x.MaPhong == phong.MaPhong &&
                    x.TrangThai == "Đang hiệu lực" &&
                    x.NgayBatDau <= homNay &&
                    x.NgayKetThuc >= homNay);

                if (phong.TrangThai != "Bảo trì")
                {
                    phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua ? "Đã đầy" : "Còn chỗ";
                }
            }

            _context.SaveChanges();
        }
    }
}

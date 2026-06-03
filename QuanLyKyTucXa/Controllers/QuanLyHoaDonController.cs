using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyHoaDonController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyHoaDonController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult Index(int? thang, int? nam, string? loaiHoaDon, string? trangThai)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            CapNhatHopDongHetHanVaSoLuongPhong();

            var query = _context.HoaDon.AsQueryable();

            if (thang != null && thang >= 1 && thang <= 12)
            {
                query = query.Where(x => x.Thang == thang.Value);
            }

            if (nam != null && nam >= 2000 && nam <= 2100)
            {
                query = query.Where(x => x.Nam == nam.Value);
            }

            if (!string.IsNullOrWhiteSpace(loaiHoaDon))
            {
                loaiHoaDon = loaiHoaDon.Trim();
                query = query.Where(x => x.LoaiHoaDon == loaiHoaDon);
            }

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                trangThai = trangThai.Trim();
                query = query.Where(x => x.TrangThai == trangThai);
            }

            var danhSach = query
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .ThenByDescending(x => x.NgayTao)
                .ToList();

            NapDuLieuViewBag();

            ViewBag.ThangDangChon = thang;
            ViewBag.NamDangChon = nam;
            ViewBag.LoaiHoaDonDangChon = loaiHoaDon ?? "";
            ViewBag.TrangThaiDangChon = trangThai ?? "";

            ViewBag.TongSoHoaDon = danhSach.Count;
            ViewBag.TongTien = danhSach.Sum(x => x.TongTien);

            ViewBag.TongChuaThanhToan = danhSach
                .Where(x => x.TrangThai == "Chưa thanh toán")
                .Sum(x => x.TongTien);

            ViewBag.TongChoXacNhan = danhSach
                .Where(x =>
                    x.TrangThai == "Chờ xác nhận" ||
                    x.TrangThai == "Chờ thu tiền mặt")
                .Sum(x => x.TongTien);

            ViewBag.TongDaThanhToan = danhSach
                .Where(x => x.TrangThai == "Đã thanh toán")
                .Sum(x => x.TongTien);

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            NapDropdownSinhVien();
            ViewBag.Nam = DateTime.Today.Year;

            return View();
        }

        [HttpPost]
        public IActionResult Tao(int maSinhVien, int nam)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maSinhVien <= 0)
            {
                TempData["Loi"] = "Vui lòng chọn sinh viên.";
                return RedirectToAction("Tao");
            }

            if (nam < 2020 || nam > 2100)
            {
                TempData["Loi"] = "Năm không hợp lệ.";
                return RedirectToAction("Tao");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                CapNhatHopDongHetHanVaSoLuongPhong();

                var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == maSinhVien);

                if (sinhVien == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy sinh viên.";
                    return RedirectToAction("Tao");
                }

                var daCoHoaDonTienPhong = _context.HoaDon.Any(x =>
                    x.MaSinhVien == maSinhVien &&
                    x.Thang == 0 &&
                    x.Nam == nam &&
                    (
                        x.LoaiHoaDon == "Tiền phòng" ||
                        x.LoaiHoaDon == "Nội trú"
                    ));

                if (daCoHoaDonTienPhong)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Sinh viên này đã có hóa đơn tiền phòng/nội trú trong năm được chọn.";
                    return RedirectToAction("Tao");
                }

                var hopDong = _context.HopDongNoiTru
                    .Where(x =>
                        x.MaSinhVien == maSinhVien &&
                        x.TrangThai == "Đang hiệu lực" &&
                        x.NgayBatDau.Year <= nam &&
                        x.NgayKetThuc.Year >= nam)
                    .OrderByDescending(x => x.NgayTao)
                    .FirstOrDefault();

                if (hopDong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Sinh viên chưa có hợp đồng nội trú đang hiệu lực trong năm được chọn.";
                    return RedirectToAction("Tao");
                }

                var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);

                if (phong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy phòng của sinh viên.";
                    return RedirectToAction("Tao");
                }

                var hoaDon = new HoaDon
                {
                    MaSinhVien = maSinhVien,
                    MaPhong = phong.MaPhong,
                    // Thang = 0 nghĩa là hóa đơn tiền phòng cả năm.
                    Thang = 0,
                    Nam = nam,
                    TienPhong = phong.GiaPhongThang,
                    TienDichVu = 0,
                    TienPhat = 0,
                    LoaiHoaDon = "Tiền phòng",
                    TrangThai = "Chờ gửi",
                    NgayTao = DateTime.Now
                };

                _context.HoaDon.Add(hoaDon);
                _context.SaveChanges();

                var chiTiet = new ChiTietHoaDon
                {
                    MaHoaDon = hoaDon.MaHoaDon,
                    NoiDung = "Tiền phòng nội trú cả năm " + nam + " - Phòng " + phong.TenPhong,
                    SoLuong = 1,
                    DonGia = phong.GiaPhongThang
                };

                _context.ChiTietHoaDon.Add(chiTiet);
                _context.SaveChanges();

                transaction.Commit();

                TempData["ThanhCong"] = "Tạo hóa đơn tiền phòng cả năm thành công. Hóa đơn đang ở trạng thái Chờ gửi.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể tạo hóa đơn: " + ex.Message;
                return RedirectToAction("Tao");
            }
        }

        [HttpPost]
        public IActionResult GuiHoaDon(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x => x.MaHoaDon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            if (hoaDon.TrangThai != "Chờ gửi")
            {
                TempData["Loi"] = "Chỉ hóa đơn Chờ gửi mới được gửi cho sinh viên.";
                return RedirectToAction("Index");
            }

            hoaDon.TrangThai = "Chưa thanh toán";

            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã gửi hóa đơn cho sinh viên.";
            return RedirectToAction("Index");
        }

        public IActionResult ChiTiet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x => x.MaHoaDon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            var chiTiet = _context.ChiTietHoaDon
                .Where(x => x.MaHoaDon == id)
                .ToList();

            var thanhToan = _context.ThanhToan
                .Where(x => x.MaHoaDon == id)
                .OrderByDescending(x => x.NgayThanhToan)
                .FirstOrDefault();

            NapDuLieuViewBag();

            ViewBag.HoaDon = hoaDon;
            ViewBag.ThanhToan = thanhToan;

            return View(chiTiet);
        }

        [HttpGet]
        public IActionResult XacNhanThanhToan(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var hoaDon = _context.HoaDon.FirstOrDefault(x => x.MaHoaDon == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            if (hoaDon.TrangThai == "Chờ gửi")
            {
                TempData["Loi"] = "Hóa đơn chưa gửi cho sinh viên nên chưa thể xác nhận thanh toán.";
                return RedirectToAction("Index");
            }

            if (hoaDon.TrangThai == "Đã thanh toán")
            {
                TempData["Loi"] = "Hóa đơn này đã được thanh toán.";
                return RedirectToAction("Index");
            }

            var thanhToan = _context.ThanhToan
                .Where(x => x.MaHoaDon == id)
                .OrderByDescending(x => x.NgayThanhToan)
                .FirstOrDefault();

            NapDuLieuViewBag();

            ViewBag.ThanhToan = thanhToan;

            return View(hoaDon);
        }

        [HttpPost]
        public IActionResult XacNhanThanhToan(int maHoaDon, string hinhThucThanhToan, string ghiChu)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var hoaDon = _context.HoaDon.FirstOrDefault(x => x.MaHoaDon == maHoaDon);

                if (hoaDon == null)
                {
                    transaction.Rollback();
                    return NotFound();
                }

                if (hoaDon.TrangThai == "Chờ gửi")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Hóa đơn chưa gửi cho sinh viên nên chưa thể xác nhận thanh toán.";
                    return RedirectToAction("Index");
                }

                if (hoaDon.TrangThai == "Đã thanh toán")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Hóa đơn này đã được thanh toán.";
                    return RedirectToAction("Index");
                }

                hinhThucThanhToan = string.IsNullOrWhiteSpace(hinhThucThanhToan)
                    ? "Tiền mặt"
                    : hinhThucThanhToan.Trim();

                var thanhToan = _context.ThanhToan
                    .Where(x => x.MaHoaDon == maHoaDon)
                    .OrderByDescending(x => x.NgayThanhToan)
                    .FirstOrDefault();

                if (thanhToan == null)
                {
                    thanhToan = new ThanhToan
                    {
                        MaHoaDon = maHoaDon,
                        NgayThanhToan = DateTime.Now,
                        SoTien = hoaDon.TongTien,
                        HinhThucThanhToan = hinhThucThanhToan,
                        GhiChu = ghiChu,
                        TrangThai = "Đã thanh toán"
                    };

                    _context.ThanhToan.Add(thanhToan);
                }
                else
                {
                    thanhToan.NgayThanhToan = DateTime.Now;
                    thanhToan.SoTien = hoaDon.TongTien;
                    thanhToan.HinhThucThanhToan = hinhThucThanhToan;
                    thanhToan.GhiChu = ghiChu;
                    thanhToan.TrangThai = "Đã thanh toán";
                }

                hoaDon.TrangThai = "Đã thanh toán";

                _context.SaveChanges();
                transaction.Commit();

                TempData["ThanhCong"] = "Xác nhận thanh toán hóa đơn thành công.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể xác nhận thanh toán: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        private void NapDuLieuViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.ThanhToan = _context.ThanhToan.ToList();
        }

        private void NapDropdownSinhVien()
        {
            var danhSach = (
                from sv in _context.SinhVien
                join tk in _context.TaiKhoan on sv.MaTaiKhoan equals tk.MaTaiKhoan
                select new
                {
                    sv.MaSinhVien,
                    HienThi = sv.MaSoSinhVien + " - " + tk.HoTen
                }
            ).ToList();

            ViewBag.MaSinhVien = new SelectList(
                danhSach,
                "MaSinhVien",
                "HienThi"
            );
        }

        private void CapNhatHopDongHetHanVaSoLuongPhong()
        {
            var homNay = DateTime.Today;

            var hopDongHetHan = _context.HopDongNoiTru
                .Where(x =>
                    x.TrangThai == "Đang hiệu lực" &&
                    x.NgayKetThuc < homNay)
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
                    phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua
                        ? "Đã đầy"
                        : "Còn chỗ";
                }
            }

            _context.SaveChanges();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyDichVuCaNhanController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyDichVuCaNhanController(KtxDbContext context)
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

            var danhSach = _context.DangKyDichVuCaNhan
                .OrderByDescending(x => x.NgayDangKy)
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

            var danhSach = _context.DangKyDichVuCaNhan
                .Where(x => x.TrangThai == "Chờ duyệt")
                .OrderByDescending(x => x.NgayDangKy)
                .ToList();

            NapViewBag();
            return View("Index", danhSach);
        }

        [HttpPost]
        public IActionResult Duyet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dangKy = _context.DangKyDichVuCaNhan.FirstOrDefault(x => x.MaDangKyDichVu == id);
            if (dangKy == null)
            {
                return NotFound();
            }

            if (dangKy.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ yêu cầu đang chờ duyệt mới được duyệt.";
                return RedirectToAction("Index");
            }

            dangKy.TrangThai = "Đã duyệt";
            _context.SaveChanges();

            TempData["ThanhCong"] = "Duyệt dịch vụ thành công. Hãy bấm Tạo hóa đơn dịch vụ, sau đó vào Quản lý hóa đơn để gửi cho sinh viên.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult TuChoi(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var dangKy = _context.DangKyDichVuCaNhan.FirstOrDefault(x => x.MaDangKyDichVu == id);
            if (dangKy == null)
            {
                return NotFound();
            }

            if (dangKy.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ yêu cầu đang chờ duyệt mới được từ chối.";
                return RedirectToAction("Index");
            }

            dangKy.TrangThai = "Từ chối";
            _context.SaveChanges();

            TempData["ThanhCong"] = "Từ chối dịch vụ cá nhân thành công.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult TaoHoaDonDichVu(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var dangKy = _context.DangKyDichVuCaNhan.FirstOrDefault(x => x.MaDangKyDichVu == id);
                if (dangKy == null)
                {
                    transaction.Rollback();
                    return NotFound();
                }

                if (dangKy.TrangThai != "Đã duyệt")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Chỉ đăng ký đã duyệt mới được tạo hóa đơn dịch vụ.";
                    return RedirectToAction("Index");
                }

                var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == dangKy.MaSinhVien);
                var dichVu = _context.DichVu.FirstOrDefault(x => x.MaDichVu == dangKy.MaDichVu);

                if (sinhVien == null || dichVu == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy sinh viên hoặc dịch vụ.";
                    return RedirectToAction("Index");
                }

                var hopDong = _context.HopDongNoiTru
                    .Where(x =>
                        x.MaSinhVien == sinhVien.MaSinhVien &&
                        x.TrangThai == "Đang hiệu lực" &&
                        x.NgayBatDau <= DateTime.Today &&
                        x.NgayKetThuc >= DateTime.Today)
                    .OrderByDescending(x => x.NgayTao)
                    .FirstOrDefault();

                if (hopDong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Sinh viên chưa có hợp đồng nội trú đang hiệu lực.";
                    return RedirectToAction("Index");
                }

                int thang = DateTime.Today.Month;
                int nam = DateTime.Today.Year;

                var daCoHoaDonDichVuNay = _context.ChiTietHoaDon.Any(x =>
                    x.NoiDung.Contains("DV" + dangKy.MaDangKyDichVu));

                if (daCoHoaDonDichVuNay)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Đăng ký dịch vụ này đã được tạo hóa đơn trước đó.";
                    return RedirectToAction("Index");
                }

                var hoaDon = new HoaDon
                {
                    MaSinhVien = sinhVien.MaSinhVien,
                    MaPhong = hopDong.MaPhong,
                    Thang = thang,
                    Nam = nam,
                    TienPhong = 0,
                    TienDichVu = dichVu.DonGia,
                    TienPhat = 0,
                    LoaiHoaDon = "Dịch vụ cá nhân",
                    TrangThai = "Chờ gửi",
                    NgayTao = DateTime.Now
                };

                _context.HoaDon.Add(hoaDon);
                _context.SaveChanges();

                _context.ChiTietHoaDon.Add(new ChiTietHoaDon
                {
                    MaHoaDon = hoaDon.MaHoaDon,
                    NoiDung = "Dịch vụ cá nhân DV" + dangKy.MaDangKyDichVu + " - " + dichVu.TenDichVu + " / " + dichVu.DonViTinh,
                    SoLuong = 1,
                    DonGia = dichVu.DonGia
                });

                dangKy.TrangThai = "Đang sử dụng";

                _context.SaveChanges();
                transaction.Commit();

                TempData["ThanhCong"] = "Tạo hóa đơn dịch vụ thành công. Hóa đơn đang Chờ gửi, admin cần vào Quản lý hóa đơn để gửi cho sinh viên.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể tạo hóa đơn dịch vụ: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        private void NapViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.DichVu = _context.DichVu.ToList();
            ViewBag.HoaDon = _context.HoaDon.ToList();
            ViewBag.ChiTietHoaDon = _context.ChiTietHoaDon.ToList();
        }
    }
}

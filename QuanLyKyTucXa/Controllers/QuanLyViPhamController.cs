using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyViPhamController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyViPhamController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdminHoacNhanVien()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");
            return maTaiKhoan != null && (maQuyen == 1 || maQuyen == 3);
        }

        public IActionResult Index()
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var danhSach = _context.ViPham.OrderByDescending(x => x.NgayViPham).ToList();
            NapViewBag();
            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            NapDropdownSinhVien();
            var model = new ViPham
            {
                NgayViPham = DateTime.Today,
                SoTienPhat = 0
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Tao(ViPham model)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (model.MaSinhVien <= 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn sinh viên.");
            }

            if (string.IsNullOrWhiteSpace(model.TieuDe))
            {
                ModelState.AddModelError("", "Vui lòng nhập tiêu đề vi phạm.");
            }

            if (model.SoTienPhat < 0)
            {
                ModelState.AddModelError("", "Số tiền phạt không được âm.");
            }

            if (!ModelState.IsValid)
            {
                NapDropdownSinhVien();
                return View(model);
            }

            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");

            var viPham = new ViPham
            {
                MaSinhVien = model.MaSinhVien,
                TieuDe = model.TieuDe.Trim(),
                NoiDung = model.NoiDung,
                SoTienPhat = model.SoTienPhat,
                NgayViPham = model.NgayViPham,
                NguoiTao = maTaiKhoan
            };

            _context.ViPham.Add(viPham);
            _context.SaveChanges();

            TempData["ThanhCong"] = viPham.SoTienPhat > 0
                ? "Thêm vi phạm thành công. Bạn có thể bấm Tạo hóa đơn phạt để lập hóa đơn riêng cho sinh viên."
                : "Thêm vi phạm thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Sua(int id)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var viPham = _context.ViPham.FirstOrDefault(x => x.MaViPham == id);
            if (viPham == null)
            {
                return NotFound();
            }

            NapDropdownSinhVien();
            return View(viPham);
        }

        [HttpPost]
        public IActionResult Sua(ViPham model)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var viPham = _context.ViPham.FirstOrDefault(x => x.MaViPham == model.MaViPham);
            if (viPham == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(model.TieuDe))
            {
                ModelState.AddModelError("", "Vui lòng nhập tiêu đề vi phạm.");
            }

            if (model.SoTienPhat < 0)
            {
                ModelState.AddModelError("", "Số tiền phạt không được âm.");
            }

            if (!ModelState.IsValid)
            {
                NapDropdownSinhVien();
                return View(model);
            }

            viPham.MaSinhVien = model.MaSinhVien;
            viPham.TieuDe = model.TieuDe.Trim();
            viPham.NoiDung = model.NoiDung;
            viPham.SoTienPhat = model.SoTienPhat;
            viPham.NgayViPham = model.NgayViPham;

            _context.SaveChanges();
            TempData["ThanhCong"] = "Cập nhật vi phạm thành công.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult TaoHoaDonPhat(int id)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var viPham = _context.ViPham.FirstOrDefault(x => x.MaViPham == id);
            if (viPham == null)
            {
                TempData["Loi"] = "Không tìm thấy vi phạm.";
                return RedirectToAction("Index");
            }

            if (viPham.SoTienPhat <= 0)
            {
                TempData["Loi"] = "Vi phạm này không có tiền phạt nên không cần tạo hóa đơn.";
                return RedirectToAction("Index");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var daCoHoaDonPhat = _context.ChiTietHoaDon.Any(x =>
                    x.NoiDung.Contains("VP" + viPham.MaViPham));

                if (daCoHoaDonPhat)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Vi phạm này đã được tạo hóa đơn phạt trước đó.";
                    return RedirectToAction("Index");
                }

                var hopDong = _context.HopDongNoiTru
                    .Where(x =>
                        x.MaSinhVien == viPham.MaSinhVien &&
                        x.TrangThai == "Đang hiệu lực" &&
                        x.NgayBatDau <= DateTime.Today &&
                        x.NgayKetThuc >= DateTime.Today)
                    .OrderByDescending(x => x.NgayTao)
                    .FirstOrDefault();

                if (hopDong == null)
                {
                    hopDong = _context.HopDongNoiTru
                        .Where(x => x.MaSinhVien == viPham.MaSinhVien)
                        .OrderByDescending(x => x.NgayTao)
                        .FirstOrDefault();
                }

                if (hopDong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Sinh viên chưa có hợp đồng/phòng nên chưa thể tạo hóa đơn phạt.";
                    return RedirectToAction("Index");
                }

                int thang = viPham.NgayViPham.Month;
                int nam = viPham.NgayViPham.Year;

                var hoaDonPhat = new HoaDon
                {
                    MaSinhVien = viPham.MaSinhVien,
                    MaPhong = hopDong.MaPhong,
                    Thang = thang,
                    Nam = nam,
                    TienPhong = 0,
                    TienDichVu = 0,
                    TienPhat = viPham.SoTienPhat,
                    LoaiHoaDon = "Vi phạm",
                    TrangThai = "Chờ gửi",
                    NgayTao = DateTime.Now
                };

                _context.HoaDon.Add(hoaDonPhat);
                _context.SaveChanges();

                _context.ChiTietHoaDon.Add(new ChiTietHoaDon
                {
                    MaHoaDon = hoaDonPhat.MaHoaDon,
                    NoiDung = "Tiền phạt vi phạm VP" + viPham.MaViPham + " - " + viPham.TieuDe,
                    SoLuong = 1,
                    DonGia = viPham.SoTienPhat
                });

                _context.SaveChanges();
                transaction.Commit();

                TempData["ThanhCong"] = "Tạo hóa đơn phạt thành công. Hóa đơn đang Chờ gửi, admin cần vào Quản lý hóa đơn để gửi cho sinh viên.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["Loi"] = "Không thể tạo hóa đơn phạt: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult Xoa(int id)
        {
            if (!KiemTraAdminHoacNhanVien())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var viPham = _context.ViPham.FirstOrDefault(x => x.MaViPham == id);
            if (viPham == null)
            {
                return NotFound();
            }

            _context.ViPham.Remove(viPham);
            _context.SaveChanges();
            TempData["ThanhCong"] = "Xóa vi phạm thành công.";
            return RedirectToAction("Index");
        }

        private void NapViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.HoaDon = _context.HoaDon.ToList();
            ViewBag.ChiTietHoaDon = _context.ChiTietHoaDon.ToList();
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

            ViewBag.MaSinhVien = new SelectList(danhSach, "MaSinhVien", "HienThi");
        }
    }
}

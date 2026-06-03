using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyGiaHanHopDongController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyGiaHanHopDongController(KtxDbContext context)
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

            var danhSach = _context.GiaHanHopDong
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapDuLieuViewBag();

            return View(danhSach);
        }

        public IActionResult ChoDuyet()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            CapNhatHopDongHetHanVaSoLuongPhong();

            var danhSach = _context.GiaHanHopDong
                .Where(x => x.TrangThai == "Chờ duyệt")
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapDuLieuViewBag();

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
                TempData["Loi"] = "Mã yêu cầu gia hạn không hợp lệ.";
                return RedirectToAction("Index");
            }

            var giaHan = _context.GiaHanHopDong.FirstOrDefault(x => x.MaGiaHan == id);

            if (giaHan == null)
            {
                TempData["Loi"] = "Không tìm thấy yêu cầu gia hạn.";
                return RedirectToAction("Index");
            }

            if (giaHan.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ yêu cầu đang chờ duyệt mới được duyệt.";
                return RedirectToAction("Index");
            }

            NapDuLieuViewBag();

            return View(giaHan);
        }

        [HttpPost]
        public IActionResult Duyet(int maGiaHan, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maGiaHan <= 0)
            {
                TempData["Loi"] = "Mã yêu cầu gia hạn không hợp lệ.";
                return RedirectToAction("Index");
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var giaHan = _context.GiaHanHopDong.FirstOrDefault(x => x.MaGiaHan == maGiaHan);

                if (giaHan == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy yêu cầu gia hạn.";
                    return RedirectToAction("Index");
                }

                if (giaHan.TrangThai != "Chờ duyệt")
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Yêu cầu gia hạn này đã được xử lý trước đó.";
                    return RedirectToAction("Index");
                }

                var hopDong = _context.HopDongNoiTru.FirstOrDefault(x =>
                    x.MaHopDong == giaHan.MaHopDong &&
                    x.MaSinhVien == giaHan.MaSinhVien);

                if (hopDong == null)
                {
                    transaction.Rollback();
                    TempData["Loi"] = "Không tìm thấy hợp đồng cần gia hạn.";
                    return RedirectToAction("Index");
                }

                // Gia hạn hợp đồng bắt buộc là 1 năm kể từ ngày kết thúc hiện tại.
                // Kể cả dữ liệu cũ trong bảng GiaHanHopDong sai ngày, khi admin duyệt vẫn ép đúng +1 năm.
                var ngayKetThucMoiDungQuyDinh = hopDong.NgayKetThuc.AddYears(1);

                giaHan.NgayKetThucMoi = ngayKetThucMoiDungQuyDinh;
                hopDong.NgayKetThuc = ngayKetThucMoiDungQuyDinh;
                hopDong.TrangThai = "Đang hiệu lực";

                giaHan.TrangThai = "Đã duyệt";
                giaHan.GhiChuQuanLy = string.IsNullOrWhiteSpace(ghiChuQuanLy)
                    ? "Yêu cầu gia hạn hợp đồng đã được duyệt."
                    : ghiChuQuanLy.Trim();
                giaHan.NgayDuyet = DateTime.Now;

                _context.SaveChanges();

                CapNhatHopDongHetHanVaSoLuongPhong();

                transaction.Commit();

                TempData["ThanhCong"] = "Duyệt gia hạn hợp đồng thành công. Hợp đồng đã được gia hạn thêm đúng 1 năm.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                TempData["Loi"] = "Không thể duyệt gia hạn: " + ex.Message;
                return RedirectToAction("Duyet", new { id = maGiaHan });
            }
        }

        [HttpGet]
        public IActionResult TuChoi(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (id <= 0)
            {
                TempData["Loi"] = "Mã yêu cầu gia hạn không hợp lệ.";
                return RedirectToAction("Index");
            }

            var giaHan = _context.GiaHanHopDong.FirstOrDefault(x => x.MaGiaHan == id);

            if (giaHan == null)
            {
                TempData["Loi"] = "Không tìm thấy yêu cầu gia hạn.";
                return RedirectToAction("Index");
            }

            if (giaHan.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Chỉ yêu cầu đang chờ duyệt mới được từ chối.";
                return RedirectToAction("Index");
            }

            NapDuLieuViewBag();

            return View(giaHan);
        }

        [HttpPost]
        public IActionResult TuChoi(int maGiaHan, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maGiaHan <= 0)
            {
                TempData["Loi"] = "Mã yêu cầu gia hạn không hợp lệ.";
                return RedirectToAction("Index");
            }

            ghiChuQuanLy = ghiChuQuanLy?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(ghiChuQuanLy))
            {
                TempData["Loi"] = "Vui lòng nhập lý do từ chối.";
                return RedirectToAction("TuChoi", new { id = maGiaHan });
            }

            var giaHan = _context.GiaHanHopDong.FirstOrDefault(x => x.MaGiaHan == maGiaHan);

            if (giaHan == null)
            {
                TempData["Loi"] = "Không tìm thấy yêu cầu gia hạn.";
                return RedirectToAction("Index");
            }

            if (giaHan.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Yêu cầu gia hạn này đã được xử lý trước đó.";
                return RedirectToAction("Index");
            }

            giaHan.TrangThai = "Từ chối";
            giaHan.GhiChuQuanLy = ghiChuQuanLy;
            giaHan.NgayDuyet = DateTime.Now;

            _context.SaveChanges();

            TempData["ThanhCong"] = "Từ chối gia hạn hợp đồng thành công.";
            return RedirectToAction("Index");
        }

        private void NapDuLieuViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.HopDong = _context.HopDongNoiTru.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
            ViewBag.DotDangKy = _context.DotDangKy.ToList();
        }

        private void CapNhatHopDongHetHanVaSoLuongPhong()
        {
            var homNay = DateTime.Today;

            var danhSachHopDong = _context.HopDongNoiTru.ToList();

            foreach (var hopDong in danhSachHopDong)
            {
                if (hopDong.NgayKetThuc.Date < homNay)
                {
                    hopDong.TrangThai = "Hết hiệu lực";
                }
                else if (hopDong.NgayBatDau.Date > homNay)
                {
                    hopDong.TrangThai = "Chờ hiệu lực";
                }
                else
                {
                    hopDong.TrangThai = "Đang hiệu lực";
                }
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
using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyChuyenPhongController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyChuyenPhongController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult Index(string? trangThai)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var truyVan = _context.YeuCauChuyenPhong.AsQueryable();

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                truyVan = truyVan.Where(x => x.TrangThai == trangThai);
            }

            var danhSach = truyVan
                .OrderByDescending(x => x.NgayTao)
                .ToList();

            NapViewBag();

            ViewBag.TrangThaiLoc = trangThai ?? "";

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Duyet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var yeuCau = _context.YeuCauChuyenPhong.FirstOrDefault(x => x.MaYeuCau == id);

            if (yeuCau == null)
            {
                return NotFound();
            }

            NapViewBag();

            return View(yeuCau);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duyet(int id, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var yeuCau = _context.YeuCauChuyenPhong.FirstOrDefault(x => x.MaYeuCau == id);

            if (yeuCau == null)
            {
                return NotFound();
            }

            if (yeuCau.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Yêu cầu này đã được xử lý trước đó.";
                return RedirectToAction("Index");
            }

            var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == yeuCau.MaSinhVien);

            if (sinhVien == null)
            {
                TempData["Loi"] = "Không tìm thấy sinh viên.";
                return RedirectToAction("Index");
            }

            var phongCu = _context.PhongO.FirstOrDefault(x => x.MaPhong == yeuCau.MaPhongHienTai);
            var phongMoi = _context.PhongO.FirstOrDefault(x => x.MaPhong == yeuCau.MaPhongMuonChuyen);

            if (phongCu == null || phongMoi == null)
            {
                TempData["Loi"] = "Không tìm thấy phòng cũ hoặc phòng muốn chuyển.";
                return RedirectToAction("Index");
            }

            var hopDongDangHieuLuc = _context.HopDongNoiTru
                .Where(x =>
                    x.MaSinhVien == yeuCau.MaSinhVien &&
                    x.TrangThai == "Đang hiệu lực")
                .OrderByDescending(x => x.NgayTao)
                .FirstOrDefault();

            if (hopDongDangHieuLuc == null)
            {
                TempData["Loi"] = "Sinh viên chưa có hợp đồng nội trú đang hiệu lực.";
                return RedirectToAction("Index");
            }

            if (hopDongDangHieuLuc.MaPhong != phongCu.MaPhong)
            {
                TempData["Loi"] = "Phòng hiện tại trong yêu cầu không khớp với hợp đồng đang hiệu lực.";
                return RedirectToAction("Index");
            }

            if (phongMoi.MaPhong == phongCu.MaPhong)
            {
                TempData["Loi"] = "Sinh viên đang ở phòng này, không cần chuyển.";
                return RedirectToAction("Index");
            }

            if (phongMoi.TrangThai == "Bảo trì")
            {
                TempData["Loi"] = "Phòng muốn chuyển đang bảo trì.";
                return RedirectToAction("Index");
            }

            if (phongMoi.SoLuongHienTai >= phongMoi.SucChua)
            {
                TempData["Loi"] = "Phòng muốn chuyển đã đầy.";
                return RedirectToAction("Index");
            }

            if (phongMoi.GiaPhongThang != phongCu.GiaPhongThang)
            {
                TempData["Loi"] = "Không thể duyệt. Chỉ được chuyển sang phòng có cùng giá phòng năm.";
                return RedirectToAction("Index");
            }

            if (phongMoi.GioiTinhPhong != "Khác" &&
                phongMoi.GioiTinhPhong != sinhVien.GioiTinh)
            {
                TempData["Loi"] = "Không thể duyệt. Phòng muốn chuyển không phù hợp giới tính sinh viên.";
                return RedirectToAction("Index");
            }

            /*
                LOGIC CHUYỂN PHÒNG ĐÚNG:
                - Không tạo hợp đồng mới.
                - Hợp đồng hiện tại vẫn giữ nguyên NgayBatDau và NgayKetThuc.
                - Chỉ cập nhật MaPhong trong hợp đồng sang phòng mới.
                - Phòng cũ giảm số lượng, phòng mới tăng số lượng.
            */

            if (phongCu.SoLuongHienTai > 0)
            {
                phongCu.SoLuongHienTai -= 1;
            }

            phongMoi.SoLuongHienTai += 1;

            if (phongCu.TrangThai != "Bảo trì")
            {
                phongCu.TrangThai = phongCu.SoLuongHienTai >= phongCu.SucChua ? "Đã đầy" : "Còn chỗ";
            }

            if (phongMoi.TrangThai != "Bảo trì")
            {
                phongMoi.TrangThai = phongMoi.SoLuongHienTai >= phongMoi.SucChua ? "Đã đầy" : "Còn chỗ";
            }

            hopDongDangHieuLuc.MaPhong = phongMoi.MaPhong;

            yeuCau.TrangThai = "Đã duyệt";
            yeuCau.NgayXuLy = DateTime.Now;
            yeuCau.GhiChuQuanLy = string.IsNullOrWhiteSpace(ghiChuQuanLy)
                ? "Đã duyệt chuyển phòng. Hợp đồng hiện tại được cập nhật sang phòng mới và giữ nguyên thời hạn."
                : ghiChuQuanLy.Trim();

            _context.SaveChanges();

            TempData["ThanhCong"] = "Duyệt chuyển phòng thành công. Hợp đồng hiện tại đã được cập nhật sang phòng mới và giữ nguyên thời hạn.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult TuChoi(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var yeuCau = _context.YeuCauChuyenPhong.FirstOrDefault(x => x.MaYeuCau == id);

            if (yeuCau == null)
            {
                return NotFound();
            }

            NapViewBag();

            return View(yeuCau);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TuChoi(int id, string ghiChuQuanLy)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var yeuCau = _context.YeuCauChuyenPhong.FirstOrDefault(x => x.MaYeuCau == id);

            if (yeuCau == null)
            {
                return NotFound();
            }

            if (yeuCau.TrangThai != "Chờ duyệt")
            {
                TempData["Loi"] = "Yêu cầu này đã được xử lý trước đó.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(ghiChuQuanLy))
            {
                TempData["Loi"] = "Vui lòng nhập lý do từ chối.";
                return RedirectToAction("TuChoi", new { id = id });
            }

            yeuCau.TrangThai = "Từ chối";
            yeuCau.NgayXuLy = DateTime.Now;
            yeuCau.GhiChuQuanLy = ghiChuQuanLy.Trim();

            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã từ chối yêu cầu chuyển phòng.";

            return RedirectToAction("Index");
        }

        private void NapViewBag()
        {
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();
            ViewBag.PhongO = _context.PhongO.ToList();
        }
    }
}
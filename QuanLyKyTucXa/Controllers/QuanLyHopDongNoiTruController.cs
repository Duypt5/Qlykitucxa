using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyHopDongNoiTruController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyHopDongNoiTruController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult ChiTiet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (id <= 0)
            {
                TempData["Loi"] = "Mã hợp đồng không hợp lệ.";
                return RedirectToAction("Index", "QuanLyDangKyNoiTru");
            }

            CapNhatTrangThaiHopDong(id);

            var hopDong = _context.HopDongNoiTru.FirstOrDefault(x => x.MaHopDong == id);

            if (hopDong == null)
            {
                return NotFound();
            }

            var sinhVien = _context.SinhVien.FirstOrDefault(x => x.MaSinhVien == hopDong.MaSinhVien);
            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == hopDong.MaPhong);
            TaiKhoan? taiKhoan = null;

            if (sinhVien != null)
            {
                taiKhoan = _context.TaiKhoan.FirstOrDefault(x => x.MaTaiKhoan == sinhVien.MaTaiKhoan);
            }

            ViewBag.SinhVien = sinhVien;
            ViewBag.TaiKhoan = taiKhoan;
            ViewBag.Phong = phong;

            return View(hopDong);
        }

        private void CapNhatTrangThaiHopDong(int maHopDong)
        {
            var homNay = DateTime.Today;
            var hopDong = _context.HopDongNoiTru.FirstOrDefault(x => x.MaHopDong == maHopDong);

            if (hopDong == null)
            {
                return;
            }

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

            _context.SaveChanges();
        }
    }
}
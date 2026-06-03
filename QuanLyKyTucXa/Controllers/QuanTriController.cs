using Microsoft.AspNetCore.Mvc;
using QuanLyKyTucXa.Data;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanTriController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanTriController(KtxDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            if (maTaiKhoan == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            if (maQuyen != 1)
            {
                return RedirectToAction("KhongCoQuyen", "TaiKhoan");
            }

            CapNhatHopDongHetHanVaSoLuongPhong();

            ViewBag.HoTen = HttpContext.Session.GetString("HoTen");

            ViewBag.SoSinhVien = _context.SinhVien.Count();
            ViewBag.SoPhong = _context.PhongO.Count();

            ViewBag.SoDangKyChoDuyet = _context.DangKyNoiTru.Count(x => x.TrangThai == "Chờ duyệt");
            ViewBag.SoGiaHanChoDuyet = _context.GiaHanHopDong.Count(x => x.TrangThai == "Chờ duyệt");
            ViewBag.SoDichVuChoDuyet = _context.DangKyDichVuCaNhan.Count(x => x.TrangThai == "Chờ duyệt");
            ViewBag.SoChuyenPhongChoDuyet = _context.YeuCauChuyenPhong.Count(x => x.TrangThai == "Chờ duyệt");
            ViewBag.SoHuHongChoXuLy = _context.KhaiBaoHuHong.Count(x => x.TrangThai == "Chờ xử lý");

            ViewBag.SoHoaDonChuaThanhToan = _context.HoaDon.Count(x => x.TrangThai == "Chưa thanh toán");
            ViewBag.SoHoaDonChoXacNhan = _context.HoaDon.Count(x =>
                x.TrangThai == "Chờ xác nhận" ||
                x.TrangThai == "Chờ thu tiền mặt");

            ViewBag.SoHoaDonChoGui = _context.HoaDon.Count(x => x.TrangThai == "Chờ gửi");
            ViewBag.SoHopDongDangHieuLuc = _context.HopDongNoiTru.Count(x =>
                x.TrangThai == "Đang hiệu lực" &&
                x.NgayBatDau <= DateTime.Today &&
                x.NgayKetThuc >= DateTime.Today);

            return View();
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

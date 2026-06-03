using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuanLyKyTucXa.Data;
using QuanLyKyTucXa.Models;

namespace QuanLyKyTucXa.Controllers
{
    public class QuanLyPhongController : Controller
    {
        private readonly KtxDbContext _context;

        public QuanLyPhongController(KtxDbContext context)
        {
            _context = context;
        }

        private bool KiemTraAdmin()
        {
            var maTaiKhoan = HttpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = HttpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public IActionResult Index(string? tuKhoa)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            tuKhoa = string.IsNullOrWhiteSpace(tuKhoa) ? "" : tuKhoa.Trim();

            var truyVan = _context.PhongO.AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                var tuKhoaTimKiem = tuKhoa.ToUpper();

                truyVan = truyVan.Where(x =>
                    x.TenPhong.ToUpper().Contains(tuKhoaTimKiem) ||
                    x.LoaiPhong.ToUpper().Contains(tuKhoaTimKiem) ||
                    x.TrangThai.ToUpper().Contains(tuKhoaTimKiem) ||
                    x.GioiTinhPhong.ToUpper().Contains(tuKhoaTimKiem));
            }

            var danhSach = truyVan
                .OrderBy(x => x.MaKhuNha)
                .ThenBy(x => x.TenPhong)
                .ToList();

            ViewBag.KhuNha = _context.KhuNha.ToList();
            ViewBag.TuKhoa = tuKhoa;

            return View(danhSach);
        }

        [HttpGet]
        public IActionResult Tao()
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            NapDropdownKhuNha();

            var model = new PhongO
            {
                SucChua = 4,
                SoLuongHienTai = 0,
                GiaPhongThang = 500000,
                TrangThai = "Còn chỗ",
                GioiTinhPhong = "Nam",
                HinhAnh = "/images/phong/phong-mau.jpg"
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult Tao(PhongO model, IFormFile? fileAnh)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            model.TenPhong = ChuanHoaTenPhong(model.TenPhong);

            KiemTraDuLieuPhong(model, 0);

            if (fileAnh != null && fileAnh.Length > 0)
            {
                var ketQuaLuuAnh = LuuAnhPhong(fileAnh);

                if (ketQuaLuuAnh == null)
                {
                    ModelState.AddModelError("", "Ảnh không hợp lệ. Chỉ cho phép file .jpg, .jpeg, .png, .webp.");
                }
                else
                {
                    model.HinhAnh = ketQuaLuuAnh;
                }
            }
            else
            {
                model.HinhAnh = "/images/phong/phong-mau.jpg";
            }

            if (!ModelState.IsValid)
            {
                NapDropdownKhuNha();
                return View(model);
            }

            model.SoLuongHienTai = 0;

            if (model.TrangThai != "Bảo trì")
            {
                model.TrangThai = model.SoLuongHienTai >= model.SucChua ? "Đã đầy" : "Còn chỗ";
            }

            _context.PhongO.Add(model);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Thêm phòng thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Sua(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == id);

            if (phong == null)
            {
                return NotFound();
            }

            NapDropdownKhuNha();

            return View(phong);
        }

        [HttpPost]
        public IActionResult Sua(PhongO model, IFormFile? fileAnh)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == model.MaPhong);

            if (phong == null)
            {
                return NotFound();
            }

            model.TenPhong = ChuanHoaTenPhong(model.TenPhong);

            KiemTraDuLieuPhong(model, phong.MaPhong);

            if (model.SucChua < phong.SoLuongHienTai)
            {
                ModelState.AddModelError("", "Sức chứa không được nhỏ hơn số lượng sinh viên hiện tại.");
            }

            string? anhMoi = null;

            if (fileAnh != null && fileAnh.Length > 0)
            {
                anhMoi = LuuAnhPhong(fileAnh);

                if (anhMoi == null)
                {
                    ModelState.AddModelError("", "Ảnh không hợp lệ. Chỉ cho phép file .jpg, .jpeg, .png, .webp.");
                }
            }

            if (!ModelState.IsValid)
            {
                NapDropdownKhuNha();

                model.HinhAnh = phong.HinhAnh;
                model.SoLuongHienTai = phong.SoLuongHienTai;

                return View(model);
            }

            phong.MaKhuNha = model.MaKhuNha;
            phong.TenPhong = model.TenPhong;
            phong.LoaiPhong = model.LoaiPhong;
            phong.SucChua = model.SucChua;
            phong.GiaPhongThang = model.GiaPhongThang;
            phong.TrangThai = model.TrangThai;
            phong.GioiTinhPhong = model.GioiTinhPhong;

            if (!string.IsNullOrWhiteSpace(anhMoi))
            {
                phong.HinhAnh = anhMoi;
            }

            if (string.IsNullOrWhiteSpace(phong.HinhAnh))
            {
                phong.HinhAnh = "/images/phong/phong-mau.jpg";
            }

            if (phong.TrangThai != "Bảo trì")
            {
                phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua ? "Đã đầy" : "Còn chỗ";
            }

            _context.SaveChanges();

            TempData["ThanhCong"] = "Cập nhật phòng thành công.";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult ChiTiet(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == id);

            if (phong == null)
            {
                return NotFound();
            }

            var hopDongDangO = _context.HopDongNoiTru
                .Where(x => x.MaPhong == id && x.TrangThai == "Đang hiệu lực")
                .ToList();

            ViewBag.KhuNha = _context.KhuNha.FirstOrDefault(x => x.MaKhuNha == phong.MaKhuNha);
            ViewBag.HopDongDangO = hopDongDangO;
            ViewBag.SinhVien = _context.SinhVien.ToList();
            ViewBag.TaiKhoan = _context.TaiKhoan.ToList();

            return View(phong);
        }

        [HttpPost]
        public IActionResult BaoTri(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == id);

            if (phong == null)
            {
                return NotFound();
            }

            phong.TrangThai = "Bảo trì";
            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã chuyển phòng sang trạng thái bảo trì.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult MoLai(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == id);

            if (phong == null)
            {
                return NotFound();
            }

            phong.TrangThai = phong.SoLuongHienTai >= phong.SucChua ? "Đã đầy" : "Còn chỗ";
            _context.SaveChanges();

            TempData["ThanhCong"] = "Đã mở lại phòng.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Xoa(int id)
        {
            if (!KiemTraAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            var phong = _context.PhongO.FirstOrDefault(x => x.MaPhong == id);

            if (phong == null)
            {
                return NotFound();
            }

            var coDuLieuLienQuan =
                _context.HopDongNoiTru.Any(x => x.MaPhong == id) ||
                _context.HoaDon.Any(x => x.MaPhong == id) ||
                _context.ThietBiTrongPhong.Any(x => x.MaPhong == id) ||
                _context.KhaiBaoHuHong.Any(x => x.MaPhong == id) ||
                _context.YeuCauChuyenPhong.Any(x => x.MaPhongHienTai == id || x.MaPhongMuonChuyen == id);

            if (coDuLieuLienQuan)
            {
                TempData["Loi"] = "Không thể xóa phòng vì đã có dữ liệu liên quan. Bạn có thể chuyển phòng sang trạng thái Bảo trì.";
                return RedirectToAction("Index");
            }

            _context.PhongO.Remove(phong);
            _context.SaveChanges();

            TempData["ThanhCong"] = "Xóa phòng thành công.";

            return RedirectToAction("Index");
        }

        private void NapDropdownKhuNha()
        {
            var danhSachKhuNha = _context.KhuNha
                .OrderBy(x => x.TenKhuNha)
                .ToList()
                .GroupBy(x => x.TenKhuNha.Trim().ToUpper())
                .Select(g => g.First())
                .OrderBy(x => x.TenKhuNha)
                .ToList();

            ViewBag.MaKhuNha = new SelectList(
                danhSachKhuNha,
                "MaKhuNha",
                "TenKhuNha"
            );
        }

        private void KiemTraDuLieuPhong(PhongO model, int maPhongDangSua)
        {
            if (model.MaKhuNha <= 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn khu nhà.");
            }

            if (string.IsNullOrWhiteSpace(model.TenPhong))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên phòng.");
            }

            if (model.SucChua <= 0)
            {
                ModelState.AddModelError("", "Sức chứa phải lớn hơn 0.");
            }

            if (model.GiaPhongThang <= 0)
            {
                ModelState.AddModelError("", "Giá phòng năm phải lớn hơn 0.");
            }

            var tenPhongCanKiemTra = ChuanHoaTenPhong(model.TenPhong);

            var trungTen = _context.PhongO.Any(x =>
                x.TenPhong.Trim().ToUpper() == tenPhongCanKiemTra &&
                x.MaPhong != maPhongDangSua);

            if (trungTen)
            {
                ModelState.AddModelError("", "Tên phòng đã tồn tại. Mỗi phòng chỉ được thêm một lần.");
            }

            var trangThaiHopLe = new List<string>
            {
                "Còn chỗ",
                "Đã đầy",
                "Bảo trì"
            };

            if (string.IsNullOrWhiteSpace(model.TrangThai) || !trangThaiHopLe.Contains(model.TrangThai))
            {
                ModelState.AddModelError("", "Trạng thái phòng không hợp lệ.");
            }

            var gioiTinhHopLe = new List<string>
            {
                "Nam",
                "Nữ",
                "Khác"
            };

            if (string.IsNullOrWhiteSpace(model.GioiTinhPhong) || !gioiTinhHopLe.Contains(model.GioiTinhPhong))
            {
                ModelState.AddModelError("", "Giới tính phòng không hợp lệ.");
            }
        }

        private string ChuanHoaTenPhong(string? tenPhong)
        {
            if (string.IsNullOrWhiteSpace(tenPhong))
            {
                return "";
            }

            return tenPhong.Trim().ToUpper();
        }

        private string? LuuAnhPhong(IFormFile fileAnh)
        {
            var duoiFile = Path.GetExtension(fileAnh.FileName).ToLower();

            var duoiHopLe = new List<string>
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!duoiHopLe.Contains(duoiFile))
            {
                return null;
            }

            var thuMucAnh = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "images",
                "phong"
            );

            if (!Directory.Exists(thuMucAnh))
            {
                Directory.CreateDirectory(thuMucAnh);
            }

            var tenFile = Guid.NewGuid().ToString() + duoiFile;
            var duongDanLuu = Path.Combine(thuMucAnh, tenFile);

            using (var stream = new FileStream(duongDanLuu, FileMode.Create))
            {
                fileAnh.CopyTo(stream);
            }

            return "/images/phong/" + tenFile;
        }
    }
}
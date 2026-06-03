using System.ComponentModel.DataAnnotations;

namespace QuanLyKyTucXa.Models
{
    public class QuyenHan
    {
        public int MaQuyen { get; set; }

        [Display(Name = "Tên quyền")]
        public string TenQuyen { get; set; } = "";
    }

    public class TaiKhoan
    {
        public int MaTaiKhoan { get; set; }

        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = "";

        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = "";

        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        public int MaQuyen { get; set; }

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }
    }

    public class SinhVien
    {
        public int MaSinhVien { get; set; }
        public int MaTaiKhoan { get; set; }

        [Display(Name = "Mã số sinh viên")]
        public string MaSoSinhVien { get; set; } = "";

        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Lớp")]
        public string? Lop { get; set; }

        [Display(Name = "Khoa")]
        public string? Khoa { get; set; }

        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }
    }

    public class NhanVien
    {
        public int MaNhanVien { get; set; }
        public int MaTaiKhoan { get; set; }

        [Display(Name = "Chức vụ")]
        public string? ChucVu { get; set; }
    }

    public class KhuNha
    {
        public int MaKhuNha { get; set; }

        [Display(Name = "Tên khu nhà")]
        public string TenKhuNha { get; set; } = "";

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
    }

    public class PhongO
    {
        public int MaPhong { get; set; }
        public int MaKhuNha { get; set; }
        public string? HinhAnh { get; set; }

        public string? GioiTinhPhong { get; set; }


        [Display(Name = "Tên phòng")]
        public string TenPhong { get; set; } = "";

        [Display(Name = "Loại phòng")]
        public string? LoaiPhong { get; set; }

        [Display(Name = "Sức chứa")]
        public int SucChua { get; set; }

        [Display(Name = "Số lượng hiện tại")]
        public int SoLuongHienTai { get; set; }

        [Display(Name = "Giá phòng năm")]
        public decimal GiaPhongThang { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }
        [Display(Name = "Ảnh phòng")]
        public string? AnhPhong { get; set; }
    }

    public class DotDangKy
    {
        public int MaDotDangKy { get; set; }

        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = "";

        [Display(Name = "Loại đợt")]
        public string LoaiDot { get; set; } = "";

        [Display(Name = "Ngày bắt đầu")]
        public DateTime NgayBatDau { get; set; }

        [Display(Name = "Ngày kết thúc")]
        public DateTime NgayKetThuc { get; set; }

        [Display(Name = "Đang mở")]
        public bool DangMo { get; set; }

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
    }

    public class DangKyNoiTru
    {
        public int MaDangKy { get; set; }
        public int MaSinhVien { get; set; }
        public int MaDotDangKy { get; set; }

        [Display(Name = "Phòng muốn ở")]
        public int? MaPhongMuonO { get; set; }

        [Display(Name = "Lý do")]
        public string? LyDo { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ghi chú quản lý")]
        public string? GhiChuQuanLy { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Ngày duyệt")]
        public DateTime? NgayDuyet { get; set; }
    }

    public class HopDongNoiTru
    {
        public int MaHopDong { get; set; }
        public int MaSinhVien { get; set; }
        public int MaPhong { get; set; }

        [Display(Name = "Ngày bắt đầu")]
        public DateTime NgayBatDau { get; set; }

        [Display(Name = "Ngày kết thúc")]
        public DateTime NgayKetThuc { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }
    }

    public class GiaHanHopDong
    {
        public int MaGiaHan { get; set; }
        public int MaHopDong { get; set; }
        public int MaSinhVien { get; set; }
        public int MaDotDangKy { get; set; }

        [Display(Name = "Ngày kết thúc mới")]
        public DateTime NgayKetThucMoi { get; set; }

        [Display(Name = "Lý do")]
        public string? LyDo { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ghi chú quản lý")]
        public string? GhiChuQuanLy { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Ngày duyệt")]
        public DateTime? NgayDuyet { get; set; }
    }

    public class DichVu
    {
        public int MaDichVu { get; set; }

        [Display(Name = "Tên dịch vụ")]
        public string TenDichVu { get; set; } = "";

        [Display(Name = "Đơn giá")]
        public decimal DonGia { get; set; }

        [Display(Name = "Đơn vị tính")]
        public string? DonViTinh { get; set; }

        [Display(Name = "Loại dịch vụ")]
        public string LoaiDichVu { get; set; } = "";

        [Display(Name = "Đang sử dụng")]
        public bool DangSuDung { get; set; }
    }

    public class DangKyDichVuCaNhan
    {
        public int MaDangKyDichVu { get; set; }

        public int MaSinhVien { get; set; }

        public int MaDichVu { get; set; }

        [Display(Name = "Ngày đăng ký")]
        public DateTime NgayDangKy { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ghi chú quản lý")]
        public string? GhiChuQuanLy { get; set; }

        [Display(Name = "Mã hóa đơn")]
        public int? MaHoaDon { get; set; }
    }
    public class ChiSoDichVuPhong
    {
        public int MaChiSo { get; set; }
        public int MaPhong { get; set; }
        public int MaDichVu { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }

        [Display(Name = "Chỉ số cũ")]
        public int ChiSoCu { get; set; }

        [Display(Name = "Chỉ số mới")]
        public int ChiSoMoi { get; set; }

        [Display(Name = "Đơn giá")]
        public decimal DonGia { get; set; }
    }

    public class HoaDon
    {



        public int MaHoaDon { get; set; }
        public int MaSinhVien { get; set; }
        public int MaPhong { get; set; }

        public int Thang { get; set; }
        public int Nam { get; set; }

        [Display(Name = "Tiền phòng")]
        public decimal TienPhong { get; set; }

        [Display(Name = "Tiền dịch vụ")]
        public decimal TienDichVu { get; set; }

        [Display(Name = "Tiền phạt")]
        public decimal TienPhat { get; set; }

        [Display(Name = "Tổng tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Loại hóa đơn")]
        public string? LoaiHoaDon { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

       

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Ngày thanh toán")]
        public DateTime? NgayThanhToan { get; set; }
    }

    public class ChiTietHoaDon
    {
        public int MaChiTietHoaDon { get; set; }
        public int MaHoaDon { get; set; }

        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; } = "";

        [Display(Name = "Số lượng")]
        public decimal SoLuong { get; set; }

        [Display(Name = "Đơn giá")]
        public decimal DonGia { get; set; }

        [Display(Name = "Thành tiền")]
        public decimal ThanhTien { get; set; }
    }

    public class ThanhToan
    {
        public string? TrangThai { get; set; }

        public string? MinhChungThanhToan { get; set; }
        public int MaThanhToan { get; set; }
        public int MaHoaDon { get; set; }

        [Display(Name = "Ngày thanh toán")]
        public DateTime NgayThanhToan { get; set; }

        [Display(Name = "Số tiền")]
        public decimal SoTien { get; set; }

        [Display(Name = "Hình thức thanh toán")]
        public string? HinhThucThanhToan { get; set; }

        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
    }

    public class ThietBi
    {
        public int MaThietBi { get; set; }

        [Display(Name = "Tên thiết bị")]
        public string TenThietBi { get; set; } = "";

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
    }

    public class ThietBiTrongPhong
    {
        public int MaThietBiTrongPhong { get; set; }
        public int MaPhong { get; set; }
        public int MaThietBi { get; set; }

        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }
    }

    public class KhaiBaoHuHong
    {
        public int MaKhaiBao { get; set; }
        public int MaSinhVien { get; set; }
        public int MaPhong { get; set; }
        public int? MaThietBi { get; set; }

        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = "";

        [Display(Name = "Nội dung")]
        public string? NoiDung { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ghi chú quản lý")]
        public string? GhiChuQuanLy { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Ngày xử lý")]
        public DateTime? NgayXuLy { get; set; }
    }

    public class YeuCauChuyenPhong
    {
        public int MaYeuCau { get; set; }
        public int MaSinhVien { get; set; }
        public int MaPhongHienTai { get; set; }
        public int MaPhongMuonChuyen { get; set; }

        [Display(Name = "Lý do")]
        public string? LyDo { get; set; }

        [Display(Name = "Trạng thái")]
        public string? TrangThai { get; set; }

        [Display(Name = "Ghi chú quản lý")]
        public string? GhiChuQuanLy { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Ngày xử lý")]
        public DateTime? NgayXuLy { get; set; }
    }

    public class ViPham
    {
        public int MaViPham { get; set; }
        public int MaSinhVien { get; set; }

        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = "";

        [Display(Name = "Nội dung")]
        public string? NoiDung { get; set; }

        [Display(Name = "Số tiền phạt")]
        public decimal SoTienPhat { get; set; }

        [Display(Name = "Ngày vi phạm")]
        public DateTime NgayViPham { get; set; }

        [Display(Name = "Người tạo")]
        public int? NguoiTao { get; set; }
    }

    public class LichSuThaoTac
    {
        public int MaLichSu { get; set; }
        public int? MaTaiKhoan { get; set; }

        [Display(Name = "Tên hành động")]
        public string? TenHanhDong { get; set; }

        [Display(Name = "Nội dung")]
        public string? NoiDung { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }
    }
}
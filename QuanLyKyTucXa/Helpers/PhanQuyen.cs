using Microsoft.AspNetCore.Mvc;

namespace QuanLyKyTucXa.Helpers
{
    public static class PhanQuyen
    {
        public static bool LaAdmin(HttpContext httpContext)
        {
            var maTaiKhoan = httpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = httpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 1;
        }

        public static bool LaSinhVien(HttpContext httpContext)
        {
            var maTaiKhoan = httpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = httpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 2;
        }

        public static bool LaNhanVien(HttpContext httpContext)
        {
            var maTaiKhoan = httpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = httpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && maQuyen == 3;
        }

        public static bool LaAdminHoacNhanVien(HttpContext httpContext)
        {
            var maTaiKhoan = httpContext.Session.GetInt32("MaTaiKhoan");
            var maQuyen = httpContext.Session.GetInt32("MaQuyen");

            return maTaiKhoan != null && (maQuyen == 1 || maQuyen == 3);
        }
    }
}
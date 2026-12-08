using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class TaiKhoanController : Controller
    {
        private DuLieu dl = new DuLieu();

        public ActionResult DangNhap() { return View(); }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangNhap(string email, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Error = "Nhập đủ thông tin";
                return View();
            }

            int id = 0;
            string hoTen = null;
            List<string> roles = new List<string>();
            NhanVien nv = dl.KiemTraNhanVien(email.Trim(), matKhau);
            bool laNhanVien = nv != null;
            if (laNhanVien)
            {
                id = nv.MaNV;
                hoTen = nv.HoTen;
                roles = dl.LayQuyenNhanVien(id);
            }
            else
            {
                KhachHang kh = dl.KiemTraKhachHang(email.Trim(), matKhau);
                if (kh != null) { id = kh.MaKH; hoTen = kh.HoTen; }
            }
            if (id == 0 || (laNhanVien && !roles.Any(x => Quyen.VaiTro.Contains(x))))
            {
                ViewBag.Error = "Thông tin đăng nhập không đúng hoặc tài khoản chưa được cấp quyền.";
                return View();
            }

            // Lưu thông tin phiên đăng nhập, giữ giỏ hàng của khách.
            var voucher = Session["MaVoucher"];
            var cart = Session["Cart"];
            Session.Clear();
            if (!laNhanVien && cart != null && voucher != null) Session["MaVoucher"] = voucher;
            if (cart != null && !laNhanVien) Session["Cart"] = cart;
            Session[laNhanVien ? "MaNV" : "MaKH"] = id;
            Session["HoTen"] = hoTen;
            if (laNhanVien)
            {
                Session["PhienNV"] = PhienNhanVien.Version(id);
                Session["Quyen"] = roles.ToArray();
                if (roles.Contains(Quyen.Admin)) Session["Admin"] = id;
                if (roles.Contains(Quyen.Admin) || roles.Contains(Quyen.Kho))
                    return RedirectToAction("Index", "Hoa");
                return RedirectToAction("DonHang", "GioHang");
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult DangKy() { return View(); }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangKy(string hoTen, string email, string soDT, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(hoTen) || hoTen.Length > 100 ||
                string.IsNullOrWhiteSpace(email) || email.Length > 100 ||
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) ||
                string.IsNullOrWhiteSpace(soDT) || soDT.Length > 15 ||
                string.IsNullOrEmpty(matKhau) || matKhau.Length < 8)
            {
                ViewBag.Error = "Thông tin không hợp lệ; mật khẩu ít nhất 8 ký tự.";
                return View();
            }
            KhachHang kh = new KhachHang { HoTen = hoTen.Trim(), Email = email.Trim(), SoDT = soDT.Trim(), MatKhau = matKhau };
            if (!dl.ThemKhachHang(kh))
            {
                ViewBag.Error = "Email hoặc số điện thoại đã tồn tại";
                return View();
            }
            return RedirectToAction("DangNhap");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DangXuat()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult ThongTin()
        {
            if (!(Session["MaKH"] is int)) return RedirectToAction("DangNhap");
            int maKH = (int)Session["MaKH"];
            KhachHang kh = dl.LayKhachHang(maKH);
            if (kh == null) return RedirectToAction("Index", "Home");
            ViewBag.DonHang = dl.LayDonHang(maKH, false, false);
            return View(kh);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ThongTin(KhachHang kh)
        {
            if (!(Session["MaKH"] is int) || (int)Session["MaKH"] != kh.MaKH)
                return new HttpStatusCodeResult(403);
            if (string.IsNullOrWhiteSpace(kh.HoTen) || kh.HoTen.Length > 100 ||
                (!string.IsNullOrEmpty(kh.SoDT) && kh.SoDT.Length > 15) ||
                (!string.IsNullOrEmpty(kh.DiaChi) && kh.DiaChi.Length > 200))
            {
                ViewBag.Error = "Thông tin không hợp lệ.";
                ViewBag.DonHang = dl.LayDonHang(kh.MaKH, false, false);
                return View(kh);
            }
            if (dl.CapNhatKhachHang(kh))
            {
                Session["HoTen"] = kh.HoTen;
                TempData["Success"] = "Đã cập nhật hồ sơ.";
                return RedirectToAction("ThongTin");
            }
            ViewBag.Error = "Không thể cập nhật hồ sơ.";
            ViewBag.DonHang = dl.LayDonHang(kh.MaKH, false, false);
            return View(kh);
        }
    }

    // Kiểm tra quyền theo mã nhân viên trong Session; dữ liệu quyền lấy từ Model.
    public static class Quyen
    {
        public const string Admin = "Admin", BanHang = "Nhân viên bán hàng", Kho = "Quản lý kho", GiaoHang = "Nhân viên giao hàng";
        public static readonly string[] VaiTro = { Admin, BanHang, Kho, GiaoHang };

        public static string[] Lay(HttpSessionStateBase session)
        {
            if (!(session["MaNV"] is int)) return new string[0];
            // Tái sử dụng kết quả trong cùng một request, kiểm tra lại quyền ở request sau.
            var ctx = HttpContext.Current;
            const string key = "Hoa.Roles";
            if (ctx != null && ctx.Items[key] is string[]) return (string[])ctx.Items[key];
            string[] roles = new DuLieu().LayQuyenNhanVien((int)session["MaNV"]).ToArray();
            if (ctx != null) ctx.Items[key] = roles;
            return roles;
        }
        public static bool Co(HttpSessionStateBase s, string role) { return Lay(s).Contains(role); }
        public static bool LaNhanVien(HttpSessionStateBase s) { return s["MaNV"] is int || s["Admin"] is int; }
        public static bool MuaHang(HttpSessionStateBase s) { return !LaNhanVien(s); }
        public static bool QuanLyDon(HttpSessionStateBase s) { return Co(s, Admin) || Co(s, BanHang) || Co(s, GiaoHang); }
        public static bool XemDon(HttpSessionStateBase s) { return s["MaKH"] is int || QuanLyDon(s); }
    }
}

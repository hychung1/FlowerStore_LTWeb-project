using System;
using System.Linq;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    // Các trang quản lý dùng chung một quyền Admin, theo cách kiểm tra Session của bài học.
    public class QuanLyController : Controller
    {
        private DuLieu dl = new DuLieu();

        private ActionResult KiemTraQuyen()
        {
            if (Session["HoTen"] == null) return RedirectToAction("DangNhap", "TaiKhoan");
            return Quyen.Co(Session, Quyen.Admin) ? null : new HttpStatusCodeResult(403);
        }

        private static readonly string[] QuyenNhanVien = { Quyen.BanHang, Quyen.Kho, Quyen.GiaoHang };

        public ActionResult NhanVien()
        {
            return KiemTraQuyen() ?? View(dl.DanhSachNhanVien());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult TrangThaiNhanVien(int id, bool? hoatDong)
        {
            var loi = KiemTraQuyen();
            if (loi != null) return loi;
            if (!hoatDong.HasValue || id == (int)Session["MaNV"] ||
                !dl.DoiTrangThaiNhanVien(id, hoatDong.Value))
                TempData["Error"] = "Không thể thay đổi tài khoản này hoặc trạng thái đã thay đổi.";
            else
            {
                if (!hoatDong.Value) PhienNhanVien.ThuHoi(id);
                TempData["Success"] = hoatDong.Value ? "Đã mở lại tài khoản." : "Đã khóa tài khoản nhân viên.";
            }
            return RedirectToAction("NhanVien");
        }

        public ActionResult ThemNhanVien()
        {
            return KiemTraQuyen() ?? View(QuyenNhanVien);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ThemNhanVien(string hoTen, string email, string matKhau, int? vaiTro)
        {
            var loi = KiemTraQuyen();
            if (loi != null) return loi;
            email = (email ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(hoTen) || hoTen.Length > 100 || email.Length > 100 ||
                !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) ||
                string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8 || matKhau.Length > 128 ||
                !vaiTro.HasValue || vaiTro < 0 || vaiTro >= QuyenNhanVien.Length)
                ModelState.AddModelError("", "Kiểm tra họ tên, email, mật khẩu và quyền được chọn.");
            if (ModelState.IsValid)
            {
                string quyen = QuyenNhanVien[vaiTro.Value];
                if (dl.ThemNhanVien(hoTen.Trim(), email, matKhau, quyen))
                {
                    TempData["Success"] = "Đã tạo tài khoản " + email + " với quyền " + quyen + ".";
                    return RedirectToAction("ThemNhanVien");
                }
                ModelState.AddModelError("", "Email đã được sử dụng hoặc quyền chưa có trong hệ thống.");
            }
            return View(QuyenNhanVien);
        }

        public ActionResult LoaiHoa()
        {
            ActionResult kq = KiemTraQuyen();
            return kq ?? View(dl.GetLoaiHoa());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ThemLoai(string tenLoai)
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            if (string.IsNullOrWhiteSpace(tenLoai) || tenLoai.Length > 100)
                TempData["Error"] = "Tên loại hoa không hợp lệ.";
            else if (!dl.ThemLoaiHoa(tenLoai.Trim()))
                TempData["Error"] = "Tên loại hoa đã tồn tại.";
            else TempData["Success"] = "Đã thêm loại hoa.";
            return RedirectToAction("LoaiHoa");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult SuaLoai(int maLoai, string tenLoai)
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            if (string.IsNullOrWhiteSpace(tenLoai) || tenLoai.Length > 100 ||
                !dl.SuaLoaiHoa(maLoai, tenLoai.Trim()))
                TempData["Error"] = "Không thể cập nhật loại hoa (trùng tên hoặc không tồn tại).";
            else TempData["Success"] = "Đã cập nhật loại hoa.";
            return RedirectToAction("LoaiHoa");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult XoaLoai(int maLoai)
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            if (!dl.XoaLoaiHoa(maLoai))
                TempData["Error"] = "Không thể xóa loại hoa đang có sản phẩm.";
            else TempData["Success"] = "Đã xóa loại hoa.";
            return RedirectToAction("LoaiHoa");
        }

        public ActionResult KhachHang()
        {
            ActionResult kq = KiemTraQuyen();
            return kq ?? View(dl.LayDanhSachKhachHang());
        }

        public ActionResult Voucher()
        {
            ActionResult kq = KiemTraQuyen();
            return kq ?? View(dl.LayDanhSachVoucher());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult LuuVoucher(Voucher v)
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            bool hopLe = !string.IsNullOrWhiteSpace(v.MaVoucher) && v.MaVoucher.Length <= 20 &&
                !string.IsNullOrWhiteSpace(v.TenVoucher) && v.GiaTri >= 0 && v.SoLuongDung >= 0 &&
                (v.DonHangToiThieu ?? 0) >= 0 && (v.GiamToiDa ?? 0) >= 0 &&
                (v.LoaiGiamGia == "TIENMAT" || v.LoaiGiamGia == "PHANTRAM");
            if (!hopLe)
                TempData["Error"] = "Thông tin voucher không hợp lệ.";
            else
            {
                v.MaVoucher = v.MaVoucher.Trim();
                v.TenVoucher = v.TenVoucher.Trim();
                bool them = dl.LayVoucher(v.MaVoucher) == null;
                if (!dl.LuuVoucher(v, them)) TempData["Error"] = "Mã voucher đã tồn tại.";
                else TempData["Success"] = "Đã lưu voucher.";
            }
            return RedirectToAction("Voucher");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult XoaVoucher(string maVoucher)
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            if (!dl.XoaVoucher(maVoucher))
                TempData["Error"] = "Không thể xóa voucher.";
            else TempData["Success"] = "Đã xóa voucher.";
            return RedirectToAction("Voucher");
        }

        public ActionResult ThongKe()
        {
            ActionResult kq = KiemTraQuyen();
            if (kq != null) return kq;
            ViewBag.Nam = DateTime.Now.Year;
            return View();
        }

        public JsonResult DoanhThu(int nam)
        {
            if (!Quyen.Co(Session, Quyen.Admin)) return Json(null, JsonRequestBehavior.AllowGet);
            string[] labels = Enumerable.Range(1, 12).Select(m => "Tháng " + m).ToArray();
            return Json(new { labels = labels, data = dl.ThongKeThang(nam) }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult TopHoa()
        {
            if (!Quyen.Co(Session, Quyen.Admin)) return Json(null, JsonRequestBehavior.AllowGet);
            var top = dl.ThongKeTopHoa();
            return Json(new { labels = top.Select(x => x.Key).ToArray(), data = top.Select(x => x.Value).ToArray() },
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult TongQuan()
        {
            if (!Quyen.Co(Session, Quyen.Admin)) return Json(null, JsonRequestBehavior.AllowGet);
            return Json(dl.TongQuan(), JsonRequestBehavior.AllowGet);
        }
    }
}

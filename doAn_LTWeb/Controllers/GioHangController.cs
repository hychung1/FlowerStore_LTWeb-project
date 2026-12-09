using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class GioHangController : Controller
    {
        private DuLieu dl = new DuLieu();
        private GioHang LayGioHang()
        {
            GioHang gh = Session["Cart"] as GioHang;
            if (gh == null)
            {
                gh = new GioHang();
                // Chuyển giỏ cũ sang List nếu đang có phiên từ bản trước.
                var cu = Session["Cart"] as Dictionary<int, int>;
                if (cu != null)
                    foreach (var item in cu) gh.DanhSach.Add(new CartItem { MaHoa = item.Key, SoLuong = item.Value });
                Session["Cart"] = gh;
            }
            return gh;
        }
        private bool TatCaDon { get { return Quyen.Co(Session, Quyen.Admin) || Quyen.Co(Session, Quyen.BanHang); } }
        private bool GiaoHang { get { return Quyen.Co(Session, Quyen.GiaoHang); } }
        private int MaKhach { get { return Session["MaKH"] is int ? (int)Session["MaKH"] : -1; } }
        private ActionResult KhongCoQuyen()
        {
            if (Session["HoTen"] == null) return RedirectToAction("DangNhap", "TaiKhoan");
            return new HttpStatusCodeResult(403);
        }
        private decimal TongGioHang(GioHang gh)
        {
            decimal tong = 0;
            foreach (CartItem item in gh.DanhSach)
            {
                Hoa hoa = dl.GetHoaById(item.MaHoa);
                if (hoa != null) tong += hoa.GiaBan * item.SoLuong;
            }
            return tong;
        }
        // Tính tổng tiền hàng + giảm giá voucher cho giỏ hiện tại (dùng chung cho trang giỏ và AJAX).
        private decimal TinhTongGioHang(GioHang gh, out decimal giam, out string maVoucher)
        {
            decimal tong = TongGioHang(gh);
            giam = 0;
            maVoucher = Session["MaVoucher"] as string;
            if (!string.IsNullOrEmpty(maVoucher))
            {
                string loi;
                giam = dl.TinhGiamGia(maVoucher, tong, out loi);
                if (giam <= 0) { Session.Remove("MaVoucher"); Session.Remove("GiamGia"); maVoucher = null; }
                else Session["GiamGia"] = giam;
            }
            return tong;
        }
        private static string Csv(string s) { return "\"" + (s ?? "").Replace("\"", "\"\"") + "\""; }

        public ActionResult DonHang()
        {
            if (!Quyen.XemDon(Session)) return KhongCoQuyen();
            return View(dl.LayDonHang(MaKhach, TatCaDon, GiaoHang));
        }
        public ActionResult ChiTietDonHang(int id)
        {
            if (!Quyen.XemDon(Session)) return KhongCoQuyen();
            HoaDon don = dl.LayHoaDon(id, MaKhach, TatCaDon, GiaoHang);
            if (don == null) return HttpNotFound();
            Dictionary<int, string> tenHoa;
            List<CT_HoaDon> chiTiet = dl.LayChiTietHoaDon(id, out tenHoa);
            ViewBag.ThanhToan = dl.LayThanhToan(id);
            ViewBag.Don = don;
            ViewBag.Names = tenHoa;
            return View(chiTiet);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CapNhatTrangThai(int id, string trangThai)
        {
            bool admin = Quyen.Co(Session, Quyen.Admin);
            if (trangThai != "Đang giao" && trangThai != "Hoàn thành") return new HttpStatusCodeResult(400);
            if (!admin && !(trangThai == "Đang giao" ? Quyen.Co(Session, Quyen.BanHang) : GiaoHang))
                return new HttpStatusCodeResult(403);
            if (dl.CapNhatTrangThaiDon(id, trangThai, (int)Session["MaNV"]))
                TempData["Success"] = "Đã cập nhật đơn hàng.";
            else TempData["Error"] = "Đơn hàng không tồn tại hoặc trạng thái đã thay đổi.";
            return RedirectToAction("DonHang");
        }
        public ActionResult Index()
        {
            if (!Quyen.MuaHang(Session)) return new HttpStatusCodeResult(403);
            GioHang gh = LayGioHang();
            List<Hoa> list = new List<Hoa>();
            foreach (CartItem item in gh.DanhSach)
            {
                Hoa hoa = dl.GetHoaById(item.MaHoa);
                if (hoa != null) list.Add(hoa);
            }
            ViewBag.Cart = gh;
            decimal giam;
            string maVoucher;
            decimal tong = TinhTongGioHang(gh, out giam, out maVoucher);
            ViewBag.MaVoucher = maVoucher;
            ViewBag.GiamGia = giam;
            ViewBag.TongTien = tong;
            ViewBag.ThanhToan = Math.Max(0, tong - giam);
            return View(list);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ApDungVoucher(string maVoucher)
        {
            if (!Quyen.MuaHang(Session)) return new HttpStatusCodeResult(403);
            string ma = (maVoucher ?? "").Trim();
            string loi = null;
            decimal giam = string.IsNullOrEmpty(ma) ? 0 : dl.TinhGiamGia(ma, TongGioHang(LayGioHang()), out loi);
            if (giam <= 0)
            {
                TempData["Error"] = string.IsNullOrEmpty(ma) ? "Nhập mã voucher." : loi;
            }
            else
            {
                Session["MaVoucher"] = ma;
                Session["GiamGia"] = giam;
                TempData["Success"] = "Áp dụng voucher thành công.";
            }
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult BoVoucher()
        {
            Session.Remove("MaVoucher");
            Session.Remove("GiamGia");
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ThemGioHang(int id, string returnUrl)
        {
            bool ajax = Request.IsAjaxRequest();
            if (!Quyen.MuaHang(Session))
            {
                if (ajax)
                {
                    Response.StatusCode = 403;
                    Response.TrySkipIisCustomErrors = true;
                    return Json(new { success = false, message = "Bạn không có quyền mua hàng." });
                }
                return new HttpStatusCodeResult(403);
            }

            GioHang gh = LayGioHang();
            Hoa hoa = dl.GetHoaById(id);
            bool thanhCong = ModelState.IsValid && hoa != null && hoa.TrangThai
                && gh.SoLuong(id) < hoa.SoLuongTon;
            string thongBao;
            if (thanhCong)
            {
                gh.Them(id);
                Session["Cart"] = gh;
                thongBao = "Đã thêm hoa vào giỏ hàng.";
            }
            else
            {
                thongBao = "Hoa không còn đủ hàng.";
            }

            // AJAX chỉ trả dữ liệu JSON, không chuyển trang.
            if (ajax)
            {
                return Json(new { success = thanhCong, message = thongBao,
                    count = gh.TongSoLuong() });
            }

            // Giữ cách hoạt động cũ nếu trình duyệt không dùng JavaScript.
            TempData[thanhCong ? "CartSuccess" : "CartError"] = thongBao;
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CapNhatGioHang(int id, int soLuong)
        {
            if (!Quyen.MuaHang(Session)) return new HttpStatusCodeResult(403);
            GioHang gh = LayGioHang();
            Hoa hoa = dl.GetHoaById(id);
            bool hopLe = true;
            string thongBao = null;
            if (!ModelState.IsValid) { hopLe = false; thongBao = "Số lượng không hợp lệ"; }
            else if (soLuong == 0) gh.Xoa(id);
            else if (hoa != null && hoa.TrangThai && soLuong > 0 && soLuong <= hoa.SoLuongTon && gh.SoLuong(id) > 0)
                gh.CapNhat(id, soLuong);
            else { hopLe = false; thongBao = "Số lượng không hợp lệ"; }
            Session["Cart"] = gh;

            // AJAX: trả tổng tiền mới để trang giỏ tự cập nhật, không tải lại.
            if (Request.IsAjaxRequest())
            {
                decimal giam;
                string maVoucher;
                decimal tong = TinhTongGioHang(gh, out giam, out maVoucher);
                decimal donGia = hoa != null ? hoa.GiaBan : 0;
                return Json(new
                {
                    success = hopLe,
                    message = thongBao,
                    soLuong = gh.SoLuong(id),
                    subtotalText = (donGia * gh.SoLuong(id)).ToString("N0"),
                    tongTienText = tong.ToString("N0"),
                    giamGiaText = giam.ToString("N0"),
                    thanhToanText = Math.Max(0, tong - giam).ToString("N0")
                });
            }

            if (!hopLe) TempData["Error"] = thongBao;
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult XoaGioHang(int id)
        {
            if (!Quyen.MuaHang(Session)) return new HttpStatusCodeResult(403);
            GioHang gh = LayGioHang();
            gh.Xoa(id);
            Session["Cart"] = gh;
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult ThuTien(int id)
        {
            if (!(TatCaDon || GiaoHang)) return new HttpStatusCodeResult(403);
            if (!dl.XacNhanThuTien(id)) return new HttpStatusCodeResult(409);
            // Đơn đã giao xong mới xác nhận được thanh toán; gửi mail báo khách.
            GuiMail.GuiXacNhanThanhToan(dl.LayKhachHangTheoDon(id), dl.LayHoaDon(id, MaKhach, true, false));
            TempData["Success"] = "Đã xác nhận thanh toán.";
            return RedirectToAction("ChiTietDonHang", new { id = id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult HuyDonHang(int id, string lyDo)
        {
            if (!(Quyen.Co(Session, Quyen.Admin) || Quyen.Co(Session, Quyen.BanHang)))
                return new HttpStatusCodeResult(403);
            lyDo = (lyDo ?? "").Trim();
            if (lyDo.Length == 0 || lyDo.Length > 200)
            {
                TempData["Error"] = "Nhập lý do hủy (tối đa 200 ký tự).";
                return RedirectToAction("DonHang");
            }
            if (!dl.HuyDonHang(id, lyDo, Session["MaNV"] as int?))
            {
                TempData["Error"] = "Chỉ có thể hủy đơn đang chờ xử lý.";
                return RedirectToAction("DonHang");
            }
            GuiMail.GuiHuyDon(dl.LayKhachHangTheoDon(id), dl.LayHoaDon(id, 0, true, false), lyDo);
            TempData["Success"] = "Đã hủy đơn hàng và gửi email cho khách.";
            return RedirectToAction("DonHang");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult DatHang(string diaChi, string soDT, string hinhThuc="COD")
        {
            if (!Quyen.MuaHang(Session)) return new HttpStatusCodeResult(403);
            if (!(Session["MaKH"] is int)) return RedirectToAction("DangNhap", "TaiKhoan");
            GioHang gh = LayGioHang();
            if (gh.DanhSach.Count == 0 || string.IsNullOrWhiteSpace(diaChi) || diaChi.Length > 200 || string.IsNullOrWhiteSpace(soDT) || soDT.Length > 15)
            {
                TempData["Error"] = "Kiểm tra giỏ hàng và thông tin giao hàng";
                return RedirectToAction("Index");
            }
            string loi;
            string maVoucher = Session["MaVoucher"] as string;
            decimal giam = 0;
            if (!string.IsNullOrEmpty(maVoucher))
            {
                decimal tong = TongGioHang(gh);
                giam = dl.TinhGiamGia(maVoucher, tong, out loi);
                if (giam <= 0) { TempData["Error"] = loi; return RedirectToAction("Index"); }
            }
            int id = dl.TaoDonHang(MaKhach, diaChi, soDT, gh, maVoucher, giam, out loi, hinhThuc);
            if (id > 0)
            {
                Session["Cart"] = new GioHang();
                Session.Remove("MaVoucher");
                Session.Remove("GiamGia");
                GuiMail.GuiDatHang(dl.LayKhachHang(MaKhach), dl.LayHoaDon(id, MaKhach, true, false));
                TempData["Success"] = "Đặt hàng thành công. Mã đơn: " + id;
                return RedirectToAction("ChiTietDonHang", new { id=id });
            }
            else TempData["Error"] = loi;
            return RedirectToAction("Index");
        }
        public ActionResult XuatDonHang()
        {
            if (!TatCaDon) return new HttpStatusCodeResult(403);
            StringBuilder csv = new StringBuilder();
            csv.AppendLine("MaHD,NgayLap,TongThanhToan,TrangThai,DiaChiGiao,SDTGiao");
            foreach (HoaDon h in dl.LayDonHang(0, true, false))
                csv.AppendLine(string.Join(",", h.MaHD, Csv(h.NgayLap.HasValue ? h.NgayLap.Value.ToString("dd/MM/yyyy HH:mm") : ""),
                    h.TongThanhToan.ToString("F2"), Csv(h.TrangThai), Csv(h.DiaChiGiao), Csv(h.SDTGiao)));
            byte[] file = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(file, "text/csv", "DonHang.csv");
        }
    }
}

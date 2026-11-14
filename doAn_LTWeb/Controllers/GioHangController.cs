using System;
using System.Collections.Generic;
using System.Linq;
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
            return View(list);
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
            if (!ModelState.IsValid) TempData["Error"] = "Số lượng không hợp lệ";
            else if (soLuong == 0) gh.Xoa(id);
            else if (hoa != null && hoa.TrangThai && soLuong > 0 && soLuong <= hoa.SoLuongTon && gh.SoLuong(id) > 0)
                gh.CapNhat(id, soLuong);
            else TempData["Error"] = "Số lượng không hợp lệ";
            Session["Cart"] = gh;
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
        public ActionResult DatHang(string diaChi, string soDT)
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
            int id = dl.TaoDonHang(MaKhach, diaChi, soDT, gh, out loi);
            if (id > 0)
            {
                Session["Cart"] = new GioHang();
                TempData["Success"] = "Đặt hàng thành công. Mã đơn: " + id;
            }
            else TempData["Error"] = loi;
            return RedirectToAction("Index");
        }
    }
}

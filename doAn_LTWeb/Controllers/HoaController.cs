using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class HoaController : Controller
    {
        private DuLieu dl = new DuLieu();
        private bool Admin { get { return Quyen.Co(Session, Quyen.Admin); } }
        private ActionResult KhongCoQuyen()
        {
            if (Session["HoTen"] == null) return RedirectToAction("DangNhap", "TaiKhoan");
            return new HttpStatusCodeResult(403);
        }
        public ActionResult Details(int id)
        {
            Hoa hoa = dl.GetHoaById(id);
            if (hoa == null || !hoa.TrangThai) return HttpNotFound();
            ViewBag.CungLoai = dl.GetDanhSachHoa(null, hoa.DanhMuc).Where(x => x.MaHoa != id).Take(4).ToList();
            return View(hoa);
        }
        public ActionResult Index()
        {
            if (!Admin && !Quyen.Co(Session, Quyen.Kho)) return KhongCoQuyen();
            return View(dl.GetDanhSachHoa(null, null, true));
        }
        private void Loai(Hoa hoa)
        {
            ViewBag.Loai = new SelectList(dl.GetLoaiHoa(), "MaLoai", "TenLoai", hoa.MaLoai);
        }
        public ActionResult Create()
        {
            if (!Admin) return KhongCoQuyen();
            Hoa hoa = new Hoa { TrangThai = true };
            Loai(hoa);
            return View("Edit", hoa);
        }
        public ActionResult Edit(int id)
        {
            if (!Admin) return KhongCoQuyen();
            Hoa hoa = dl.GetHoaById(id);
            if (hoa == null) return HttpNotFound();
            Loai(hoa);
            return View(hoa);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Save(Hoa h, HttpPostedFileBase anhFile)
        {
            if (!Admin) return new HttpStatusCodeResult(403);
            // Kiểm tra dữ liệu được gửi từ form qua Model Binding.
            if (string.IsNullOrWhiteSpace(h.TenHoa) || h.TenHoa.Length > 200 ||
                h.GiaBan < 0 || h.GiaGoc < 0 || h.SoLuongTon < 0 ||
                !dl.GetLoaiHoa().Any(x => x.MaLoai == h.MaLoai))
                ModelState.AddModelError("", "Thông tin hoa không hợp lệ.");
            if (anhFile != null && anhFile.ContentLength > 0)
            {
                string ext = Path.GetExtension(anhFile.FileName).ToLowerInvariant();
                if ((ext != ".jpg" && ext != ".jpeg" && ext != ".png") || anhFile.ContentLength > 2 * 1024 * 1024)
                    ModelState.AddModelError("", "Ảnh phải là JPG/PNG và không quá 2MB.");
                else if (ModelState.IsValid)
                {
                    string tenAnh = "hoa_" + DateTime.Now.Ticks + ext;
                    anhFile.SaveAs(Server.MapPath("~/Images/hoa/" + tenAnh));
                    h.HinhAnh = tenAnh;
                }
            }
            if (!ModelState.IsValid)
            {
                Loai(h);
                return View("Edit", h);
            }
            dl.LuuHoa(h);
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult CapNhatTon(int id, int soLuong)
        {
            if (!Admin && !Quyen.Co(Session, Quyen.Kho)) return new HttpStatusCodeResult(403);
            if (!ModelState.IsValid || soLuong < 0)
            {
                TempData["Error"] = "Số lượng tồn không hợp lệ.";
                return RedirectToAction("Index");
            }
            if (!dl.CapNhatTonKho(id, soLuong)) return HttpNotFound();
            TempData["Success"] = "Đã cập nhật tồn kho.";
            return RedirectToAction("Index");
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!Admin) return new HttpStatusCodeResult(403);
            // Ngừng bán thay vì xóa vật lý để giữ lịch sử hóa đơn.
            dl.NgungBan(id);
            return RedirectToAction("Index");
        }
    }
}

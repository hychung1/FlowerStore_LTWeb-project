using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class HoaController : Controller
    {
        // GET: Hoa
        // hello testing 123
        // hello2
        private static List<Hoa> GetDanhSachHoa()
        {
            return new List<Hoa>
            {
                new Hoa { MaHoa = 1, TenHoa = "Nắng Ấm Yêu Thương", GiaGoc = 550000, GiaKhuyenMai = 490000, HinhAnh = "hoa1.jpg", DanhMuc = "Hoa Sinh Nhật", MoTa = "Bó hoa hướng dương kết hợp hoa cúc calimero vàng rực rỡ." },
                new Hoa { MaHoa = 2, TenHoa = "Ngọt Ngào Tuổi Trẻ", GiaGoc = 650000, GiaKhuyenMai = 580000, HinhAnh = "hoa2.jpg", DanhMuc = "Hoa Sinh Nhật", MoTa = "Hoa hồng kem dâu nhẹ nhàng dành tặng người thân yêu." },
                new Hoa { MaHoa = 3, TenHoa = "Thành Công Rực Rỡ", GiaGoc = 1200000, GiaKhuyenMai = 1050000, HinhAnh = "hoa3.jpg", DanhMuc = "Hoa Khai Trương", MoTa = "Lẵng hoa khai trương kết hợp hoa hồng đỏ và đồng tiền." },
                new Hoa { MaHoa = 4, TenHoa = "Vững Bước Vươn Xa", GiaGoc = 1500000, GiaKhuyenMai = 1350000, HinhAnh = "hoa4.jpg", DanhMuc = "Hoa Khai Trương", MoTa = "Kệ hoa 2 tầng sang trọng tông màu vàng đỏ chủ đạo." },
                new Hoa { MaHoa = 5, TenHoa = "E Ắp Duyên Thầm", GiaGoc = 450000, GiaKhuyenMai = 390000, HinhAnh = "hoa5.jpg", DanhMuc = "Hoa Cưới", MoTa = "Bó hoa cầm tay cô dâu bằng hoa baby trắng tinh khôi." },
                new Hoa { MaHoa = 6, TenHoa = "Giây Phút Phút Giây", GiaGoc = 850000, GiaKhuyenMai = 750000, HinhAnh = "hoa6.jpg", DanhMuc = "Hoa Cưới", MoTa = "Hoa cầm tay cô dâu hoa tulip trắng kết hợp tulip hồng." },
                new Hoa { MaHoa = 7, TenHoa = "Lan Hồ Điệp Trắng Tinh Khôi", GiaGoc = 2000000, GiaKhuyenMai = 1800000, HinhAnh = "hoa7.jpg", DanhMuc = "Lan Hồ Điệp", MoTa = "Chậu lan hồ điệp trắng 5 cành sang trọng chậu sứ." },
                new Hoa { MaHoa = 8, TenHoa = "Lan Hồ Điệp Tím Quý Phái", GiaGoc = 2500000, GiaKhuyenMai = 2200000, HinhAnh = "hoa8.jpg", DanhMuc = "Lan Hồ Điệp", MoTa = "Chậu lan hồ điệp tím 7 cành đại diện cho sự thịnh vượng." },
                new Hoa { MaHoa = 9, TenHoa = "Kính Viếng - Giọt Lệ Tình", GiaGoc = 700000, GiaKhuyenMai = 650000, HinhAnh = "hoa9.jpg", DanhMuc = "Hoa Chia Buồn", MoTa = "Vòng hoa chia buồn truyền thống tông màu trắng xám." },
                new Hoa { MaHoa = 10, TenHoa = "Bình Yên Phương Xa", GiaGoc = 900000, GiaKhuyenMai = 850000, HinhAnh = "hoa10.jpg", DanhMuc = "Hoa Chia Buồn", MoTa = "Kệ hoa chia buồn kiểu hiện đại tông hoa cúc trắng và lan." }
            };
        }
        public ActionResult Index(string searchString, string danhMuc)
        {
            var dsHoa = GetDanhSachHoa();

            // Xử lý tìm kiếm theo tên hoa
            if (!string.IsNullOrEmpty(searchString))
            {
                dsHoa = dsHoa.Where(h => h.TenHoa.ToLower().Contains(searchString.ToLower())).ToList();
            }

            // Lọc theo danh mục
            if (!string.IsNullOrEmpty(danhMuc))
            {
                dsHoa = dsHoa.Where(h => h.DanhMuc == danhMuc).ToList();
            }

            ViewBag.SearchString = searchString;
            return View(dsHoa);
        }
        public ActionResult Details(int id)
        {
            var hoa = GetDanhSachHoa().FirstOrDefault(h => h.MaHoa == id);
            if (hoa == null)
            {
                return HttpNotFound();
            }
            return View(hoa);
        }
    }
}
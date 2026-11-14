using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index(string searchString, string danhMuc, string sort, decimal? min, decimal? max)
        {
            DuLieu dl = new DuLieu();
            ViewBag.SearchString = searchString;
            ViewBag.DanhMuc = danhMuc;
            ViewBag.Sort = sort;
            ViewBag.Min = min;
            ViewBag.Max = max;
            IEnumerable<Hoa> list = dl.GetDanhSachHoa(searchString, danhMuc);
            if(min.HasValue) list=list.Where(h=>h.GiaBan>=min.Value);
            if(max.HasValue) list=list.Where(h=>h.GiaBan<=max.Value);
            if(sort=="asc") list=list.OrderBy(h=>h.GiaBan);
            if(sort=="desc") list=list.OrderByDescending(h=>h.GiaBan);
            if(sort=="name") list=list.OrderBy(h=>h.TenHoa);
            return View(list.ToList());
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}

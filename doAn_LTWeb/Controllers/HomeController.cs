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
        public ActionResult Index(string searchString, string danhMuc)
        {
            DuLieu dl = new DuLieu();
            ViewBag.SearchString = searchString;
            return View(dl.GetDanhSachHoa(searchString, danhMuc));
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

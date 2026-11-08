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
        // GET: Hoa/Details/5
        public ActionResult Details(int id)
        {
            DuLieu dl = new DuLieu();
            Hoa hoa = dl.GetHoaById(id);
            if (hoa == null)
            {
                return HttpNotFound();
            }
            return View(hoa);
        }
    }
}

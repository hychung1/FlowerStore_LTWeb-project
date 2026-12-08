using System.Web;
using System.Web.Mvc;

namespace doAn_LTWeb
{
    // Phiên InProc phải đăng nhập lại sau khi bị khóa, kể cả đã mở lại.
    public class PhienNhanVien : ActionFilterAttribute
    {
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<int,int> versions =
            new System.Collections.Concurrent.ConcurrentDictionary<int,int>();
        public static int Version(int id) { return versions.GetOrAdd(id, 0); }
        public static void ThuHoi(int id) { versions.AddOrUpdate(id, 1, (key,v) => v + 1); }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var s = context.HttpContext.Session;
            if (!(s["MaNV"] is int)) return;
            if (object.Equals(s["PhienNV"], Version((int)s["MaNV"])) &&
                Controllers.Quyen.Lay(s).Length > 0) return;
            s.Clear();
            s.Abandon();
            context.Result = new RedirectResult(UrlHelper.GenerateContentUrl("~/TaiKhoan/DangNhap", context.HttpContext));
        }
    }

    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new PhienNhanVien());
        }
    }
}

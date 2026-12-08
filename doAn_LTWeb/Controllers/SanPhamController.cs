using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using doAn_LTWeb.Models;

namespace doAn_LTWeb.Controllers
{
    public class HoaCongKhai
    {
        public int MaHoa { get; set; }
        public string TenHoa { get; set; }
        public string DanhMuc { get; set; }
        public decimal GiaBan { get; set; }
        public bool ConHang { get; set; }
    }

    [RoutePrefix("api/hoa")]
    public class SanPhamController : ApiController
    {
        private static readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
        private readonly DuLieu dl = new DuLieu();
        private static HoaCongKhai Map(Hoa h)
        {
            return new HoaCongKhai { MaHoa=h.MaHoa, TenHoa=h.TenHoa, DanhMuc=h.DanhMuc,
                GiaBan=h.GiaBan, ConHang=h.SoLuongTon>0 };
        }

        [HttpGet, Route("")]
        public IHttpActionResult DanhSach(string q=null, string danhMuc=null)
        {
            return Ok(dl.GetDanhSachHoa(q,danhMuc).Select(Map).ToArray());
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult ChiTiet(int id)
        {
            var h=dl.GetHoaById(id);
            if(h==null || !h.TrangThai) return NotFound();
            return Ok(Map(h));
        }

        [HttpGet, Route("ty-gia")]
        public async Task<IHttpActionResult> TyGia()
        {
            const string key="USD_VND";
            var rate=HttpRuntime.Cache[key] as decimal?;
            if(!rate.HasValue)
            {
                try
                {
                    string json=await client.GetStringAsync("https://open.er-api.com/v6/latest/USD");
                    var value=JObject.Parse(json).SelectToken("rates.VND");
                    decimal v;
                    if(value!=null && decimal.TryParse(value.ToString(Newtonsoft.Json.Formatting.None), System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,out v) && v>0)
                    {
                        rate=v;
                        HttpRuntime.Cache.Insert(key,v,null,DateTime.Now.AddHours(6),TimeSpan.Zero);
                    }
                }
                catch(HttpRequestException) { return StatusCode(System.Net.HttpStatusCode.ServiceUnavailable); }
                catch(TaskCanceledException) { return StatusCode(System.Net.HttpStatusCode.ServiceUnavailable); }
                catch(Newtonsoft.Json.JsonException) { return StatusCode(System.Net.HttpStatusCode.ServiceUnavailable); }
            }
            if(!rate.HasValue) return StatusCode(System.Net.HttpStatusCode.ServiceUnavailable);
            return Ok(rate.Value);
        }
    }
}

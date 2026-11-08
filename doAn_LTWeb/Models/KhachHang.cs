using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class KhachHang
    {
        public int MaKH { get; set; }
        public string HoTen { get; set; }
        public string SoDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string MatKhau { get; set; }
        public DateTime? NgayTao { get; set; }
    }
}

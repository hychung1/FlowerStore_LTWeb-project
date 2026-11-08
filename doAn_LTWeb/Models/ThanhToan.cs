using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class ThanhToan
    {
        public int MaHD { get; set; }
        public string HinhThuc { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public decimal? SoTien { get; set; }
        public string TrangThai { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class HoaDon
    {
        public int MaHD { get; set; }
        public DateTime? NgayLap { get; set; }
        public int? MaKH { get; set; }
        public int? MaNV { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal TongThanhToan { get; set; }
        public string TrangThai { get; set; }
        public string DiaChiGiao { get; set; }
        public string SDTGiao { get; set; }
        public string LyDoHuy { get; set; }
    }
}

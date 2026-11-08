using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class CT_HoaDon
    {
        public int MaHD { get; set; }
        public int MaHoa { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
    }
}

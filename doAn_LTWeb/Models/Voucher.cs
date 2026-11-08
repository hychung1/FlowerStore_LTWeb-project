using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class Voucher
    {
        public string MaVoucher { get; set; }
        public string TenVoucher { get; set; }
        public decimal GiaTri { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public int SoLuongDung { get; set; }
    }
}

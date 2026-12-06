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
        public string LoaiGiamGia { get; set; } // TIENMAT / PHANTRAM
        public decimal GiaTri { get; set; }
        public decimal? DonHangToiThieu { get; set; }
        public decimal? GiamToiDa { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public int SoLuongDung { get; set; }
    }
}

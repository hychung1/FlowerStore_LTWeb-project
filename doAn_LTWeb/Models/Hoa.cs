using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class Hoa
    {
        public int MaHoa { get; set; }
        public string TenHoa { get; set; }
        public string MoTa { get; set; }
        public decimal GiaGoc { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public string HinhAnh { get; set; }
        public int MaLoai { get; set; }
        public string DanhMuc { get; set; } // Tên loại hoa, lấy từ bảng LOAI_HOA
        public bool TrangThai { get; set; }
    }
}

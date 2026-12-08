using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class Hoa
    {
        public int MaHoa { get; set; }
        [Required(ErrorMessage="Nhập tên hoa."), StringLength(200, ErrorMessage="Tên hoa tối đa 200 ký tự.")]
        public string TenHoa { get; set; }
        public string MoTa { get; set; }
        [Range(typeof(decimal),"0","9999999999999",ErrorMessage="Giá phải từ 0 đến 9.999.999.999.999 đồng.")]
        public decimal GiaGoc { get; set; }
        [Range(typeof(decimal),"0","9999999999999",ErrorMessage="Giá phải từ 0 đến 9.999.999.999.999 đồng.")]
        public decimal GiaBan { get; set; }
        [Range(0,int.MaxValue,ErrorMessage="Tồn kho không được âm.")]
        public int SoLuongTon { get; set; }
        [StringLength(255, ErrorMessage="Tên ảnh tối đa 255 ký tự.")]
        public string HinhAnh { get; set; }
        [Range(1,int.MaxValue,ErrorMessage="Hãy chọn loại hoa.")]
        public int MaLoai { get; set; }
        public string DanhMuc { get; set; } // Tên loại hoa, lấy từ bảng LOAI_HOA
        public bool TrangThai { get; set; }
    }
}

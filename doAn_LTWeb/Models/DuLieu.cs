using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;

namespace doAn_LTWeb.Models
{
    public class DuLieu
    {
        private string strCon = ConfigurationManager.ConnectionStrings["QL_CUA_HANG_HOA"].ConnectionString;

        // Lấy danh sách hoa, có lọc theo tên và loại hoa
        public List<Hoa> GetDanhSachHoa(string tuKhoa = null, string danhMuc = null)
        {
            List<Hoa> list = new List<Hoa>();
            using (SqlConnection con = new SqlConnection(strCon))
            {
                string sql = @"SELECT h.MAHOA, h.TENHOA, h.MOTA, h.GIA_GOC, h.GIA_BAN, h.SOLUONG_TON,
                                      h.HINHANH, h.MALOAI, h.TRANGTHAI, l.TENLOAI
                               FROM HOA h INNER JOIN LOAI_HOA l ON h.MALOAI = l.MALOAI
                               WHERE h.TRANGTHAI = 1";

                if (!string.IsNullOrEmpty(tuKhoa))
                    sql += " AND h.TENHOA LIKE N'%' + @tuKhoa + '%'";

                if (!string.IsNullOrEmpty(danhMuc))
                    sql += " AND l.TENLOAI = @danhMuc";

                sql += " ORDER BY h.MAHOA";

                SqlCommand cmd = new SqlCommand(sql, con);
                if (!string.IsNullOrEmpty(tuKhoa))
                    cmd.Parameters.AddWithValue("@tuKhoa", tuKhoa);
                if (!string.IsNullOrEmpty(danhMuc))
                    cmd.Parameters.AddWithValue("@danhMuc", danhMuc);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(DocHoa(dr));
                    }
                }
            }
            return list;
        }

        // Lấy 1 hoa theo mã
        public Hoa GetHoaById(int maHoa)
        {
            Hoa hoa = null;
            using (SqlConnection con = new SqlConnection(strCon))
            {
                string sql = @"SELECT h.MAHOA, h.TENHOA, h.MOTA, h.GIA_GOC, h.GIA_BAN, h.SOLUONG_TON,
                                      h.HINHANH, h.MALOAI, h.TRANGTHAI, l.TENLOAI
                               FROM HOA h INNER JOIN LOAI_HOA l ON h.MALOAI = l.MALOAI
                               WHERE h.MAHOA = @maHoa";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@maHoa", maHoa);

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        hoa = DocHoa(dr);
                    }
                }
            }
            return hoa;
        }

        private Hoa DocHoa(SqlDataReader dr)
        {
            return new Hoa
            {
                MaHoa = Convert.ToInt32(dr["MAHOA"]),
                TenHoa = dr["TENHOA"].ToString(),
                MoTa = dr["MOTA"].ToString(),
                GiaGoc = Convert.ToDecimal(dr["GIA_GOC"]),
                GiaBan = Convert.ToDecimal(dr["GIA_BAN"]),
                SoLuongTon = Convert.ToInt32(dr["SOLUONG_TON"]),
                HinhAnh = dr["HINHANH"].ToString(),
                MaLoai = Convert.ToInt32(dr["MALOAI"]),
                DanhMuc = dr["TENLOAI"].ToString(),
                TrangThai = Convert.ToBoolean(dr["TRANGTHAI"])
            };
        }
    }
}

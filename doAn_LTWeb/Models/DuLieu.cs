using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Linq;
using System.Security.Cryptography;

namespace doAn_LTWeb.Models
{
    public class DuLieu
    {
        private string strCon = ConfigurationManager.ConnectionStrings["QL_CUA_HANG_HOA"].ConnectionString;

        // Lấy danh sách hoa, có lọc theo tên và loại hoa
        public List<Hoa> GetDanhSachHoa(string tuKhoa = null, string danhMuc = null, bool tatCa = false)
        {
            List<Hoa> list = new List<Hoa>();
            using (SqlConnection con = new SqlConnection(strCon))
            {
                string sql = @"SELECT h.MAHOA, h.TENHOA, h.MOTA, h.GIA_GOC, h.GIA_BAN, h.SOLUONG_TON,
                                      h.HINHANH, h.MALOAI, h.TRANGTHAI, l.TENLOAI
                               FROM HOA h INNER JOIN LOAI_HOA l ON h.MALOAI = l.MALOAI
                               WHERE (h.TRANGTHAI = 1 OR @tatCa = 1)";

                if (!string.IsNullOrEmpty(tuKhoa))
                    sql += " AND h.TENHOA LIKE N'%' + @tuKhoa + '%'";

                if (!string.IsNullOrEmpty(danhMuc))
                    sql += " AND l.TENLOAI = @danhMuc";

                sql += " ORDER BY h.MAHOA";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@tatCa", tatCa);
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

        public List<LoaiHoa> GetLoaiHoa() {
            var list = new List<LoaiHoa>();
            using(var c = new SqlConnection(strCon)) { c.Open(); using(var cmd = new SqlCommand("SELECT MALOAI,TENLOAI FROM LOAI_HOA",c)) using(var r=cmd.ExecuteReader()) while(r.Read()) list.Add(new LoaiHoa { MaLoai=r.GetInt32(0), TenLoai=r.GetString(1) }); }
            return list;
        }
        public void LuuHoa(Hoa h) {
            using(var c=new SqlConnection(strCon)) { c.Open();
                var sql=h.MaHoa==0 ? "INSERT INTO HOA(TENHOA,MOTA,GIA_GOC,GIA_BAN,SOLUONG_TON,HINHANH,MALOAI,TRANGTHAI) VALUES(@ten,@mo,@goc,@ban,@ton,@anh,@loai,@tt)" : "UPDATE HOA SET TENHOA=@ten,MOTA=@mo,GIA_GOC=@goc,GIA_BAN=@ban,SOLUONG_TON=@ton,HINHANH=@anh,MALOAI=@loai,TRANGTHAI=@tt WHERE MAHOA=@id";
                using(var cmd=new SqlCommand(sql,c)) { cmd.Parameters.AddWithValue("@id",h.MaHoa); cmd.Parameters.AddWithValue("@ten",h.TenHoa); cmd.Parameters.AddWithValue("@mo",(object)h.MoTa??DBNull.Value); cmd.Parameters.AddWithValue("@goc",h.GiaGoc); cmd.Parameters.AddWithValue("@ban",h.GiaBan); cmd.Parameters.AddWithValue("@ton",h.SoLuongTon); cmd.Parameters.AddWithValue("@anh",(object)h.HinhAnh??DBNull.Value); cmd.Parameters.AddWithValue("@loai",h.MaLoai); cmd.Parameters.AddWithValue("@tt",h.TrangThai); cmd.ExecuteNonQuery(); }
            }
        }
        public void NgungBan(int id) { using(var c=new SqlConnection(strCon)) { c.Open(); using(var cmd=new SqlCommand("UPDATE HOA SET TRANGTHAI=0 WHERE MAHOA=@id",c)) { cmd.Parameters.AddWithValue("@id",id); cmd.ExecuteNonQuery(); } } }
        // Tài khoản: lấy dữ liệu và kiểm tra mật khẩu trong Model.
        public NhanVien KiemTraNhanVien(string email, string matKhau)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MANV,HOTEN,MATKHAU FROM NHANVIEN WHERE (TENDN=@e OR EMAIL=@e) AND TRANGTHAI=1", con))
            {
                cmd.Parameters.AddWithValue("@e", email);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read() && !r.IsDBNull(2) && KiemTraMatKhau(matKhau, r.GetString(2)))
                        return new NhanVien { MaNV = r.GetInt32(0), HoTen = r.GetString(1) };
                }
            }
            return null;
        }
        public KhachHang KiemTraKhachHang(string email, string matKhau)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAKH,HOTEN,MATKHAU FROM KHACHHANG WHERE EMAIL=@e", con))
            {
                cmd.Parameters.AddWithValue("@e", email);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read() && !r.IsDBNull(2) && KiemTraMatKhau(matKhau, r.GetString(2)))
                        return new KhachHang { MaKH = r.GetInt32(0), HoTen = r.GetString(1), Email = email };
                }
            }
            return null;
        }
        public List<string> LayQuyenNhanVien(int maNV)
        {
            List<string> roles = new List<string>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT p.TENQUYEN FROM NHANVIEN n JOIN CAPQUYEN q ON n.MANV=q.MANV JOIN PHANQUYEN p ON p.MAQUYEN=q.MAQUYEN WHERE n.MANV=@id AND n.TRANGTHAI=1", con))
            {
                cmd.Parameters.AddWithValue("@id", maNV);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) roles.Add(r.GetString(0));
            }
            return roles;
        }
        private static string BamMatKhau(string matKhau, byte[] salt)
        {
            using (var k = new Rfc2898DeriveBytes(matKhau, salt, 100000))
                return Convert.ToBase64String(k.GetBytes(32));
        }
        private static bool KiemTraMatKhau(string matKhau, string stored)
        {
            if (string.IsNullOrEmpty(matKhau) || string.IsNullOrWhiteSpace(stored)) return false;
            stored = stored.Trim();
            if (stored.StartsWith("pbkdf2:", StringComparison.Ordinal))
            {
                string[] a = stored.Split(':');
                if (a.Length != 3) return false;
                try { return BamMatKhau(matKhau, Convert.FromBase64String(a[1])) == a[2]; }
                catch (FormatException) { return false; }
                catch (ArgumentException) { return false; }
            }
            // Tương thích tài khoản SHA-256 trong dữ liệu mẫu của nhóm.
            if (stored.Length == 64 && stored.All(Uri.IsHexDigit))
            {
                using (var sha = SHA256.Create())
                {
                    string hash = BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(matKhau))).Replace("-", "");
                    return string.Equals(hash, stored, StringComparison.OrdinalIgnoreCase);
                }
            }
            return false;
        }
        public bool ThemKhachHang(KhachHang kh)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            string hash = "pbkdf2:" + Convert.ToBase64String(salt) + ":" + BamMatKhau(kh.MatKhau, salt);
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO KHACHHANG(HOTEN,EMAIL,SODT,MATKHAU) VALUES(@n,@e,@s,@p)", con))
            {
                cmd.Parameters.AddWithValue("@n", kh.HoTen);
                cmd.Parameters.AddWithValue("@e", kh.Email);
                cmd.Parameters.AddWithValue("@s", kh.SoDT);
                cmd.Parameters.AddWithValue("@p", hash);
                con.Open();
                try { return cmd.ExecuteNonQuery() > 0; }
                catch (SqlException ex) { if (ex.Number == 2601 || ex.Number == 2627) return false; throw; }
            }
        }
        public bool CapNhatTonKho(int id, int soLuong)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("UPDATE HOA SET SOLUONG_TON=@n WHERE MAHOA=@id", con))
            {
                cmd.Parameters.AddWithValue("@n", soLuong);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // Điều kiện truy vấn dùng chung để khách chỉ xem được đơn của mình.
        private const string DieuKienDon = "(@admin=1 OR MAKH=@kh OR (@ship=1 AND TRANGTHAI IN (N'Đang giao',N'Hoàn thành')))";
        private void ThamSoDon(SqlCommand cmd, int maKH, bool tatCa, bool giaoHang)
        {
            cmd.Parameters.AddWithValue("@admin", tatCa);
            cmd.Parameters.AddWithValue("@ship", giaoHang);
            cmd.Parameters.AddWithValue("@kh", maKH);
        }
        private HoaDon DocDon(SqlDataReader r)
        {
            return new HoaDon { MaHD = r.GetInt32(0), NgayLap = r.IsDBNull(1) ? (DateTime?)null : r.GetDateTime(1),
                TongThanhToan = r.IsDBNull(2) ? 0 : r.GetDecimal(2), TrangThai = r[3].ToString(),
                DiaChiGiao = r[4].ToString(), SDTGiao = r[5].ToString() };
        }
        public List<HoaDon> LayDonHang(int maKH, bool tatCa, bool giaoHang)
        {
            List<HoaDon> list = new List<HoaDon>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAHD,NGAYLAP,TONG_THANHTOAN,TRANGTHAI,DIACHI_GIAO,SDT_GIAO FROM HOADON WHERE " + DieuKienDon + " ORDER BY MAHD DESC", con))
            {
                ThamSoDon(cmd, maKH, tatCa, giaoHang);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader()) while (r.Read()) list.Add(DocDon(r));
            }
            return list;
        }
        public HoaDon LayHoaDon(int id, int maKH, bool tatCa, bool giaoHang)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAHD,NGAYLAP,TONG_THANHTOAN,TRANGTHAI,DIACHI_GIAO,SDT_GIAO FROM HOADON WHERE MAHD=@id AND " + DieuKienDon, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                ThamSoDon(cmd, maKH, tatCa, giaoHang);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader()) if (r.Read()) return DocDon(r);
            }
            return null;
        }
        public List<CT_HoaDon> LayChiTietHoaDon(int id, out Dictionary<int, string> tenHoa)
        {
            tenHoa = new Dictionary<int, string>();
            List<CT_HoaDon> list = new List<CT_HoaDon>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT ct.MAHOA,h.TENHOA,ct.SOLUONG,ct.DONGIA,ct.THANHTIEN FROM CT_HOADON ct JOIN HOA h ON h.MAHOA=ct.MAHOA WHERE ct.MAHD=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read())
                    {
                        int maHoa = r.GetInt32(0);
                        tenHoa[maHoa] = r.GetString(1);
                        list.Add(new CT_HoaDon { MaHD = id, MaHoa = maHoa, SoLuong = r.GetInt32(2), DonGia = r.GetDecimal(3), ThanhTien = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4) });
                    }
            }
            return list;
        }
        public bool CapNhatTrangThaiDon(int id, string trangThai, int maNV)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("UPDATE HOADON SET TRANGTHAI=@tt, MANV=CASE WHEN @tt=N'Đang giao' THEN @nv ELSE MANV END WHERE MAHD=@id AND ((TRANGTHAI=N'Chờ xử lý' AND @tt=N'Đang giao') OR (TRANGTHAI=N'Đang giao' AND @tt=N'Hoàn thành'))", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@tt", trangThai);
                cmd.Parameters.AddWithValue("@nv", maNV);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // Đặt hàng: lưu hóa đơn, chi tiết, trừ tồn trong cùng transaction.
        public int TaoDonHang(int maKH, string diaChi, string soDT, GioHang gh, out string loi)
        {
            loi = null;
            using (SqlConnection con = new SqlConnection(strCon))
            {
                con.Open();
                using (SqlTransaction t = con.BeginTransaction())
                {
                    try
                    {
                        int id;
                        using (SqlCommand cmd = new SqlCommand("INSERT INTO HOADON(MAKH,DIACHI_GIAO,SDT_GIAO) OUTPUT INSERTED.MAHD VALUES(@kh,@dc,@dt)", con, t))
                        {
                            cmd.Parameters.AddWithValue("@kh", maKH);
                            cmd.Parameters.AddWithValue("@dc", diaChi);
                            cmd.Parameters.AddWithValue("@dt", soDT);
                            id = (int)cmd.ExecuteScalar();
                        }
                        decimal tong = 0;
                        foreach (CartItem item in gh.DanhSach.OrderBy(x => x.MaHoa))
                        {
                            decimal gia;
                            using (SqlCommand cmd = new SqlCommand("UPDATE HOA SET SOLUONG_TON=SOLUONG_TON-@n OUTPUT INSERTED.GIA_BAN WHERE MAHOA=@h AND TRANGTHAI=1 AND SOLUONG_TON>=@n", con, t))
                            {
                                if (item.SoLuong <= 0) throw new InvalidOperationException();
                                cmd.Parameters.AddWithValue("@n", item.SoLuong);
                                cmd.Parameters.AddWithValue("@h", item.MaHoa);
                                object kq = cmd.ExecuteScalar();
                                if (kq == null || kq == DBNull.Value) throw new InvalidOperationException();
                                gia = (decimal)kq;
                            }
                            using (SqlCommand cmd = new SqlCommand("INSERT INTO CT_HOADON(MAHD,MAHOA,SOLUONG,DONGIA,THANHTIEN) VALUES(@id,@h,@n,@p,@tt)", con, t))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.Parameters.AddWithValue("@h", item.MaHoa);
                                cmd.Parameters.AddWithValue("@n", item.SoLuong);
                                cmd.Parameters.AddWithValue("@p", gia);
                                cmd.Parameters.AddWithValue("@tt", gia * item.SoLuong);
                                cmd.ExecuteNonQuery();
                            }
                            tong += gia * item.SoLuong;
                        }
                        using (SqlCommand cmd = new SqlCommand("UPDATE HOADON SET TONGTIEN_HANG=@t,TONG_THANHTOAN=@t WHERE MAHD=@id", con, t))
                        {
                            cmd.Parameters.AddWithValue("@t", tong);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        t.Commit();
                        return id;
                    }
                    catch (InvalidOperationException) { t.Rollback(); loi = "Sản phẩm không đủ tồn kho."; }
                    catch (SqlException) { t.Rollback(); loi = "Không thể lưu đơn hàng. Vui lòng thử lại."; }
                }
            }
            return 0;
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
    // Giỏ hàng theo Bài thực hành 10: một List chứa các mặt hàng.
    public class CartItem
    {
        public int MaHoa { get; set; }
        public int SoLuong { get; set; }
    }

    public class GioHang
    {
        public List<CartItem> DanhSach { get; private set; }
        public GioHang() { DanhSach = new List<CartItem>(); }
        public int SoLuong(int maHoa)
        {
            CartItem item = DanhSach.Find(x => x.MaHoa == maHoa);
            return item == null ? 0 : item.SoLuong;
        }
        public int TongSoLuong() { return DanhSach.Sum(x => x.SoLuong); }
        public void Them(int maHoa)
        {
            CartItem item = DanhSach.Find(x => x.MaHoa == maHoa);
            if (item == null) DanhSach.Add(new CartItem { MaHoa = maHoa, SoLuong = 1 });
            else item.SoLuong++;
        }
        public void CapNhat(int maHoa, int soLuong)
        {
            CartItem item = DanhSach.Find(x => x.MaHoa == maHoa);
            if (item != null) item.SoLuong = soLuong;
        }
        public void Xoa(int maHoa) { DanhSach.RemoveAll(x => x.MaHoa == maHoa); }
    }
}

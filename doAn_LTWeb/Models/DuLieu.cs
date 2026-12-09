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
            using (SqlCommand cmd = new SqlCommand("SELECT MANV,HOTEN,MATKHAU FROM NHANVIEN WHERE EMAIL=@e AND TRANGTHAI=1", con))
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
        public List<NhanVien> DanhSachNhanVien()
        {
            var ds = new List<NhanVien>();
            using (var con = new SqlConnection(strCon))
            using (var cmd = new SqlCommand(@"SELECT n.MANV,n.HOTEN,n.EMAIL,n.TRANGTHAI,p.TENQUYEN
                FROM NHANVIEN n LEFT JOIN CAPQUYEN c ON c.MANV=n.MANV
                LEFT JOIN PHANQUYEN p ON p.MAQUYEN=c.MAQUYEN
                ORDER BY n.MANV DESC", con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                while (r.Read())
                {
                    var nv = ds.LastOrDefault();
                    if (nv == null || nv.MaNV != r.GetInt32(0))
                    {
                        nv = new NhanVien { MaNV=r.GetInt32(0), HoTen=r.GetString(1),
                            Email=r[2].ToString(), TrangThai=true.Equals(r[3]), ChucVu="" };
                        ds.Add(nv);
                    }
                    if (!r.IsDBNull(4)) nv.ChucVu += (nv.ChucVu.Length == 0 ? "" : ", ") + r.GetString(4);
                }
            }
            return ds;
        }

        public bool DoiTrangThaiNhanVien(int id, bool hoatDong)
        {
            using (var con = new SqlConnection(strCon))
            using (var cmd = new SqlCommand(@"UPDATE NHANVIEN SET TRANGTHAI=@tt
                WHERE MANV=@id AND ISNULL(TRANGTHAI,0)<>@tt AND NOT EXISTS
                (SELECT 1 FROM CAPQUYEN c JOIN PHANQUYEN p ON p.MAQUYEN=c.MAQUYEN
                 WHERE c.MANV=@id AND p.TENQUYEN=N'Admin')", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@tt", hoatDong);
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool ThemNhanVien(string ten, string email, string matKhau, string quyen)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            string hash = "pbkdf2:" + Convert.ToBase64String(salt) + ":" + BamMatKhau(matKhau, salt);
            using (var con = new SqlConnection(strCon))
            {
                con.Open();
                using (var tx = con.BeginTransaction())
                using (var cmd = new SqlCommand(@"
                    IF EXISTS (SELECT 1 FROM KHACHHANG WITH (UPDLOCK,HOLDLOCK) WHERE EMAIL=@email)
                        SELECT 0;
                    ELSE BEGIN
                        INSERT INTO NHANVIEN(HOTEN,EMAIL,TENDN,MATKHAU,CHUCVU,TRANGTHAI)
                        VALUES(@ten,@email,@user,@hash,@quyen,1);
                        DECLARE @id int = SCOPE_IDENTITY();
                        INSERT INTO CAPQUYEN(MANV,MAQUYEN)
                        SELECT @id,MAQUYEN FROM PHANQUYEN WHERE TENQUYEN=@quyen;
                        SELECT @@ROWCOUNT;
                    END", con, tx))
                {
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@user", "nv_" + Guid.NewGuid().ToString("N"));
                    cmd.Parameters.AddWithValue("@hash", hash);
                    cmd.Parameters.AddWithValue("@quyen", quyen);
                    try
                    {
                        if ((int)cmd.ExecuteScalar() != 1) return false;
                        tx.Commit();
                        return true;
                    }
                    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                    {
                        return false;
                    }
                }
            }
        }

        public bool ThemKhachHang(KhachHang kh)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            string hash = "pbkdf2:" + Convert.ToBase64String(salt) + ":" + BamMatKhau(kh.MatKhau, salt);
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO KHACHHANG(HOTEN,EMAIL,SODT,MATKHAU) SELECT @n,@e,@s,@p WHERE NOT EXISTS (SELECT 1 FROM NHANVIEN WITH (UPDLOCK,HOLDLOCK) WHERE EMAIL=@e)", con))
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
                DiaChiGiao = r[4].ToString(), SDTGiao = r[5].ToString(),
                LyDoHuy = r.IsDBNull(6) ? null : r.GetString(6) };
        }
        public List<HoaDon> LayDonHang(int maKH, bool tatCa, bool giaoHang)
        {
            List<HoaDon> list = new List<HoaDon>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAHD,NGAYLAP,TONG_THANHTOAN,TRANGTHAI,DIACHI_GIAO,SDT_GIAO,LYDO_HUY FROM HOADON WHERE " + DieuKienDon + " ORDER BY MAHD DESC", con))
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
            using (SqlCommand cmd = new SqlCommand("SELECT MAHD,NGAYLAP,TONG_THANHTOAN,TRANGTHAI,DIACHI_GIAO,SDT_GIAO,LYDO_HUY FROM HOADON WHERE MAHD=@id AND " + DieuKienDon, con))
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
        // Hủy đơn đang chờ xử lý, ghi lý do và hoàn lại tồn kho.
        // shortcut: hóa đơn chưa lưu mã voucher nên không hoàn lượt dùng voucher, nâng cấp khi cần.
        public bool HuyDonHang(int id, string lyDo, int? maNV)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            {
                con.Open();
                using (SqlTransaction t = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE HOADON SET TRANGTHAI=N'Đã hủy', LYDO_HUY=@ly, MANV=@nv WHERE MAHD=@id AND TRANGTHAI=N'Chờ xử lý'", con, t))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@ly", lyDo);
                            cmd.Parameters.AddWithValue("@nv", (object)maNV ?? DBNull.Value);
                            if (cmd.ExecuteNonQuery() != 1) { t.Rollback(); return false; }
                        }
                        using (SqlCommand cmd = new SqlCommand(@"UPDATE h SET h.SOLUONG_TON=h.SOLUONG_TON+ct.SOLUONG
                            FROM HOA h JOIN CT_HOADON ct ON ct.MAHOA=h.MAHOA WHERE ct.MAHD=@id", con, t))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        t.Commit();
                        return true;
                    }
                    catch (SqlException) { t.Rollback(); return false; }
                }
            }
        }

        public KhachHang LayKhachHangTheoDon(int maHD)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT k.MAKH,k.HOTEN,k.EMAIL FROM HOADON h JOIN KHACHHANG k ON k.MAKH=h.MAKH WHERE h.MAHD=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", maHD);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    if (r.Read()) return new KhachHang { MaKH = r.GetInt32(0), HoTen = r.GetString(1), Email = r.IsDBNull(2) ? null : r.GetString(2) };
            }
            return null;
        }

        // Đặt hàng: lưu hóa đơn, chi tiết, trừ tồn trong cùng transaction.
        public ThanhToan LayThanhToan(int id)
        {
            using(var c=new SqlConnection(strCon))
            using(var cmd=new SqlCommand("SELECT HINHTHUC,TRANGTHAI,SOTIEN,NGAYTHANHTOAN FROM THANHTOAN WHERE MAHD=@id",c))
            {
                cmd.Parameters.AddWithValue("@id",id);
                c.Open();
                using(var r=cmd.ExecuteReader())
                    if(r.Read()) return new ThanhToan {MaHD=id,HinhThuc=r[0].ToString(),TrangThai=r[1].ToString(),SoTien=r[2] as decimal?,NgayThanhToan=r[3] as DateTime?};
                return null;
            }
        }

        public bool XacNhanThuTien(int id)
        {
            using(var c=new SqlConnection(strCon))
            using(var cmd=new SqlCommand(@"UPDATE THANHTOAN SET TRANGTHAI=N'Đã thanh toán',NGAYTHANHTOAN=GETDATE()
                WHERE MAHD=@id AND TRANGTHAI=N'Chưa thanh toán'
                AND EXISTS (SELECT 1 FROM HOADON h WHERE h.MAHD=@id AND h.TRANGTHAI=N'Hoàn thành')",c))
            {
                cmd.Parameters.AddWithValue("@id",id);
                c.Open();
                return cmd.ExecuteNonQuery()==1;
            }
        }

        public int TaoDonHang(int maKH, string diaChi, string soDT, GioHang gh, string maVoucher, decimal giamGia, out string loi, string hinhThuc="COD")
        {
            loi = null;
            if (gh.DanhSach.Count==0 || (hinhThuc!="COD" && hinhThuc!="Chuyển khoản"))
            { loi="Kiểm tra giỏ hàng và phương thức thanh toán."; return 0; }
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
                                if (item.SoLuong <= 0) throw new InvalidOperationException("Sản phẩm không đủ tồn kho.");
                                cmd.Parameters.AddWithValue("@n", item.SoLuong);
                                cmd.Parameters.AddWithValue("@h", item.MaHoa);
                                object kq = cmd.ExecuteScalar();
                                if (kq == null || kq == DBNull.Value) throw new InvalidOperationException("Sản phẩm không đủ tồn kho.");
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
                        if (!string.IsNullOrEmpty(maVoucher))
                        {
                            Voucher v = null;
                            using(var check=new SqlCommand("SELECT "+CotVoucher+" FROM VOUCHER WITH (UPDLOCK,HOLDLOCK) WHERE MAVOUCHER=@ma", con,t))
                            {
                                check.Parameters.AddWithValue("@ma",maVoucher);
                                using(var r=check.ExecuteReader()) if(r.Read()) v=DocVoucher(r);
                            }
                            decimal actual=TinhGiamGiaChoVoucher(v,tong,out loi);
                            if(actual<=0 || actual!=giamGia)
                            {
                                t.Rollback();
                                loi=loi ?? "Mức giảm đã thay đổi. Vui lòng kiểm tra lại.";
                                return 0;
                            }
                            using (SqlCommand cmd = new SqlCommand("UPDATE VOUCHER SET SOLUONG_DUNG=SOLUONG_DUNG-1 WHERE MAVOUCHER=@ma AND SOLUONG_DUNG>0", con, t))
                            {
                                cmd.Parameters.AddWithValue("@ma", maVoucher);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Voucher đã hết lượt dùng.");
                            }
                        }
                        decimal thanhToan = Math.Max(0, tong - giamGia);
                        using (SqlCommand cmd = new SqlCommand("UPDATE HOADON SET TONGTIEN_HANG=@t,TONG_THANHTOAN=@tt WHERE MAHD=@id", con, t))
                        {
                            cmd.Parameters.AddWithValue("@t", tong);
                            cmd.Parameters.AddWithValue("@tt", thanhToan);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        using(var pay=new SqlCommand(@"INSERT INTO THANHTOAN(MAHD,HINHTHUC,SOTIEN,NGAYTHANHTOAN,TRANGTHAI)
                            VALUES(@id,@ht,@so,CASE WHEN @so=0 THEN GETDATE() END,CASE WHEN @so=0 THEN N'Đã thanh toán' ELSE N'Chưa thanh toán' END)",con,t))
                        {
                            pay.Parameters.AddWithValue("@id",id);
                            pay.Parameters.AddWithValue("@ht",hinhThuc);
                            pay.Parameters.AddWithValue("@so",thanhToan);
                            pay.ExecuteNonQuery();
                        }
                        t.Commit();
                        return id;
                    }
                    catch (InvalidOperationException ex) { t.Rollback(); loi = ex.Message; }
                    catch (SqlException) { t.Rollback(); loi = "Không thể lưu đơn hàng. Vui lòng thử lại."; }
                }
            }
            return 0;
        }

        // Quản lý loại hoa
        public bool ThemLoaiHoa(string tenLoai)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO LOAI_HOA(TENLOAI) VALUES(@ten)", con))
            {
                cmd.Parameters.AddWithValue("@ten", tenLoai);
                con.Open();
                try { return cmd.ExecuteNonQuery() > 0; }
                catch (SqlException ex) { if (ex.Number == 2601 || ex.Number == 2627) return false; throw; }
            }
        }
        public bool SuaLoaiHoa(int maLoai, string tenLoai)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("UPDATE LOAI_HOA SET TENLOAI=@ten WHERE MALOAI=@id", con))
            {
                cmd.Parameters.AddWithValue("@ten", tenLoai);
                cmd.Parameters.AddWithValue("@id", maLoai);
                con.Open();
                try { return cmd.ExecuteNonQuery() > 0; }
                catch (SqlException ex) { if (ex.Number == 2601 || ex.Number == 2627) return false; throw; }
            }
        }
        public bool XoaLoaiHoa(int maLoai)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM LOAI_HOA WHERE MALOAI=@id AND NOT EXISTS (SELECT 1 FROM HOA WHERE MALOAI=@id)", con))
            {
                cmd.Parameters.AddWithValue("@id", maLoai);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Hồ sơ khách hàng
        public KhachHang LayKhachHang(int maKH)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAKH,HOTEN,EMAIL,SODT,DIACHI,NGAYTAO FROM KHACHHANG WHERE MAKH=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", maKH);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    if (r.Read()) return new KhachHang
                    {
                        MaKH = r.GetInt32(0), HoTen = r.GetString(1), Email = r.GetString(2),
                        SoDT = r.IsDBNull(3) ? null : r.GetString(3), DiaChi = r.IsDBNull(4) ? null : r.GetString(4),
                        NgayTao = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5)
                    };
            }
            return null;
        }
        public bool CapNhatKhachHang(KhachHang kh)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("UPDATE KHACHHANG SET HOTEN=@ten,SODT=@sdt,DIACHI=@dc WHERE MAKH=@id", con))
            {
                cmd.Parameters.AddWithValue("@ten", kh.HoTen);
                cmd.Parameters.AddWithValue("@sdt", (object)kh.SoDT ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dc", (object)kh.DiaChi ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", kh.MaKH);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<KhachHang> LayDanhSachKhachHang()
        {
            List<KhachHang> list = new List<KhachHang>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MAKH,HOTEN,EMAIL,SODT,DIACHI,NGAYTAO FROM KHACHHANG ORDER BY MAKH DESC", con))
            {
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(new KhachHang
                    {
                        MaKH = r.GetInt32(0), HoTen = r.GetString(1), Email = r.IsDBNull(2) ? null : r.GetString(2),
                        SoDT = r.IsDBNull(3) ? null : r.GetString(3), DiaChi = r.IsDBNull(4) ? null : r.GetString(4),
                        NgayTao = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5)
                    });
            }
            return list;
        }

        // Voucher
        private static Voucher DocVoucher(SqlDataReader r)
        {
            return new Voucher
            {
                MaVoucher = r.GetString(0), TenVoucher = r.IsDBNull(1) ? null : r.GetString(1),
                LoaiGiamGia = r.IsDBNull(2) ? "TIENMAT" : r.GetString(2), GiaTri = r.GetDecimal(3),
                DonHangToiThieu = r.IsDBNull(4) ? (decimal?)null : r.GetDecimal(4),
                GiamToiDa = r.IsDBNull(5) ? (decimal?)null : r.GetDecimal(5),
                NgayBatDau = r.IsDBNull(6) ? (DateTime?)null : r.GetDateTime(6),
                NgayKetThuc = r.IsDBNull(7) ? (DateTime?)null : r.GetDateTime(7),
                SoLuongDung = r.IsDBNull(8) ? 0 : r.GetInt32(8)
            };
        }
        private const string CotVoucher = "MAVOUCHER,TEN_VOUCHER,LOAI_GIAMGIA,GIATRI,DONHANG_TOITHIEU,GIAM_TOIDA,NGAYBATDAU,NGAYKETTHUC,SOLUONG_DUNG";
        public Voucher LayVoucher(string ma)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT " + CotVoucher + " FROM VOUCHER WHERE MAVOUCHER=@ma", con))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader()) if (r.Read()) return DocVoucher(r);
            }
            return null;
        }
        public List<Voucher> LayDanhSachVoucher()
        {
            List<Voucher> list = new List<Voucher>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT " + CotVoucher + " FROM VOUCHER ORDER BY MAVOUCHER", con))
            {
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader()) while (r.Read()) list.Add(DocVoucher(r));
            }
            return list;
        }
        // Tính tiền giảm ở Model để Controller và View dùng chung một kết quả.
        public decimal TinhGiamGia(string ma, decimal tong, out string loi)
        {
            loi = null;
            return TinhGiamGiaChoVoucher(LayVoucher(ma), tong, out loi);
        }
        private decimal TinhGiamGiaChoVoucher(Voucher v, decimal tong, out string loi)
        {
            loi = null;
            if (v == null) { loi = "Mã voucher không tồn tại."; return 0; }
            if (v.SoLuongDung <= 0) { loi = "Voucher đã hết lượt dùng."; return 0; }
            if (v.NgayBatDau.HasValue && DateTime.Now < v.NgayBatDau.Value) { loi = "Voucher chưa có hiệu lực."; return 0; }
            if (v.NgayKetThuc.HasValue && DateTime.Now > v.NgayKetThuc.Value.AddDays(1)) { loi = "Voucher đã hết hạn."; return 0; }
            if (tong < (v.DonHangToiThieu ?? 0)) { loi = "Đơn hàng chưa đạt mức tối thiểu."; return 0; }
            decimal giam = v.LoaiGiamGia == "PHANTRAM" ? tong * v.GiaTri / 100 : v.GiaTri;
            if (v.GiamToiDa.HasValue && giam > v.GiamToiDa.Value) giam = v.GiamToiDa.Value;
            if (giam > tong) giam = tong;
            return giam;
        }
        public bool LuuVoucher(Voucher v, bool them)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            {
                con.Open();
                string sql = them ? "INSERT INTO VOUCHER(" + CotVoucher + ") VALUES(@ma,@ten,@loai,@gtri,@toithieu,@toida,@bd,@kt,@sl)"
                    : "UPDATE VOUCHER SET TEN_VOUCHER=@ten,LOAI_GIAMGIA=@loai,GIATRI=@gtri,DONHANG_TOITHIEU=@toithieu,GIAM_TOIDA=@toida,NGAYBATDAU=@bd,NGAYKETTHUC=@kt,SOLUONG_DUNG=@sl WHERE MAVOUCHER=@ma";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ma", v.MaVoucher);
                    cmd.Parameters.AddWithValue("@ten", (object)v.TenVoucher ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@loai", v.LoaiGiamGia);
                    cmd.Parameters.AddWithValue("@gtri", v.GiaTri);
                    cmd.Parameters.AddWithValue("@toithieu", (object)v.DonHangToiThieu ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@toida", (object)v.GiamToiDa ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@bd", (object)v.NgayBatDau ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@kt", (object)v.NgayKetThuc ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sl", v.SoLuongDung);
                    try { return cmd.ExecuteNonQuery() > 0; }
                    catch (SqlException ex) { if (ex.Number == 2627) return false; throw; }
                }
            }
        }
        public bool XoaVoucher(string ma)
        {
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM VOUCHER WHERE MAVOUCHER=@ma", con))
            {
                cmd.Parameters.AddWithValue("@ma", ma);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Thống kê cho trang doanh thu
        public decimal[] ThongKeThang(int nam)
        {
            decimal[] data = new decimal[12];
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT MONTH(NGAYLAP),SUM(TONG_THANHTOAN) FROM HOADON WHERE YEAR(NGAYLAP)=@nam AND TRANGTHAI IN (N'Đang giao',N'Hoàn thành') GROUP BY MONTH(NGAYLAP)", con))
            {
                cmd.Parameters.AddWithValue("@nam", nam);
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) data[r.GetInt32(0) - 1] = r.IsDBNull(1) ? 0 : r.GetDecimal(1);
            }
            return data;
        }
        public List<KeyValuePair<string, int>> ThongKeTopHoa()
        {
            List<KeyValuePair<string, int>> list = new List<KeyValuePair<string, int>>();
            using (SqlConnection con = new SqlConnection(strCon))
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 5 h.TENHOA,SUM(ct.SOLUONG) FROM CT_HOADON ct JOIN HOA h ON h.MAHOA=ct.MAHOA GROUP BY h.TENHOA ORDER BY SUM(ct.SOLUONG) DESC", con))
            {
                con.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(new KeyValuePair<string, int>(r.GetString(0), r.GetInt32(1)));
            }
            return list;
        }
        public Dictionary<string, int> TongQuan()
        {
            Dictionary<string, int> kq = new Dictionary<string, int>();
            using (SqlConnection con = new SqlConnection(strCon))
            {
                con.Open();
                var truyVan = new Dictionary<string, string>
                {
                    { "khachHang", "SELECT COUNT(*) FROM KHACHHANG" },
                    { "donHang", "SELECT COUNT(*) FROM HOADON" },
                    { "sanPham", "SELECT COUNT(*) FROM HOA WHERE TRANGTHAI=1" },
                    { "choXuLy", "SELECT COUNT(*) FROM HOADON WHERE TRANGTHAI=N'Chờ xử lý'" }
                };
                foreach (var p in truyVan)
                using (SqlCommand cmd = new SqlCommand(p.Value, con)) kq[p.Key] = (int)cmd.ExecuteScalar();
            }
            return kq;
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

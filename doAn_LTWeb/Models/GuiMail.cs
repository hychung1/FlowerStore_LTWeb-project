using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;

namespace doAn_LTWeb.Models
{
    // Gửi email qua Gmail SMTP. Mật khẩu đọc từ App_Data/mail.password để không lưu vào Git.
    public static class GuiMail
    {
        private static string MatKhau()
        {
            string path = HttpContext.Current.Server.MapPath("~/App_Data/mail.password");
            // Bỏ khoảng trắng/BOM phòng khi dán App Password còn dấu cách.
            return File.Exists(path) ? File.ReadAllText(path).Replace(" ", "").Trim().TrimStart('\uFEFF') : null;
        }

        private static bool Gui(string to, string tieuDe, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(to)) return false;
            string from = ConfigurationManager.AppSettings["MailFrom"];
            string matKhau = MatKhau();
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(matKhau)) return false;
            try
            {
                int port = int.Parse(ConfigurationManager.AppSettings["MailPort"] ?? "587");
                using (var smtp = new SmtpClient(ConfigurationManager.AppSettings["MailHost"] ?? "smtp.gmail.com", port))
                using (var mail = new MailMessage(from, to, tieuDe, noiDung))
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(from, matKhau);
                    mail.SubjectEncoding = Encoding.UTF8;
                    mail.BodyEncoding = Encoding.UTF8;
                    smtp.Send(mail);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Không để lỗi gửi mail làm hỏng thao tác đơn hàng.
                System.Diagnostics.Trace.TraceError("GuiMail: " + ex.Message);
                return false;
            }
        }

        public static void GuiDatHang(KhachHang kh, HoaDon don)
        {
            if (kh == null || don == null) return;
            Gui(kh.Email, "Xác nhận đơn hàng #" + don.MaHD + " - HOA YÊU THƯƠNG",
                "Chào " + kh.HoTen + ",\n\n" +
                "Cảm ơn bạn đã đặt hoa tại HOA YÊU THƯƠNG.\n" +
                "Mã đơn hàng: #" + don.MaHD + "\n" +
                "Tổng thanh toán: " + don.TongThanhToan.ToString("N0") + " VNĐ\n" +
                "Địa chỉ giao: " + don.DiaChiGiao + "\n" +
                "Điện thoại: " + don.SDTGiao + "\n\n" +
                "Chúng tôi sẽ xử lý đơn hàng trong thời gian sớm nhất.\n" +
                "Trân trọng,\nHOA YÊU THƯƠNG");
        }

        public static void GuiHuyDon(KhachHang kh, HoaDon don, string lyDo)
        {
            if (kh == null || don == null) return;
            Gui(kh.Email, "Đơn hàng #" + don.MaHD + " đã bị hủy - HOA YÊU THƯƠNG",
                "Chào " + kh.HoTen + ",\n\n" +
                "Rất tiếc, đơn hàng #" + don.MaHD + " của bạn đã bị hủy.\n" +
                "Lý do: " + lyDo + "\n\n" +
                "Nếu cần hỗ trợ, vui lòng liên hệ hotline 1234 567890.\n" +
                "Trân trọng,\nHOA YÊU THƯƠNG");
        }

        public static void GuiXacNhanThanhToan(KhachHang kh, HoaDon don)
        {
            if (kh == null || don == null) return;
            Gui(kh.Email, "Đơn hàng #" + don.MaHD + " đã giao và thanh toán - HOA YÊU THƯƠNG",
                "Chào " + kh.HoTen + ",\n\n" +
                "Đơn hàng #" + don.MaHD + " đã được giao thành công.\n" +
                "Số tiền đã thanh toán: " + don.TongThanhToan.ToString("N0") + " VNĐ\n" +
                "Địa chỉ giao: " + don.DiaChiGiao + "\n\n" +
                "Cảm ơn bạn đã tin tưởng HOA YÊU THƯƠNG.\n" +
                "Trân trọng,\nHOA YÊU THƯƠNG");
        }
    }
}

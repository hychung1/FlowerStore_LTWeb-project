# HOA YÊU THƯƠNG — Flower Store (ASP.NET MVC 5)

A university Web Programming project: an online flower store built with **ASP.NET MVC 5**,
Razor views and **ADO.NET** over **SQL Server**, following the course material's style
(no EF Core, no SPA framework).

## Tech stack
- .NET Framework 4.6.1, ASP.NET MVC 5 / Web API 2, Razor `.cshtml`
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlDataAdapter`)
- SQL Server, `DataAnnotations`, Session, Layout + Partial Views
- Bootstrap 5, jQuery, Newtonsoft.Json, Gmail SMTP (`System.Net.Mail`)

## Features
### Customer
- Home page with search, category filter, price range and sorting
- Flower listing, details, related products
- Session-based shopping cart with **AJAX quantity update** (subtotal/total/voucher
  recalculated live, no "Update" click, no page reload)
- Voucher apply/remove (fixed amount or percentage with cap)
- Checkout, order history, order detail, profile update

### Staff (role-based)
- **Admin**: everything (staff, categories, vouchers, orders, revenue dashboard)
- **Sales**: receive/forward orders, cancel orders (reason required)
- **Warehouse**: manage flowers, stock, categories, upload images
- **Delivery**: confirm delivery and confirm customer payment
- Revenue dashboard (by year, top flowers, overview), CSV order export

### Order lifecycle
`Chờ xử lý` → `Đang giao` → `Hoàn thành`, plus `Đã hủy` (requires a written reason).
Payment status is tracked separately: `Chưa thanh toán` / `Đã thanh toán`
(payment can only be confirmed after the order is `Hoàn thành`).

### Email notifications (Gmail SMTP)
Sent to the customer at three milestones:
1. Order placed (order code, total, delivery info)
2. Order cancelled (with the seller's reason)
3. Delivered + payment confirmed

### Web API (JSON)
- `GET /api/hoa?q=&danhMuc=` — public flower list
- `GET /api/hoa/{id}` — flower detail
- `GET /api/hoa/ty-gia` — exchange rate (external API)

## Project structure
doAn_LTWeb/
Controllers/   Home, Hoa, GioHang, TaiKhoan, QuanLy, SanPham (Web API)
Models/        Hoa, HoaDon, CT_HoaDon, KhachHang, NhanVien, Voucher, ...
DuLieu.cs (ADO.NET data access), GuiMail.cs (email helper)
Views/         Home, Hoa, GioHang, TaiKhoan, QuanLy, Shared (_Layout, partials)
Images/        hoa/ (product images), banner/
App_Start/     RouteConfig, FilterConfig, BundleConfig
QL_CUA_HANG_HOA.sql   Creates the database, schema and seed data

## Getting started
Requirements: Visual Studio 2017+, .NET Framework 4.6.1, SQL Server, IIS Express.

1. **Create the database**: open `QL_CUA_HANG_HOA.sql` in SQL Server Management Studio and run it.
2. **Connection string**: set it in `doAn_LTWeb/Web.config` →
   `connectionStrings` → `QL_CUA_HANG_HOA`.
3. **Run**: open `doAn_LTWeb.sln` in Visual Studio and press F5 (or use IIS Express).

## Sample accounts
Passwords are stored as SHA-256; the seed password for every account below is `123456`.

| Role | Email |
|------|-------|
| Admin | admin@hoastore.com |
| Sales | banhang1@hoastore.com, banhang2@hoastore.com |
| Warehouse | thukho@hoastore.com |
| Delivery | giaohang@hoastore.com |

Customer accounts (e.g. `an.nv@gmail.com`) use the same seed password.

## Email configuration
`Models/GuiMail.cs` reads SMTP settings from `Web.config` `appSettings`
(`MailFrom`, `MailHost`, `MailPort`). The sender password is read from
`doAn_LTWeb/App_Data/mail.password`, which is **gitignored**.

- Create `App_Data/mail.password` and paste a Gmail **App Password**
  (requires 2-Step Verification; spaces are stripped automatically).
- If the file is missing or empty, sending is silently skipped and the
  application keeps working. Order actions are never blocked by mail errors.

## Security notes
- Real passwords/API keys are not committed; `App_Data/mail.password` stays local.
- Seed hashes are teaching examples only.
- Report/quit: never paste secrets into source, diffs, or chat.

## Verified
- Builds with `MvcBuildViews=true`.
- Order lifecycle (place → cancel with reason → forward → deliver → pay) and
  cart AJAX totals (including voucher cap) were tested against a local SQL Server.
- Real email delivery requires a valid app password; it is not verified until
  `App_Data/mail.password` is filled in.
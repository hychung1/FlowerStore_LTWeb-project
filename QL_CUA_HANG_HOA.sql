------------------------------------------------------------------
-- TẠO CƠ SỞ DỮ LIỆU: QL_CUA_HANG_HOA
------------------------------------------------------------------
CREATE DATABASE QL_CUA_HANG_HOA;
GO

USE QL_CUA_HANG_HOA;
GO

------------------------------------------------------------------
-- 1. CÁC BẢNG HỆ THỐNG & NGƯỜI DÙNG (PHÂN QUYỀN, NHÂN VIÊN, KHÁCH HÀNG)
------------------------------------------------------------------

CREATE TABLE PHANQUYEN
(
    MAQUYEN INT IDENTITY(1,1) PRIMARY KEY,
    TENQUYEN NVARCHAR(50) NOT NULL,
    MOTA NVARCHAR(200)
);
GO

CREATE TABLE KHACHHANG
(
    MAKH INT IDENTITY(1,1) PRIMARY KEY,
    HOTEN NVARCHAR(100) NOT NULL,
    SODT VARCHAR(15) UNIQUE, 
    EMAIL NVARCHAR(100) UNIQUE,
    DIACHI NVARCHAR(200),
    MATKHAU VARCHAR(255),
    NGAYTAO DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE NHANVIEN
(
    MANV INT IDENTITY(1,1) PRIMARY KEY,
    HOTEN NVARCHAR(100) NOT NULL,
    CHUCVU NVARCHAR(50),
    EMAIL NVARCHAR(100) UNIQUE,
    TENDN NVARCHAR(50) UNIQUE NOT NULL,
    MATKHAU VARCHAR(255) NOT NULL,
    TRANGTHAI BIT DEFAULT 1
);
GO

CREATE TABLE CAPQUYEN
(
    MANV INT NOT NULL,
    MAQUYEN INT NOT NULL,
    PRIMARY KEY(MANV, MAQUYEN),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV),
    FOREIGN KEY (MAQUYEN) REFERENCES PHANQUYEN(MAQUYEN)
);
GO

------------------------------------------------------------------
-- 2. CÁC BẢNG DANH MỤC & SẢN PHẨM (HOA)
------------------------------------------------------------------

CREATE TABLE LOAI_HOA
(
    MALOAI INT IDENTITY(1,1) PRIMARY KEY,
    TENLOAI NVARCHAR(100) UNIQUE NOT NULL
);
GO

CREATE TABLE HOA
(
    MAHOA INT IDENTITY(1,1) PRIMARY KEY,
    TENHOA NVARCHAR(200) NOT NULL,
    MOTA NVARCHAR(MAX),
    GIA_GOC DECIMAL(15,2) NOT NULL CHECK(GIA_GOC >= 0),
    GIA_BAN DECIMAL(15,2) NOT NULL CHECK(GIA_BAN >= 0),
    SOLUONG_TON INT DEFAULT 0 CHECK(SOLUONG_TON >= 0),
    HINHANH NVARCHAR(255),
    MALOAI INT NOT NULL FOREIGN KEY REFERENCES LOAI_HOA(MALOAI),
    TRANGTHAI BIT DEFAULT 1
);
GO

------------------------------------------------------------------
-- 3. HÓA ĐƠN & CHI TIẾT HÓA ĐƠN
------------------------------------------------------------------

CREATE TABLE HOADON
(
    MAHD INT IDENTITY(1,1) PRIMARY KEY,
    NGAYLAP DATETIME DEFAULT GETDATE(),
    MAKH INT FOREIGN KEY REFERENCES KHACHHANG(MAKH),
    MANV INT FOREIGN KEY REFERENCES NHANVIEN(MANV),
    TONGTIEN_HANG DECIMAL(15,2) DEFAULT 0,
    TONG_THANHTOAN DECIMAL(15,2) DEFAULT 0,
    TRANGTHAI NVARCHAR(50) DEFAULT N'Chờ xử lý',
    DIACHI_GIAO NVARCHAR(200),
    SDT_GIAO VARCHAR(15),
    LYDO_HUY NVARCHAR(200)
);
GO

CREATE TABLE CT_HOADON
(
    MAHD INT NOT NULL FOREIGN KEY REFERENCES HOADON(MAHD),
    MAHOA INT NOT NULL FOREIGN KEY REFERENCES HOA(MAHOA),
    SOLUONG INT CHECK(SOLUONG > 0),
    DONGIA DECIMAL(15,2) NOT NULL, -- Giá tại thời điểm mua
    THANHTIEN DECIMAL(15,2),
    PRIMARY KEY (MAHD, MAHOA)
);
GO

CREATE TABLE THANHTOAN
(
    MAHD INT PRIMARY KEY FOREIGN KEY REFERENCES HOADON(MAHD),
    HINHTHUC NVARCHAR(50) NOT NULL, -- Tiền mặt, Chuyển khoản, MoMo...
    NGAYTHANHTOAN DATETIME DEFAULT GETDATE(),
    SOTIEN DECIMAL(15,2),
    TRANGTHAI NVARCHAR(50) DEFAULT N'Chưa thanh toán'
);
GO

CREATE TABLE VOUCHER
(
    MAVOUCHER VARCHAR(20) PRIMARY KEY,
    TEN_VOUCHER NVARCHAR(100),
    LOAI_GIAMGIA NVARCHAR(10) NOT NULL DEFAULT N'TIENMAT' CHECK(LOAI_GIAMGIA IN (N'TIENMAT', N'PHANTRAM')),
    GIATRI DECIMAL(15,2) NOT NULL, -- Số tiền giảm hoặc % giảm
    DONHANG_TOITHIEU DECIMAL(15,2) DEFAULT 0,
    GIAM_TOIDA DECIMAL(15,2),
    NGAYBATDAU DATETIME,
    NGAYKETTHUC DATETIME,
    SOLUONG_DUNG INT DEFAULT 100
);
GO


------------------------------------------------------------------
-- 4. INSERT DỮ LIỆU MẪU (20 HOA, 10 KHÁCH HÀNG, 5 NHÂN VIÊN)
------------------------------------------------------------------

-- 4.1. Phân quyền
INSERT INTO PHANQUYEN (TENQUYEN, MOTA) VALUES 
(N'Admin', N'Quản trị viên toàn hệ thống'),
(N'Nhân viên bán hàng', N'Tiếp nhận và xử lý đơn hoa'),
(N'Quản lý kho', N'Kiểm kê hoa tươi, kho bãi'),
(N'Nhân viên giao hàng', N'Xem đơn đang giao và xác nhận hoàn thành');
GO

-- 4.2. Nhân viên (5 nhân viên)
-- Mật khẩu mẫu của mọi tài khoản bên dưới là 123456, được lưu dạng SHA-256.
INSERT INTO NHANVIEN (HOTEN, CHUCVU, EMAIL, TENDN, MATKHAU, TRANGTHAI) VALUES 
(N'Nguyễn Quản Trị', N'Admin', 'admin@hoastore.com', 'admin', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1),
(N'Trần Thị Bán Hàng', N'Bán hàng', 'banhang1@hoastore.com', 'banhang1', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1),
(N'Lê Văn Bán Hàng', N'Bán hàng', 'banhang2@hoastore.com', 'banhang2', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1),
(N'Phạm Thủ Kho', N'Thủ kho', 'thukho@hoastore.com', 'thukho', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1),
(N'Hoàng Giao Hàng', N'Shipper', 'giaohang@hoastore.com', 'giaohang', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 1);
GO

-- Cấp quyền
INSERT INTO CAPQUYEN (MANV, MAQUYEN) VALUES 
(1, 1), (2, 2), (3, 2), (4, 3), (5, 4);
GO

-- 4.3. Khách hàng (10 khách hàng)
INSERT INTO KHACHHANG (HOTEN, SODT, EMAIL, DIACHI, MATKHAU) VALUES 
(N'Nguyễn Văn An', '0901111111', 'an.nv@gmail.com', N'12 Lê Lợi, Q.1, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Trần Thị Bình', '0902222222', 'binh.tt@gmail.com', N'45 Nguyễn Huệ, Q.1, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Lê Hoàng Cường', '0903333333', 'cuong.lh@gmail.com', N'78 Cách Mạng Tháng 8, Q.3, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Phạm Thị Dung', '0904444444', 'dung.pt@gmail.com', N'123 Hai Bà Trưng, Q.1, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Vũ Minh Đức', '0905555555', 'duc.vm@gmail.com', N'90 Điện Biên Phủ, Q.Bình Thạnh, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Đỗ Thị Hoa', '0906666666', 'hoa.dt@gmail.com', N'15 Lê Văn Sỹ, Q.3, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Bùi Văn Hùng', '0907777777', 'hung.bv@gmail.com', N'50 Hoàng Văn Thụ, Q.Phú Nhuận, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Ngô Thanh Lan', '0908888888', 'lan.nt@gmail.com', N'88 Phan Xích Long, Q.Phú Nhuận, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Dương Trung Kiên', '0909999999', 'kien.dt@gmail.com', N'33 Trường Chinh, Q.Tân Bình, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'),
(N'Lý Mạc Sầu', '0900000000', 'sieu.pham@gmail.com', N'99 Nguyễn Thị Minh Khai, Q.3, TP.HCM', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92');
GO

-- 4.4. Loại hoa
INSERT INTO LOAI_HOA (TENLOAI) VALUES 
(N'Hoa Sinh Nhật'),
(N'Hoa Khai Trương'),
(N'Hoa Cưới'),
(N'Lan Hồ Điệp'),
(N'Hoa Chia Buồn');
GO

-- 4.4b. Voucher mẫu
INSERT INTO VOUCHER (MAVOUCHER, TEN_VOUCHER, LOAI_GIAMGIA, GIATRI, DONHANG_TOITHIEU, GIAM_TOIDA, NGAYBATDAU, NGAYKETTHUC, SOLUONG_DUNG) VALUES
('HOA50', N'Giảm 50.000 đồng', N'TIENMAT', 50000, 0, NULL, '2026-01-01', '2027-12-31', 100),
('HOA10', N'Giảm 10% đơn hoa', N'PHANTRAM', 10, 0, 100000, '2026-01-01', '2027-12-31', 100),
('GIAM50K', N'Giảm 50.000đ cho đơn từ 300.000đ', N'TIENMAT', 50000, 300000, NULL, '2026-01-01', '2027-12-31', 100);
GO

-- 4.5. Sản phẩm Hoa (Đúng 20 Entity Hoa)
INSERT INTO HOA (TENHOA, MOTA, GIA_GOC, GIA_BAN, SOLUONG_TON, MALOAI, HINHANH) VALUES
(N'Nắng Ấm Yêu Thương', N'Bó hoa hướng dương kết hợp cúc calimero', 550000, 490000, 20, 1, 'hoa1.jpg'),
(N'Ngọt Ngào Tuổi Trẻ', N'Hoa hồng kem dâu nhẹ nhàng tặng người thương', 650000, 580000, 15, 1, 'hoa2.jpg'),
(N'Khúc Ca Mùa Hè', N'Hồng đỏ kết hợp hoa bi trắng thanh lịch', 500000, 450000, 25, 1, 'hoa3.jpg'),
(N'Hạnh Phúc Đong Đầy', N'Bó hoa hồng pastel sang trọng', 750000, 690000, 10, 1, 'hoa4.jpg'),
(N'Mộc Mạc Chân Thành', N'Hoa cúc tana tinh khôi, nhẹ nhàng', 400000, 350000, 30, 1, 'hoa5.jpg'),

(N'Thành Công Rực Rỡ', N'Lẵng hoa khai trương hồng đỏ kết hợp đồng tiền', 1200000, 1050000, 12, 2, 'hoa6.jpg'),
(N'Vững Bước Vươn Xa', N'Kệ hoa 2 tầng tông vàng đỏ thịnh vượng', 1500000, 1350000, 8, 2, 'hoa7.jpg'),
(N'Đại Lộc Phát Tài', N'Kệ hoa khai trương cỡ lớn hồng phát', 2000000, 1850000, 5, 2, 'hoa8.jpg'),
(N'Kinh Doanh Phát Đạt', N'Lẵng hoa hướng dương kết hợp hoa lan', 1100000, 990000, 14, 2, 'hoa9.jpg'),

(N'E Ắp Duyên Thầm', N'Bó hoa cầm tay cô dâu bằng hoa baby trắng', 450000, 390000, 18, 3, 'hoa10.jpg'),
(N'Giây Phút Thiêng Liêng', N'Hoa cầm tay cô dâu tulip trắng cao cấp', 850000, 750000, 10, 3, 'hoa11.jpg'),
(N'Tình Yêu Vĩnh Cửu', N'Bó hoa hồng Ecuador nhập khẩu cho ngày cưới', 1200000, 1100000, 7, 3, 'hoa12.jpg'),

(N'Lan Hồ Điệp Trắng Tinh Khôi', N'Chậu lan hồ điệp trắng 5 cành sang trọng', 2000000, 1800000, 10, 4, 'hoa13.jpg'),
(N'Lan Hồ Điệp Tím Quý Phái', N'Chậu lan hồ điệp tím đại diện thịnh vượng', 2500000, 2200000, 6, 4, 'hoa14.jpg'),
(N'Lan Hồ Điệp Vàng Tài Lộc', N'Chậu lan vàng rực rỡ biếu đối tác, sếp', 2800000, 2500000, 5, 4, 'hoa15.jpg'),
(N'Sắc Xuân Sum Vầy', N'Chậu lan hồ điệp kết hợp tiểu cảnh', 3500000, 3200000, 4, 4, 'hoa16.jpg'),

(N'Kính Viếng - Giọt Lệ Tình', N'Vòng hoa chia buồn truyền thống trang nghiêm', 700000, 650000, 15, 5, 'hoa17.jpg'),
(N'Bình Yên Phương Xa', N'Kệ hoa chia buồn tông trắng xám hiện đại', 900000, 850000, 12, 5, 'hoa18.jpg'),
(N'Lời Tiễn Biệt', N'Lẵng hoa tang lễ thành kính phân ưu', 800000, 720000, 10, 5, 'hoa19.jpg'),
(N'Vĩnh Nhớ', N'Kệ hoa chia buồn hoa lan tím và cúc trắng', 1100000, 990000, 8, 5, 'hoa20.jpg');
GO
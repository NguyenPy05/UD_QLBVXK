CREATE DATABASE QL_BANVEXEKHACH
USE QL_BANVEXEKHACH

CREATE TABLE NHANVIEN
(
	MANV INT IDENTITY(1,1) PRIMARY KEY, -- Mã nhân viên tự động tăng
	HOTENNV NVARCHAR(50),
	SDT CHAR(11),
	EMAIL NVARCHAR(50),
	CALAMVIEC NVARCHAR(50),
	LUONG MONEY,
	MATKHAU CHAR(20),
	VAITRO NVARCHAR(20)
);

CREATE TABLE KHACHHANG
(
	MAKH INT IDENTITY(1,1) PRIMARY KEY, -- Mã khách hàng tự động tăng
	HOTENKH NVARCHAR(50),
	SDT CHAR(11),
	EMAIL NVARCHAR(50)
);

CREATE TABLE TAIXE
(
	MATX INT IDENTITY(1,1) PRIMARY KEY, -- Mã tài xế tự động tăng
	HOTENTX NVARCHAR(50),
	SDT CHAR(11),
	BANGLAI NVARCHAR(50)
);

CREATE TABLE XE
(
	MAXE INT IDENTITY(1,1) PRIMARY KEY, -- Mã xe tự động tăng
	BIENSO NCHAR(10),
	LOAIXE NVARCHAR(50)
);

CREATE TABLE GHEXE
(
	MAGHEXE INT NOT NULL,
	MAXE INT NOT NULL, -- Liên kết với bảng XE
	TONGGHE INT,
	CONSTRAINT PK_GHEXE PRIMARY KEY (MAGHEXE,MAXE),
	CONSTRAINT FK_GHEXE_XE FOREIGN KEY(MAXE) REFERENCES XE(MAXE)
);

CREATE TABLE DIADIEM
(
	MADIADIEM INT IDENTITY(1,1) PRIMARY KEY, -- Mã địa điểm tự động tăng
	TENDIADIEM NVARCHAR(50)
);

CREATE TABLE TUYENXE
(
	MATUYEN INT IDENTITY(1,1) PRIMARY KEY, -- Mã tuyến tự động tăng
	DIEMKHOIHANH INT, -- Liên kết với bảng DIADIEM
	DIEMDEN INT,
	TENTUYEN NVARCHAR(100),
	CONSTRAINT FK_TUYENXE_DIADIEM FOREIGN KEY(DIEMKHOIHANH) REFERENCES DIADIEM(MADIADIEM),
	CONSTRAINT FK_TUYENXE_DIADIEM_DEN FOREIGN KEY(DIEMDEN) REFERENCES DIADIEM(MADIADIEM)
);

CREATE TABLE CHUYENXE
(
	MACH INT IDENTITY(1,1) PRIMARY KEY, -- Mã chuyến tự động tăng
	MATUYEN INT, -- Liên kết với bảng TUYENXE
	MAXE INT, -- Liên kết với bảng XE
	NGAYKHOIHANH DATE,
	THOIGIANKHOIHANH NVARCHAR(50),
	THOIGIANDICHUYEN NVARCHAR(50),
	MATX INT, -- Liên kết với bảng TAIXE
	GIA DECIMAL(10,2),
	CONSTRAINT FK_CHUYENXE_TUYENXE FOREIGN KEY(MATUYEN) REFERENCES TUYENXE(MATUYEN),
	CONSTRAINT FK_CHUYENXE_XE FOREIGN KEY(MAXE) REFERENCES XE(MAXE),
	CONSTRAINT FK_XE_TAIXE FOREIGN KEY(MATX) REFERENCES TAIXE(MATX)
);

CREATE TABLE VE
(
	MAVE INT IDENTITY(1,1) PRIMARY KEY, -- Mã vé tự động tăng
	MAKH INT, -- Liên kết với bảng KHACHHANG
	MANV INT, -- Liên kết với bảng NHANVIEN
	THANHTIEN DECIMAL(10,2),
	NGAYMUA DATE,
	CONSTRAINT FK_VE_KHACHHANG FOREIGN KEY(MAKH) REFERENCES KHACHHANG(MAKH),
	CONSTRAINT FK_VE_NHANVIEN FOREIGN KEY(MANV) REFERENCES NHANVIEN(MANV)
);

CREATE TABLE CHITIETVE
(
	MACTV INT IDENTITY(1,1) PRIMARY KEY, -- Mã chi tiết vé tự động tăng
	MAVE INT, -- Liên kết với bảng VE
	MACH INT, -- Liên kết với bảng CHUYENXE
	MASOGHE INT, -- Mã ghế (liên kết với bảng GHEXE)
	TRANGTHAIGHE INT,
	CONSTRAINT FK_CHITIETVE_VE FOREIGN KEY(MAVE) REFERENCES VE(MAVE),
	CONSTRAINT FK_VE_CHUYENXE FOREIGN KEY(MACH) REFERENCES CHUYENXE(MACH)
);

INSERT INTO NHANVIEN (HOTENNV, SDT, EMAIL, CALAMVIEC, LUONG, MATKHAU, VAITRO)
VALUES 
('Nguyen Van A', '0912345678', 'a@gmail.com', 'Sáng', 10000000, '123456', N'Quản lý'),
('Tran Thi B', '0918765432', 'b@gmail.com', 'Chiều', 12000000, '654321', N'Nhân viên');

INSERT INTO KHACHHANG (HOTENKH, SDT, EMAIL)
VALUES 
('Le Thi C', '0901234567', 'c@gmail.com'),
('Pham Van D', '0907654321', 'd@gmail.com');

INSERT INTO TAIXE (HOTENTX, SDT, BANGLAI)
VALUES 
('Nguyen Van T', '0923456789', 'B2'),
('Tran Van K', '0929876543', 'C');

INSERT INTO XE (BIENSO, LOAIXE)
VALUES 
('79A-12345', 'Xe khách 30 chỗ'),
('79B-54321', 'Xe khách 30 chỗ');

INSERT INTO DIADIEM (TENDIADIEM)
VALUES
(N'An Giang'),
(N'Bà Rịa - Vũng Tàu'),
(N'Bắc Giang'),
(N'Bắc Kạn'),
(N'Bạc Liêu'),
(N'Bắc Ninh'),
(N'Bến Tre'),
(N'Bình Định'),
(N'Bình Dương'),
(N'Bình Phước'),
(N'Bình Thuận'),
(N'Cà Mau'),
(N'Cần Thơ'),
(N'Cao Bằng'),
(N'Đà Nẵng'),
(N'Đắk Lắk'),
(N'Đắk Nông'),
(N'Điện Biên'),
(N'Đồng Nai'),
(N'Đồng Tháp'),
(N'Gia Lai'),
(N'Hà Giang'),
(N'Hà Nam'),
(N'Hà Nội'),
(N'Hà Tĩnh'),
(N'Hải Dương'),
(N'Hải Phòng'),
(N'Hậu Giang'),
(N'Hòa Bình'),
(N'Hưng Yên'),
(N'Khánh Hòa'),
(N'Kiên Giang'),
(N'Kon Tum'),
(N'Lai Châu'),
(N'Lâm Đồng'),
(N'Lạng Sơn'),
(N'Lào Cai'),
(N'Long An'),
(N'Nam Định'),
(N'Nghệ An'),
(N'Ninh Bình'),
(N'Ninh Thuận'),
(N'Phú Thọ'),
(N'Phú Yên'),
(N'Quảng Bình'),
(N'Quảng Nam'),
(N'Quảng Ngãi'),
(N'Quảng Ninh'),
(N'Quảng Trị'),
(N'Sóc Trăng'),
(N'Sơn La'),
(N'Tây Ninh'),
(N'Thái Bình'),
(N'Thái Nguyên'),
(N'Thanh Hóa'),
(N'Thừa Thiên - Huế'),
(N'Tiền Giang'),
(N'TP Hồ Chí Minh'),
(N'Trà Vinh'),
(N'Tuyên Quang'),
(N'Vĩnh Long'),
(N'Vĩnh Phúc'),
(N'Yên Bái');



INSERT INTO TUYENXE (DIEMKHOIHANH, DIEMDEN, TENTUYEN)
VALUES
(31, 15, N'Nha Trang - Đà Nẵng'), -- Nha Trang -> Đà Nẵng (Khánh Hòa -> Đà Nẵng)
(15, 58, N'Đà Nẵng - Sài Gòn'), -- Đà Nẵng -> TP Hồ Chí Minh
(58, 24, N'Sài Gòn - Hà Nội'), -- TP Hồ Chí Minh -> Hà Nội
(24, 31, N'Hà Nội - Nha Trang'); -- Hà Nội -> Nha Trang (Hà Nội -> Khánh Hòa)

INSERT INTO CHUYENXE (MATUYEN, MAXE, NGAYKHOIHANH, THOIGIANKHOIHANH, THOIGIANDICHUYEN, MATX, GIA)
VALUES 
(1, 1, '2024-11-20', '08:00', '10:00', 1, 500000), -- Tuyến Nha Trang -> Da Nang
(2, 2, '2024-11-21', '09:00', '11:30', 2, 400000); -- Tuyến Da Nang -> Sai Gon


-- Thêm ghế cho xe 1
DECLARE @i INT = 1;  -- Biến đếm ghế
DECLARE @maXe INT = 1; -- Mã xe hiện tại

WHILE @i <= 30
BEGIN
    INSERT INTO GHEXE (MAGHEXE, MAXE, TONGGHE)
    VALUES (@i, @maXe, 30); -- Ghế cho xe 1 với mã ghế từ 1 đến 30
    SET @i = @i + 1;
END;

-- Thêm ghế cho xe 2
SET @i = 1; -- Reset biến đếm ghế
SET @maXe = 2; -- Chuyển sang xe 2

WHILE @i <= 30
BEGIN
    INSERT INTO GHEXE (MAGHEXE, MAXE, TONGGHE)
    VALUES (@i, @maXe, 30); -- Ghế cho xe 2 với mã ghế từ 1 đến 30
    SET @i = @i + 1;
END;


INSERT INTO VE (MAKH, MANV, THANHTIEN, NGAYMUA)
VALUES 
(1, 1, 500000, '2024-11-15'),
(2, 2, 400000, '2024-11-16');

INSERT INTO CHITIETVE (MAVE, MACH, MASOGHE, TRANGTHAIGHE)
VALUES 
(1, 1, 1, 1), -- Vé 1, chuyến 1, ghế 1, trạng thái đã đặt (1)
(2, 2, 2, 1); -- Vé 2, chuyến 2, ghế 2, trạng thái đã đặt (1)

CREATE PROCEDURE sp_TraCuuVeBySDT
    @SoDienThoai NVARCHAR(20)
AS
BEGIN
    SELECT 
        VE.MAVE,
        KHACHHANG.HOTENKH AS TenKhachHang,
        TUYENXE.TENTUYEN AS TenChuyen,
        STRING_AGG(CAST(CHITIETVE.MASOGHE AS NVARCHAR), ', ') AS GheDaDat,
        CHUYENXE.NGAYKHOIHANH AS NgayKhoiHanh,
        CHUYENXE.THOIGIANKHOIHANH AS GioKhoiHanh,
        VE.THANHTIEN AS ThanhTien
    FROM 
        VE
    INNER JOIN KHACHHANG ON VE.MAKH = KHACHHANG.MAKH
    INNER JOIN CHITIETVE ON VE.MAVE = CHITIETVE.MAVE
    INNER JOIN CHUYENXE ON CHITIETVE.MACH = CHUYENXE.MACH
    INNER JOIN TUYENXE ON CHUYENXE.MATUYEN = TUYENXE.MATUYEN
    WHERE 
        KHACHHANG.SDT = @SoDienThoai
    GROUP BY 
        VE.MAVE, KHACHHANG.HOTENKH, TUYENXE.TENTUYEN, CHUYENXE.NGAYKHOIHANH, CHUYENXE.THOIGIANKHOIHANH, VE.THANHTIEN;
END;

				  
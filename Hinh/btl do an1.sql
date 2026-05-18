CREATE DATABASE QuanLyNhaHangE1;
GO

USE QuanLyNhaHangE1;
GO
CREATE TABLE DanhMuc (
    MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
    Ten NCHAR(20) NOT NULL
);
	CREATE TABLE NhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    Ten NVARCHAR(50),
    TenDangNhap NVARCHAR(50) UNIQUE,
    MatKhau NVARCHAR(255),
    ChucVu NVARCHAR(20),       -- 'admin' hoặc 'nhanvien'
    DiaChi NVARCHAR(100),
    GioiTinh BIT,              -- 0 = Nam, 1 = Nữ
    HinhAnh NVARCHAR(255)



);
CREATE TABLE Mon (
    MaMon INT PRIMARY KEY IDENTITY(1,1),
    Ten NVARCHAR(50),
    MaDanhMuc INT FOREIGN KEY REFERENCES DanhMuc(MaDanhMuc),
    GiaTien FLOAT
);

CREATE TABLE BanAn (
    MaSoBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50)
);
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    Ngay DATETIME,
    MaNhanVien INT FOREIGN KEY REFERENCES NhanVien(MaNhanVien),
    MaSoBan INT FOREIGN KEY REFERENCES BanAn(MaSoBan),
    TamTinh FLOAT,
    GiamGia FLOAT,
    TongTien FLOAT
);

-- Danh Mục
INSERT INTO DanhMuc (Ten) VALUES (N'Hải sản'), (N'Nướng'), (N'Lẩu'), (N'Đồ uống');

-- Bàn Ăn
INSERT INTO BanAn (TenBan) VALUES (N'Bàn 1'), (N'Bàn 2'), (N'Bàn VIP');

INSERT INTO NhanVien (Ten, TenDangNhap, MatKhau, ChucVu, DiaChi, GioiTinh, HinhAnh)
VALUES 
(N'Admin',        'admin',    '123', 'admin',    N'Hà Nội',     0, ''),
(N'Nhân viên A',  'nhanvien', '123', 'nhanvien', N'Hồ Chí Minh', 1, '');



-- Món Ăn
INSERT INTO Mon (Ten, MaDanhMuc, GiaTien)
VALUES (N'Tôm hấp', 1, 150000), (N'Lẩu thái', 3, 250000), (N'Nước suối', 4, 10000);

SELECT * FROM NhanVien;

SELECT * FROM NhanVien WHERE TenDangNhap = 'admin';
UPDATE NhanVien SET MatKhau = 'qqq' WHERE TenDangNhap = 'qqq';
SELECT * FROM NhanVien WHERE TenDangNhap = 'admin'

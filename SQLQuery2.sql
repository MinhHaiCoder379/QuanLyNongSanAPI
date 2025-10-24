CREATE DATABASE NhaXanh365;
GO

USE NhaXanh365;
GO

CREATE TABLE NguoiDung (
    MaNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    SoDienThoai NVARCHAR(15),
    DiaChi NVARCHAR(255),
    VaiTro NVARCHAR(20) CHECK (VaiTro IN (N'khách hàng', N'quản trị')),
    NgayTao DATETIME DEFAULT GETDATE()
);

CREATE TABLE DanhMuc (
    MaDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(MAX),
    HinhAnh NVARCHAR(255),
    MaDanhMucCha INT NULL,
    FOREIGN KEY (MaDanhMucCha) REFERENCES DanhMuc(MaDanhMuc)
);

CREATE TABLE SanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    MaDanhMuc INT NOT NULL,
    TenSanPham NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(MAX),
    GiaBan DECIMAL(10,2),
    GiamGia DECIMAL(5,2) DEFAULT 0,
    SoLuongTon INT DEFAULT 0,
    ThuongHieu NVARCHAR(100),
    HinhAnhChinh NVARCHAR(255),
    NgayTao DATETIME DEFAULT GETDATE(),
    NgayCapNhat DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc)
);

CREATE TABLE HinhAnhSanPham (
    MaHinhAnh INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    DuongDan NVARCHAR(255),
    ChuThich NVARCHAR(255),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

CREATE TABLE DonHang (
    MaDonHang INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung INT NOT NULL,
    NgayDat DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(20) CHECK (TrangThai IN (N'chờ xử lý', N'đang giao', N'đã giao', N'đã hủy')),
    TongTien DECIMAL(10,2),
    DiaChiGiaoHang NVARCHAR(255),
    PhuongThucThanhToan NVARCHAR(50) CHECK (PhuongThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'MoMo')),
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);


CREATE TABLE ChiTietDonHang (
    MaChiTiet INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT,
    GiaLucMua DECIMAL(10,2),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

CREATE TABLE DanhGia (
    MaDanhGia INT IDENTITY(1,1) PRIMARY KEY,
    MaSanPham INT NOT NULL,
    MaNguoiDung INT NOT NULL,
    DiemDanhGia INT CHECK (DiemDanhGia BETWEEN 1 AND 5),
    NoiDung NVARCHAR(MAX),
    NgayDanhGia DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);

-- Thêm danh mục
INSERT INTO DanhMuc (TenDanhMuc, MoTa) VALUES
(N'Nồi cơm điện', N'Nồi cơm điện, cơm điện tử, đa năng...'),
(N'Quạt điện', N'Các loại quạt máy, quạt treo tường, quạt cây...'),
(N'Máy lọc nước', N'Máy lọc nước, bình lọc...'),
(N'Máy hút bụi', N'Robot hút bụi, máy hút bụi cầm tay...');

-- Thêm sản phẩm
INSERT INTO SanPham (MaDanhMuc, TenSanPham, MoTa, GiaBan, GiamGia, SoLuongTon, ThuongHieu, HinhAnhChinh)
VALUES
(1, N'Nồi cơm điện Sharp 1.8L', N'Nồi cơm điện Sharp dung tích 1.8 lít, tiết kiệm điện', 1590000, 14, 20, N'Sharp', N'sharp-1.8L.jpg'),
(2, N'Quạt treo tường Kangaroo 5 cánh', N'Quạt treo tường 3 tốc độ, êm ái, tiết kiệm điện', 590000, 39, 15, N'Kangaroo', N'kangaroo-kg723.jpg'),
(3, N'Máy lọc nước RO Hòa Phát', N'Máy lọc nước 11 lõi, công nghệ Hàn Quốc', 3590000, 45, 10, N'Hòa Phát', N'hoaphat-hpr526.jpg'),
(4, N'Robot hút bụi Xiaomi E5', N'Robot hút bụi thông minh điều khiển qua điện thoại', 1499000, 39, 12, N'Xiaomi', N'xiaomi-e5.jpg');

Select * from DanhMuc
Select * from SanPham
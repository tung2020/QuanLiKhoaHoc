
CREATE DATABASE UDQLHocVien;
GO
USE UDQLHocVien;
GO

-- Bảng Học viên
CREATE TABLE HocVien (
    MaHocVien INT IDENTITY(1,1) PRIMARY KEY,
    MaSoHocVien NVARCHAR(20) UNIQUE NOT NULL, 
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(3) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh DATE,
    Email NVARCHAR(100),
    SoDienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255),
	MaLopHoc INT NULL
	alter table HocVien add CONSTRAINT FK_HocVien_LopHoc FOREIGN KEY (MaLopHoc) REFERENCES LopHoc(MaLopHoc)
);

CREATE TABLE LopHoc (
    MaLopHoc INT IDENTITY(1,1) PRIMARY KEY,
    TenLopHoc NVARCHAR(100),
    MoTa NVARCHAR(255),
	MaKhoa INT
	CONSTRAINT FK_LopHoc_Khoa FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
)

CREATE TABLE GiaoVien (
    MaGiaoVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100),
    GioiTinh NVARCHAR(3) NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    Email NVARCHAR(100),
    SoDienThoai NVARCHAR(20),
    ChuyenMon NVARCHAR(255)
)

CREATE TABLE MonHoc (
    MaMonHoc INT IDENTITY(1,1) PRIMARY KEY,
    TenMonHoc NVARCHAR(100),
    MoTa NVARCHAR(255)
)

CREATE TABLE GiaoVien_MonHoc (
    MaGiaoVien INT,
    MaMonHoc INT,
    PRIMARY KEY (MaGiaoVien, MaMonHoc),
    FOREIGN KEY (MaGiaoVien) REFERENCES GiaoVien(MaGiaoVien),
    FOREIGN KEY (MaMonHoc) REFERENCES MonHoc(MaMonHoc)
)

CREATE TABLE ThoiKhoaBieu (
   CREATE TABLE ThoiKhoaBieu (
    MaTKB INT IDENTITY(1,1) PRIMARY KEY,
    MaLopHoc INT,
    MaMonHoc INT,
    MaGiaoVien INT,
    NgayHoc DATE,              
    GioBatDau TIME,             
    GioKetThuc TIME,    
    LaBuoiDayBu BIT DEFAULT 0,  
    FOREIGN KEY (MaLopHoc) REFERENCES LopHoc(MaLopHoc) ON DELETE CASCADE,
    FOREIGN KEY (MaMonHoc) REFERENCES MonHoc(MaMonHoc) ON DELETE CASCADE,
    FOREIGN KEY (MaGiaoVien) REFERENCES GiaoVien(MaGiaoVien) ON DELETE CASCADE,
	ALTER TABLE ThoiKhoaBieu 
ADD CONSTRAINT FK_ThoiKhoaBieu_PhongHoc
FOREIGN KEY (MaPhong) 
REFERENCES PhongHoc(MaPhong) 
ON DELETE CASCADE;
)

CREATE TABLE DangKyThi (
    MaDangKy INT IDENTITY(1,1) PRIMARY KEY,
    MaHocVien INT,
    MaLopHoc INT,
    NgayThi DATETIME,
    FOREIGN KEY (MaHocVien) REFERENCES HocVien(MaHocVien)ON DELETE CASCADE,
    FOREIGN KEY (MaLopHoc) REFERENCES LopHoc(MaLopHoc)ON DELETE CASCADE
)

CREATE TABLE KetQuaThi (
    MaKetQua INT IDENTITY(1,1) PRIMARY KEY,
    MaHocVien INT,
    MaLopHoc INT,
    DiemThi DECIMAL(5,2),
    NgayThi DATETIME,
    FOREIGN KEY (MaHocVien) REFERENCES HocVien(MaHocVien),
    FOREIGN KEY (MaLopHoc) REFERENCES LopHoc(MaLopHoc)
)

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) UNIQUE NOT NULL,
    MatKhau NVARCHAR(255) NOT NULL,
    LoaiTaiKhoan NVARCHAR(10) CHECK (LoaiTaiKhoan IN (N'Admin', N'Giáo Viên')) NOT NULL,
    MaGiaoVien INT NULL, 
    FOREIGN KEY (MaGiaoVien) REFERENCES GiaoVien(MaGiaoVien) ON DELETE CASCADE
)
CREATE TABLE Khoa (
    MaKhoa INT IDENTITY(1,1) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL
)
create table PhongHoc(
	MaPhong int identity(1,1) primary key,
	TenPhongHoc nvarchar(50) not null

	)

INSERT INTO HocVien (MaSoHocVien, HoTen, GioiTinh, NgaySinh, Email, SoDienThoai, DiaChi) 
VALUES 
('220650', N'Nguyễn Văn Mới', N'Nam', '2000-05-10', 'nguyenvana@example.com', '0987654321', N'Cần Thơ'),
('220250', N'Trần Thị Thu', N'Nữ', '2001-08-15', 'tranthib@example.com', '0978123456', N'Cần Thơ')

INSERT INTO LopHoc (TenLopHoc, MoTa) 
VALUES 
(N'TH2501', N'Lớp tin học 01'), 
(N'DT2501', N'Lớp điện tử 01'),		
(N'NN2501', N'Lớp ngoại ngữ 01')

INSERT INTO GiaoVien (HoTen, GioiTinh, Email, SoDienThoai, ChuyenMon) 
VALUES 
(N'Phạm Văn Mới', N'Nam', 'phamvanc@example.com', '0905123456', N'Tiếng Anh'),
(N'Lê Thị Phát', N'Nữ', 'lethid@example.com', '0916234567', N'Tin học')

INSERT INTO MonHoc (TenMonHoc, MoTa) 
VALUES 
(N'Tiếng Anh', N'Tiếng Anh IELTS'),
(N'Điện tử', N'Kỹ thuật điện tử'),
(N'Tin học', N'Tin học nâng cao')

INSERT INTO GiaoVien_MonHoc (MaGiaoVien, MaMonHoc) 
VALUES 
(1, 1),
(2, 3)

INSERT INTO HocVien_LopHoc (MaHocVien, MaLopHoc) 
VALUES 
(1, 1),
(2, 3)


INSERT INTO ThoiKhoaBieu (MaLopHoc, MaMonHoc, MaGiaoVien, ThoiGianBatDau, ThoiGianKetThuc, LaBuoiDayBu) 
VALUES 
(1, 3, 2, '2025-03-10 08:00:00', '2025-03-10 10:00:00', 0), 
(3, 1, 1, '2025-03-11 09:00:00', '2025-03-11 11:00:00', 0)

INSERT INTO DangKyThi (MaHocVien, MaLopHoc, NgayThi) 
VALUES 
(1, 1, '2025-06-20'), 
(2, 3, '2025-06-21')

INSERT INTO KetQuaThi (MaHocVien, MaLopHoc, DiemThi, NgayThi) 
VALUES 
(1, 1, 8.5, '2025-06-20'), 
(2, 3, 7.0, '2025-06-21');

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan, MaGiaoVien) 
VALUES 
(N'admin', N'123456', N'Admin', NULL);

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan, MaGiaoVien) 
VALUES 
(N'Admin', N'12345', N'Admin', NULL),
(N'gv_phamvanmoi', N'000001', N'Giáo Viên', 1), 
(N'gv_lethiphat', N'000001', N'Giáo Viên', 2);


INSERT INTO Khoa (TenKhoa) VALUES (N'Điện tử'), (N'Tin học'), (N'Tiếng Anh');
UPDATE LopHoc SET MaKhoa = 2 WHERE TenLopHoc = N'Lớp TH2501'; 
UPDATE LopHoc SET MaKhoa = 1 WHERE TenLopHoc = N'Lớp DT2501';  
UPDATE LopHoc SET MaKhoa = 3 WHERE TenLopHoc = N'Lớp NN2501'; 

select lh.TenLopHoc, lh.MaLopHoc, mh.TenMonHoc , gv.HoTen, tkb.NgayHoc, tkb.GioBatDau, tkb.GioKetThuc, tkb.LaBuoiDayBu,gv.MaGiaoVien , tkb.MaTKB, ph.TenPhongHoc, ph.MaPhong
                    from ThoiKhoaBieu tkb
                    join LopHoc lh on tkb.MaLopHoc = lh.MaLopHoc
                    join MonHoc mh on tkb.MaMonHoc = mh.MaMonHoc
                    join PhongHoc ph tkb.MaPhong = ph.MaPhong
                    join GiaoVien gv on tkb.MaGiaoVien = gv.MaGiaoVien

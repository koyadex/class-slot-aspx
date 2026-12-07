-- ============================================================================
-- SCRIPT TẠO CSDL & DỮ LIỆU MẪU - WEBSITE HỖ TRỢ ĐỀ XUẤT & QUẢN LÝ LỊCH HỌC BÙ
-- Hệ quản trị CSDL: Microsoft SQL Server 2016 trở lên
-- ============================================================================

IF DB_ID(N'QL_LichHocBu') IS NULL
BEGIN
    CREATE DATABASE QL_LichHocBu;
END
GO

USE QL_LichHocBu;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Xóa các bảng cũ theo thứ tự ngược khóa ngoại (nếu chạy lại script)
IF OBJECT_ID(N'dbo.ThongBao', N'U') IS NOT NULL DROP TABLE dbo.ThongBao;
IF OBJECT_ID(N'dbo.BinhChon', N'U') IS NOT NULL DROP TABLE dbo.BinhChon;
IF OBJECT_ID(N'dbo.KhungGioDeXuat', N'U') IS NOT NULL DROP TABLE dbo.KhungGioDeXuat;
IF OBJECT_ID(N'dbo.YeuCauDayBu', N'U') IS NOT NULL DROP TABLE dbo.YeuCauDayBu;
IF OBJECT_ID(N'dbo.ThanhVienLop', N'U') IS NOT NULL DROP TABLE dbo.ThanhVienLop;
IF OBJECT_ID(N'dbo.LopMonHoc', N'U') IS NOT NULL DROP TABLE dbo.LopMonHoc;
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NOT NULL DROP TABLE dbo.NguoiDung;
GO

-- ============================================================================
-- 1. TẠO 7 BẢNG CHUẨN HÓA 3NF & RÀNG BUỘC TOÀN VẸN
-- ============================================================================

-- Bảng 1: NguoiDung (Admin, Giảng viên, Sinh viên)
CREATE TABLE dbo.NguoiDung (
    MaND        VARCHAR(20)   NOT NULL PRIMARY KEY, -- SV: 10 số dạng 0024xxxxxx; GV: GVxxx; Admin: ADxxx
    TenDangNhap VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau     VARCHAR(100)  NOT NULL, -- Lưu mã băm SHA-256 (64 ký tự hex viết thường)
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100)  NULL,
    VaiTro      VARCHAR(20)   NOT NULL CHECK (VaiTro IN ('Admin', 'GiangVien', 'SinhVien')),
    Avatar      NVARCHAR(MAX) NULL, -- Lưu tùy chỉnh avatar (preset:color|icon hoặc ảnh nén data URL)
    TrangThai   BIT           NOT NULL DEFAULT 1, -- 1: Đang hoạt động, 0: Đã khóa (tránh lỗi FK khi xóa)
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- Bảng 2: LopMonHoc (Đơn vị lớp học phần theo học kỳ; MaLopMH dạng <VIET_TAT><NAM2SO><HK><STT2SO>)
CREATE TABLE dbo.LopMonHoc (
    MaLopMH     VARCHAR(30)   NOT NULL PRIMARY KEY,
    TenMonHoc   NVARCHAR(150) NOT NULL,
    HocKy       INT           NOT NULL CHECK (HocKy IN (1, 2, 3)),
    NamHoc      VARCHAR(20)   NOT NULL,
    MaGiangVien VARCHAR(20)   NOT NULL,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_LopMonHoc_GiangVien FOREIGN KEY (MaGiangVien) REFERENCES dbo.NguoiDung(MaND)
);
GO

-- Bảng 3: ThanhVienLop (Quan hệ N-N giữa Sinh viên và Lớp môn học)
CREATE TABLE dbo.ThanhVienLop (
    MaLopMH      VARCHAR(30) NOT NULL,
    MaSinhVien   VARCHAR(20) NOT NULL,
    NguonThamGia VARCHAR(20) NOT NULL CHECK (NguonThamGia IN ('GV_Moi', 'SV_XinVao')),
    TrangThai    VARCHAR(20) NOT NULL CHECK (TrangThai IN ('ChoDuyet', 'DaThamGia', 'TuChoi')),
    NgayCapNhat  DATETIME    NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_ThanhVienLop PRIMARY KEY (MaLopMH, MaSinhVien),
    CONSTRAINT FK_ThanhVienLop_LopMH FOREIGN KEY (MaLopMH) REFERENCES dbo.LopMonHoc(MaLopMH),
    CONSTRAINT FK_ThanhVienLop_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES dbo.NguoiDung(MaND)
);
GO

-- Bảng 4: YeuCauDayBu (Mỗi yêu cầu gắn với duy nhất 1 Lớp môn học)
CREATE TABLE dbo.YeuCauDayBu (
    MaYeuCau     INT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaLopMH      VARCHAR(30)   NOT NULL,
    TieuDe       NVARCHAR(200) NOT NULL,
    LyDoNghi     NVARCHAR(500) NULL,
    PhongHoc     NVARCHAR(100) NULL, -- Do Admin điền khi duyệt
    TrangThai    VARCHAR(20)   NOT NULL DEFAULT 'ChoDuyet'
                 CHECK (TrangThai IN ('ChoDuyet', 'DangMo', 'TuChoi', 'DaChot', 'DaHuy')),
    LyDoTuChoi   NVARCHAR(500) NULL,
    MaNguoiDuyet VARCHAR(20)   NULL,
    NgayTao      DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayDuyet    DATETIME      NULL,
    NgayChot     DATETIME      NULL,
    CONSTRAINT FK_YeuCauDayBu_LopMH FOREIGN KEY (MaLopMH) REFERENCES dbo.LopMonHoc(MaLopMH),
    CONSTRAINT FK_YeuCauDayBu_NguoiDuyet FOREIGN KEY (MaNguoiDuyet) REFERENCES dbo.NguoiDung(MaND)
);
GO

-- Bảng 5: KhungGioDeXuat (Các khung giờ rảnh Giảng viên đề xuất cho 1 yêu cầu - 16 tiết/ngày)
CREATE TABLE dbo.KhungGioDeXuat (
    MaKhungGio     INT  IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaYeuCau       INT  NOT NULL,
    NgayHoc        DATE NOT NULL,
    TietBatDau     INT  NOT NULL,
    TietKetThuc    INT  NOT NULL,
    LaKhungGioChot BIT  NOT NULL DEFAULT 0,
    CONSTRAINT CK_KhungGio_Tiet CHECK (TietBatDau >= 1 AND TietKetThuc <= 16 AND TietBatDau <= TietKetThuc),
    CONSTRAINT UQ_KhungGio_YeuCau_Slot UNIQUE (MaYeuCau, NgayHoc, TietBatDau, TietKetThuc),
    CONSTRAINT FK_KhungGio_YeuCau FOREIGN KEY (MaYeuCau) REFERENCES dbo.YeuCauDayBu(MaYeuCau) ON DELETE CASCADE
);
GO

-- Đảm bảo mỗi Yêu cầu dạy bù chỉ có tối đa 1 khung giờ được chốt chính thức
CREATE UNIQUE INDEX UX_KhungGio_OneChot
ON dbo.KhungGioDeXuat(MaYeuCau)
WHERE LaKhungGioChot = 1;
GO

-- Bảng 6: BinhChon (PK kép chống 1 sinh viên bình chọn trùng 2 lần cùng khung giờ)
CREATE TABLE dbo.BinhChon (
    MaKhungGio   INT         NOT NULL,
    MaSinhVien   VARCHAR(20) NOT NULL,
    ThoiGianChon DATETIME    NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_BinhChon PRIMARY KEY (MaKhungGio, MaSinhVien),
    CONSTRAINT FK_BinhChon_KhungGio FOREIGN KEY (MaKhungGio) REFERENCES dbo.KhungGioDeXuat(MaKhungGio) ON DELETE CASCADE,
    CONSTRAINT FK_BinhChon_SinhVien FOREIGN KEY (MaSinhVien) REFERENCES dbo.NguoiDung(MaND)
);
GO

-- Bảng 7: ThongBao (Thông báo nội bộ tự động khi có yêu cầu mới, Admin duyệt/từ chối, GV chốt/hủy lịch)
CREATE TABLE dbo.ThongBao (
    MaThongBao  INT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaNguoiNhan VARCHAR(20)   NOT NULL,
    MaYeuCau    INT           NULL,
    NoiDung     NVARCHAR(500) NOT NULL,
    DaDoc       BIT           NOT NULL DEFAULT 0,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_ThongBao_NguoiNhan FOREIGN KEY (MaNguoiNhan) REFERENCES dbo.NguoiDung(MaND),
    CONSTRAINT FK_ThongBao_YeuCau FOREIGN KEY (MaYeuCau) REFERENCES dbo.YeuCauDayBu(MaYeuCau) ON DELETE SET NULL
);
GO

-- ============================================================================
-- 2. CHÈN DỮ LIỆU MẪU (1 ADMIN, 2 GIẢNG VIÊN, 6 SINH VIÊN, ĐỦ 5 TRẠNG THÁI)
-- Quy ước mã:
--   + Mã SV: 0024 + 41 (CNTT) + 0001..0006 (10 chữ số)
--   + Mã lớp môn học: <Viết tắt môn><2 số năm học><1 số học kỳ><2 số thứ tự lớp>
--   + 3 tài khoản demo nhanh (mật khẩu chung: 123456): admin, gv_khoa, sv01
-- SHA-256('123456') = 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
-- ============================================================================

INSERT INTO dbo.NguoiDung (MaND, TenDangNhap, MatKhau, HoTen, Email, VaiTro, TrangThai) VALUES
('AD001',      'admin',      '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Văn Quản',  'admin@dthu.edu.vn',       'Admin',     1),
('GV001',      'gv_khoa',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Minh Khoa',   'tmkhoa@dthu.edu.vn',      'GiangVien', 1),
('GV002',      'gv_tuan',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lê Quốc Tuấn',     'lqtuan@dthu.edu.vn',      'GiangVien', 1),
('0024410001', 'sv01',       '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phạm Hoàng An',    '0024410001@dthu.edu.vn',  'SinhVien',  1),
('0024410002', '0024410002', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Thị Bình',  '0024410002@dthu.edu.vn',  'SinhVien',  1),
('0024410003', '0024410003', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Võ Thành Công',    '0024410003@dthu.edu.vn',  'SinhVien',  1),
('0024410004', '0024410004', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Ngọc Dung',   '0024410004@dthu.edu.vn',  'SinhVien',  1),
('0024410005', '0024410005', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Huỳnh Gia Huy',    '0024410005@dthu.edu.vn',  'SinhVien',  1),
('0024410006', '0024410006', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Đặng Minh Khôi',   '0024410006@dthu.edu.vn',  'SinhVien',  1);
GO

-- 3 Lớp môn học (GV001 dạy 2 lớp để test chống trùng lịch dạy bù giữa nhiều lớp)
INSERT INTO dbo.LopMonHoc (MaLopMH, TenMonHoc, HocKy, NamHoc, MaGiangVien) VALUES
('LTW26101',  N'Lập trình Web ASPX',            1, '2026-2027', 'GV001'),
('PTTK26101', N'Phân tích Thiết kế Hệ thống',   1, '2026-2027', 'GV001'),
('CSDL26101', N'Hệ quản trị Cơ sở dữ liệu',     1, '2026-2027', 'GV002');
GO

-- Thành viên lớp môn học:
-- Lưu ý: 0024410005 đang ChoDuyet ở LTW26101 (để GV test duyệt)
--        0024410006 CHƯA có trong LTW26101 (để test mở URL bảng chọn -> Xin vào lớp hoặc GV mời)
INSERT INTO dbo.ThanhVienLop (MaLopMH, MaSinhVien, NguonThamGia, TrangThai) VALUES
('LTW26101',  '0024410001', 'GV_Moi',    'DaThamGia'),
('LTW26101',  '0024410002', 'GV_Moi',    'DaThamGia'),
('LTW26101',  '0024410003', 'SV_XinVao', 'DaThamGia'),
('LTW26101',  '0024410004', 'SV_XinVao', 'DaThamGia'),
('LTW26101',  '0024410005', 'SV_XinVao', 'ChoDuyet'),
('PTTK26101', '0024410001', 'GV_Moi',    'DaThamGia'),
('PTTK26101', '0024410002', 'GV_Moi',    'DaThamGia'),
('PTTK26101', '0024410005', 'GV_Moi',    'DaThamGia'),
('CSDL26101', '0024410003', 'GV_Moi',    'DaThamGia'),
('CSDL26101', '0024410004', 'GV_Moi',    'DaThamGia'),
('CSDL26101', '0024410006', 'SV_XinVao', 'DaThamGia');
GO

-- 5 Yêu cầu dạy bù phủ đủ 5 trạng thái: DangMo, ChoDuyet, DaChot, TuChoi, DaHuy
INSERT INTO dbo.YeuCauDayBu (MaLopMH, TieuDe, LyDoNghi, PhongHoc, TrangThai, LyDoTuChoi, MaNguoiDuyet, NgayTao, NgayDuyet, NgayChot) VALUES
-- MaYeuCau = 1: Đang mở bình chọn (0024410001-0004 bình chọn được; 0024410006 mở URL phải xin vào lớp)
('LTW26101',  N'Học bù buổi thực hành tuần 10',   N'Giảng viên đi công tác hội nghị khoa học', N'B1.204', 'DangMo',   NULL, 'AD001', '2026-12-06 08:30:00', '2026-12-06 10:00:00', NULL),

-- MaYeuCau = 2: Chờ Admin duyệt (dùng để TV2 test duyệt + điền phòng học)
('PTTK26101', N'Học bù chương Thiết kế CSDL',     N'Nghỉ đột xuất do việc cá nhân',           NULL,      'ChoDuyet', NULL, NULL,    '2026-12-07 09:00:00', NULL,                  NULL),

-- MaYeuCau = 3: Đã chốt lịch (dùng để TV3 test khóa bình chọn và xem lịch chính thức; Khung 7 không chốt được giải phóng)
('CSDL26101', N'Học bù chuyên đề Trigger & SP',   N'Nghỉ lễ chuyển buổi',                      N'C2.105', 'DaChot',   NULL, 'AD001', '2026-12-03 14:00:00', '2026-12-03 15:30:00', '2026-12-05 16:00:00'),

-- MaYeuCau = 4: Đã bị Admin từ chối (dùng cho trang Thống kê Admin & kiểm tra giải phóng lịch bận)
('PTTK26101', N'Học bù ôn tập giữa kỳ',           N'Bổ sung tiết bài tập',                     NULL,      'TuChoi',   N'Trùng lịch thi kết thúc học phần toàn khoa', 'AD001', '2026-12-01 09:00:00', '2026-12-01 11:00:00', NULL),

-- MaYeuCau = 5: Giảng viên đã hủy đợt (dùng cho lọc/thống kê trạng thái DaHuy & giải phóng lịch bận)
('LTW26101',  N'Học bù bổ sung buổi tối tuần 9',  N'Giảng viên bận họp hội đồng',             N'B1.202', 'DaHuy',    NULL, 'AD001', '2026-12-02 08:00:00', '2026-12-02 09:30:00', NULL);
GO

-- Khung giờ đề xuất cho 5 yêu cầu trên (phủ đủ 3 buổi: Sáng 1-6, Chiều 7-11, Tối 12-16)
-- Lưu ý: GV001 đang bận các khung giờ của MaYeuCau = 1 (DangMo) và 2 (ChoDuyet) -> test tô xám & chặn trùng!
--        Khung giờ của MaYeuCau = 4 (TuChoi), 5 (DaHuy) và Khung 7 (không chốt của MaYeuCau = 3) KHÔNG tính là bận.
INSERT INTO dbo.KhungGioDeXuat (MaYeuCau, NgayHoc, TietBatDau, TietKetThuc, LaKhungGioChot) VALUES
-- Yêu cầu 1 (LTW26101 - DangMo): MaKhungGio 1 (Sáng), 2 (Chiều), 3 (Tối 12-14)
(1, '2026-12-17', 1, 4, 0),
(1, '2026-12-18', 7, 10, 0),
(1, '2026-12-19', 12, 14, 0),

-- Yêu cầu 2 (PTTK26101 - ChoDuyet): MaKhungGio 4, 5
(2, '2026-12-20', 1, 4, 0),
(2, '2026-12-21', 7, 10, 0),

-- Yêu cầu 3 (CSDL26101 - DaChot): MaKhungGio 6 (đã chốt), 7 (không chốt -> được giải phóng)
(3, '2026-12-16', 1, 4, 1),
(3, '2026-12-16', 7, 10, 0),

-- Yêu cầu 4 (PTTK26101 - TuChoi): MaKhungGio 8
(4, '2026-12-15', 1, 4, 0),

-- Yêu cầu 5 (LTW26101 - DaHuy): MaKhungGio 9 (Tối 12-14 -> đã giải phóng)
(5, '2026-12-14', 12, 14, 0);
GO

-- Dữ liệu bình chọn mẫu:
-- Yêu cầu 1: Khung 2 (18/12) có 3 vote, Khung 1 (17/12) có 2 vote, Khung 3 (19/12) có 1 vote (0024410004 chưa vote để test)
INSERT INTO dbo.BinhChon (MaKhungGio, MaSinhVien) VALUES
(1, '0024410001'),
(1, '0024410002'),
(2, '0024410001'),
(2, '0024410002'),
(2, '0024410003'),
(3, '0024410003'),
-- Yêu cầu 3 (đã chốt ở Khung 6)
(6, '0024410003'),
(6, '0024410004'),
(6, '0024410006'),
(7, '0024410004');
GO

-- Thông báo mẫu cho Sinh viên đã tham gia lớp
INSERT INTO dbo.ThongBao (MaNguoiNhan, MaYeuCau, NoiDung, DaDoc) VALUES
('0024410001', 1, N'Lớp Lập trình Web ASPX (LTW26101) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 1),
('0024410002', 1, N'Lớp Lập trình Web ASPX (LTW26101) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 1),
('0024410003', 1, N'Lớp Lập trình Web ASPX (LTW26101) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 0),
('0024410004', 1, N'Lớp Lập trình Web ASPX (LTW26101) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 0),
('0024410003', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL26101) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0),
('0024410004', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL26101) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0),
('0024410006', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL26101) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0);
GO

-- Kiểm tra nhanh kết quả thống kê bình chọn của Yêu cầu #1
SELECT kg.MaKhungGio, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc, COUNT(bc.MaSinhVien) AS SoLuotChon
FROM dbo.KhungGioDeXuat kg
LEFT JOIN dbo.BinhChon bc ON kg.MaKhungGio = bc.MaKhungGio
WHERE kg.MaYeuCau = 1
GROUP BY kg.MaKhungGio, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc
ORDER BY SoLuotChon DESC, kg.NgayHoc ASC;
GO

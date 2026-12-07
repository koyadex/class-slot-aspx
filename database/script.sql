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
    MaND         VARCHAR(20)   NOT NULL PRIMARY KEY,
    TenDangNhap  VARCHAR(50)   NOT NULL UNIQUE,
    MatKhau      VARCHAR(100)  NOT NULL, -- Lưu mã băm SHA-256 (64 ký tự hex viết thường)
    HoTen        NVARCHAR(100) NOT NULL,
    Email        VARCHAR(100)  NULL,
    VaiTro       VARCHAR(20)   NOT NULL CHECK (VaiTro IN ('Admin', 'GiangVien', 'SinhVien')),
    LopHanhChinh NVARCHAR(20)  NULL, -- Chỉ dùng cho Sinh viên (hỗ trợ tiếng Việt, vd: ĐHCNTT22A)
    Avatar       NVARCHAR(MAX) NULL, -- Lưu cấu hình avatar (preset:color|icon hoặc data:image/... đã nén nhỏ)
    TrangThai    BIT           NOT NULL DEFAULT 1, -- 1: Đang hoạt động, 0: Đã khóa (tránh lỗi FK khi xóa)
    NgayTao      DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- Bảng 2: LopMonHoc (Đơn vị lớp học phần theo học kỳ)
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

-- Bảng 7: ThongBao (Thông báo nội bộ tự động khi Admin duyệt mở bảng hoặc GV chốt lịch)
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
-- Mật khẩu mẫu thống nhất: 123456
-- SHA-256('123456') = 8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92
-- ============================================================================

INSERT INTO dbo.NguoiDung (MaND, TenDangNhap, MatKhau, HoTen, Email, VaiTro, LopHanhChinh, TrangThai) VALUES
('AD01', 'admin',    '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Văn Quản',  'admin@dthu.edu.vn',   'Admin',     NULL,          1),
('GV01', 'gv_khoa',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Minh Khoa',   'tmkhoa@dthu.edu.vn',  'GiangVien', NULL,          1),
('GV02', 'gv_tuan',  '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lê Quốc Tuấn',     'lqtuan@dthu.edu.vn',  'GiangVien', NULL,          1),
('SV01', 'sv01',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phạm Hoàng An',    'sv01@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22A',  1),
('SV02', 'sv02',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Thị Bình',  'sv02@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22A',  1),
('SV03', 'sv03',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Võ Thành Công',    'sv03@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22A',  1),
('SV04', 'sv04',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Trần Ngọc Dung',   'sv04@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22B',  1),
('SV05', 'sv05',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Huỳnh Gia Huy',    'sv05@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22B',  1),
('SV06', 'sv06',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Đặng Minh Khôi',   'sv06@dthu.edu.vn',    'SinhVien',  N'ĐHCNTT22B',  1);
GO

-- 3 Lớp môn học (GV01 dạy 2 lớp để test chống trùng lịch dạy bù giữa nhiều lớp)
INSERT INTO dbo.LopMonHoc (MaLopMH, TenMonHoc, HocKy, NamHoc, MaGiangVien) VALUES
('LTWEB_HK1_26', N'Lập trình Web ASPX',            1, '2026-2027', 'GV01'),
('PTTK_HK1_26',  N'Phân tích Thiết kế Hệ thống',   1, '2026-2027', 'GV01'),
('CSDL_HK1_26',  N'Hệ quản trị Cơ sở dữ liệu',     1, '2026-2027', 'GV02');
GO

-- Thành viên lớp môn học:
-- Lưu ý: SV05 đang ChoDuyet ở LTWEB_HK1_26 (để GV test duyệt)
--        SV06 CHƯA có trong LTWEB_HK1_26 (để SV06 test mở URL bảng chọn -> Xin vào lớp)
INSERT INTO dbo.ThanhVienLop (MaLopMH, MaSinhVien, NguonThamGia, TrangThai) VALUES
('LTWEB_HK1_26', 'SV01', 'GV_Moi',    'DaThamGia'),
('LTWEB_HK1_26', 'SV02', 'GV_Moi',    'DaThamGia'),
('LTWEB_HK1_26', 'SV03', 'SV_XinVao', 'DaThamGia'),
('LTWEB_HK1_26', 'SV04', 'SV_XinVao', 'DaThamGia'),
('LTWEB_HK1_26', 'SV05', 'SV_XinVao', 'ChoDuyet'),
('PTTK_HK1_26',  'SV01', 'GV_Moi',    'DaThamGia'),
('PTTK_HK1_26',  'SV02', 'GV_Moi',    'DaThamGia'),
('PTTK_HK1_26',  'SV05', 'GV_Moi',    'DaThamGia'),
('CSDL_HK1_26',  'SV03', 'GV_Moi',    'DaThamGia'),
('CSDL_HK1_26',  'SV04', 'GV_Moi',    'DaThamGia'),
('CSDL_HK1_26',  'SV06', 'SV_XinVao', 'DaThamGia');
GO

-- 5 Yêu cầu dạy bù phủ đủ 5 trạng thái: DangMo, ChoDuyet, DaChot, TuChoi, DaHuy
INSERT INTO dbo.YeuCauDayBu (MaLopMH, TieuDe, LyDoNghi, PhongHoc, TrangThai, LyDoTuChoi, MaNguoiDuyet, NgayTao, NgayDuyet, NgayChot) VALUES
-- MaYeuCau = 1: Đang mở bình chọn (SV01-SV04 bình chọn được; SV06 mở URL phải xin vào lớp)
('LTWEB_HK1_26', N'Học bù buổi thực hành tuần 10', N'Giảng viên đi công tác hội nghị khoa học', N'B1.204', 'DangMo', NULL, 'AD01', '2026-12-06 08:30:00', '2026-12-06 10:00:00', NULL),

-- MaYeuCau = 2: Chờ Admin duyệt (dùng để TV2 test duyệt + điền phòng học)
('PTTK_HK1_26',  N'Học bù chương Thiết kế CSDL',   N'Nghỉ đột xuất do việc cá nhân',           NULL,      'ChoDuyet', NULL, NULL, '2026-12-07 09:00:00', NULL, NULL),

-- MaYeuCau = 3: Đã chốt lịch (dùng để TV3 test khóa bình chọn và xem lịch chính thức; Khung 7 không chốt được giải phóng)
('CSDL_HK1_26',  N'Học bù chuyên đề Trigger & SP', N'Nghỉ lễ chuyển buổi',                      N'C2.105', 'DaChot', NULL, 'AD01', '2026-12-03 14:00:00', '2026-12-03 15:30:00', '2026-12-05 16:00:00'),

-- MaYeuCau = 4: Đã bị Admin từ chối (dùng cho trang Thống kê Admin & kiểm tra giải phóng lịch bận)
('PTTK_HK1_26',  N'Học bù ôn tập giữa kỳ',         N'Bổ sung tiết bài tập',                     NULL,      'TuChoi', N'Trùng lịch thi kết thúc học phần toàn khoa', 'AD01', '2026-12-01 09:00:00', '2026-12-01 11:00:00', NULL),

-- MaYeuCau = 5: Giảng viên đã hủy đợt (dùng cho lọc/thống kê trạng thái DaHuy & giải phóng lịch bận)
('LTWEB_HK1_26', N'Học bù bổ sung buổi tối tuần 9', N'Giảng viên bận họp hội đồng',             N'B1.202', 'DaHuy', NULL, 'AD01', '2026-12-02 08:00:00', '2026-12-02 09:30:00', NULL);
GO

-- Khung giờ đề xuất cho 5 yêu cầu trên (phủ đủ 3 buổi: Sáng 1-6, Chiều 7-11, Tối 12-16)
-- Lưu ý: GV01 đang bận các khung giờ của MaYeuCau = 1 (DangMo) và 2 (ChoDuyet) -> test tô xám & chặn trùng!
--        Khung giờ của MaYeuCau = 4 (TuChoi), 5 (DaHuy) và Khung 7 (không chốt của MaYeuCau = 3) KHÔNG tính là bận.
INSERT INTO dbo.KhungGioDeXuat (MaYeuCau, NgayHoc, TietBatDau, TietKetThuc, LaKhungGioChot) VALUES
-- Yêu cầu 1 (LTWEB_HK1_26 - DangMo): MaKhungGio 1 (Sáng), 2 (Chiều), 3 (Tối 12-14)
(1, '2026-12-17', 1, 4, 0),
(1, '2026-12-18', 7, 10, 0),
(1, '2026-12-19', 12, 14, 0),

-- Yêu cầu 2 (PTTK_HK1_26 - ChoDuyet): MaKhungGio 4, 5
(2, '2026-12-20', 1, 4, 0),
(2, '2026-12-21', 7, 10, 0),

-- Yêu cầu 3 (CSDL_HK1_26 - DaChot): MaKhungGio 6 (đã chốt), 7 (không chốt -> được giải phóng)
(3, '2026-12-16', 1, 4, 1),
(3, '2026-12-16', 7, 10, 0),

-- Yêu cầu 4 (PTTK_HK1_26 - TuChoi): MaKhungGio 8
(4, '2026-12-15', 1, 4, 0),

-- Yêu cầu 5 (LTWEB_HK1_26 - DaHuy): MaKhungGio 9 (Tối 12-14 -> đã giải phóng)
(5, '2026-12-14', 12, 14, 0);
GO

-- Dữ liệu bình chọn mẫu:
-- Yêu cầu 1: Khung 2 (18/12) có 3 vote, Khung 1 (17/12) có 2 vote, Khung 3 (19/12) có 1 vote (SV04 chưa vote để test)
INSERT INTO dbo.BinhChon (MaKhungGio, MaSinhVien) VALUES
(1, 'SV01'),
(1, 'SV02'),
(2, 'SV01'),
(2, 'SV02'),
(2, 'SV03'),
(3, 'SV03'),
-- Yêu cầu 3 (đã chốt ở Khung 6)
(6, 'SV03'),
(6, 'SV04'),
(6, 'SV06'),
(7, 'SV04');
GO

-- Thông báo mẫu cho Sinh viên đã tham gia lớp
INSERT INTO dbo.ThongBao (MaNguoiNhan, MaYeuCau, NoiDung, DaDoc) VALUES
('SV01', 1, N'Lớp Lập trình Web ASPX (LTWEB_HK1_26) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 1),
('SV02', 1, N'Lớp Lập trình Web ASPX (LTWEB_HK1_26) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 1),
('SV03', 1, N'Lớp Lập trình Web ASPX (LTWEB_HK1_26) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 0),
('SV04', 1, N'Lớp Lập trình Web ASPX (LTWEB_HK1_26) vừa mở bảng chọn lịch học bù. Phòng dự kiến: B1.204.', 0),
('SV03', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL_HK1_26) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0),
('SV04', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL_HK1_26) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0),
('SV06', 3, N'Lớp Hệ quản trị Cơ sở dữ liệu (CSDL_HK1_26) đã chốt lịch học bù: ngày 16/12/2026, tiết 1-4, phòng C2.105.', 0);
GO

-- Kiểm tra nhanh kết quả thống kê bình chọn của Yêu cầu #1
SELECT kg.MaKhungGio, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc, COUNT(bc.MaSinhVien) AS SoLuotChon
FROM dbo.KhungGioDeXuat kg
LEFT JOIN dbo.BinhChon bc ON kg.MaKhungGio = bc.MaKhungGio
WHERE kg.MaYeuCau = 1
GROUP BY kg.MaKhungGio, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc
ORDER BY SoLuotChon DESC, kg.NgayHoc ASC;
GO
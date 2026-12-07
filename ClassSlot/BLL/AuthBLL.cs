using System;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    public class UserSessionInfo
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string AdminClass { get; set; }
    }

    public class DashboardMetrics
    {
        public int Card1Count { get; set; }
        public string Card1Title { get; set; }
        public int Card2Count { get; set; }
        public string Card2Title { get; set; }
        public int Card3Count { get; set; }
        public string Card3Title { get; set; }
        public DataTable RecentItems { get; set; }
    }

    // Xử lý đăng nhập và số liệu tổng quan Dashboard theo 3 vai trò
    public static class AuthBLL
    {
        public static bool Login(string username, string password, out UserSessionInfo user, out string errorMessage)
        {
            user = null;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return false;
            }

            string sql = @"
                SELECT MaND, TenDangNhap, MatKhau, HoTen, Email, VaiTro, LopHanhChinh, TrangThai
                FROM dbo.NguoiDung
                WHERE TenDangNhap = @TenDangNhap;";

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@TenDangNhap", username.Trim()));
            if (dt.Rows.Count == 0)
            {
                errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return false;
            }

            DataRow row = dt.Rows[0];
            bool isActive = Convert.ToBoolean(row["TrangThai"]);
            if (!isActive)
            {
                errorMessage = "Tài khoản này đã bị khóa. Vui lòng liên hệ quản trị viên.";
                return false;
            }

            string storedHash = Convert.ToString(row["MatKhau"]);
            if (!PasswordHelper.VerifyPassword(password, storedHash))
            {
                errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return false;
            }

            user = new UserSessionInfo
            {
                UserId = Convert.ToString(row["MaND"]),
                Username = Convert.ToString(row["TenDangNhap"]),
                FullName = Convert.ToString(row["HoTen"]),
                Email = Convert.ToString(row["Email"]),
                Role = Convert.ToString(row["VaiTro"]),
                AdminClass = Convert.ToString(row["LopHanhChinh"])
            };
            return true;
        }

        public static DashboardMetrics GetDashboardMetrics(string userId, string role)
        {
            var metrics = new DashboardMetrics();

            if (role == "Admin")
            {
                metrics.Card1Title = "Yêu cầu chờ duyệt";
                metrics.Card1Count = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.YeuCauDayBu WHERE TrangThai = 'ChoDuyet';"));

                metrics.Card2Title = "Bảng chọn đang mở";
                metrics.Card2Count = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.YeuCauDayBu WHERE TrangThai = 'DangMo';"));

                metrics.Card3Title = "Đợt đã chốt lịch";
                metrics.Card3Count = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.YeuCauDayBu WHERE TrangThai = 'DaChot';"));

                metrics.RecentItems = DbHelper.ExecuteQuery(@"
                    SELECT TOP 8 yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, nd.HoTen AS TenGiangVien,
                           yc.TieuDe, yc.PhongHoc, yc.TrangThai, yc.NgayTao
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                    INNER JOIN dbo.NguoiDung nd ON lmh.MaGiangVien = nd.MaND
                    ORDER BY CASE WHEN yc.TrangThai = 'ChoDuyet' THEN 0 ELSE 1 END, yc.NgayTao DESC;");
            }
            else if (role == "GiangVien")
            {
                metrics.Card1Title = "Lớp môn học phụ trách";
                metrics.Card1Count = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.LopMonHoc WHERE MaGiangVien = @MaGV;",
                    DbHelper.Param("@MaGV", userId)));

                metrics.Card2Title = "Yêu cầu SV xin vào lớp";
                metrics.Card2Count = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                    SELECT COUNT(*)
                    FROM dbo.ThanhVienLop tv
                    INNER JOIN dbo.LopMonHoc lmh ON tv.MaLopMH = lmh.MaLopMH
                    WHERE lmh.MaGiangVien = @MaGV AND tv.TrangThai = 'ChoDuyet';",
                    DbHelper.Param("@MaGV", userId)));

                metrics.Card3Title = "Bảng chọn đang mở";
                metrics.Card3Count = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                    SELECT COUNT(*)
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                    WHERE lmh.MaGiangVien = @MaGV AND yc.TrangThai = 'DangMo';",
                    DbHelper.Param("@MaGV", userId)));

                metrics.RecentItems = DbHelper.ExecuteQuery(@"
                    SELECT TOP 8 yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, yc.TieuDe,
                           yc.PhongHoc, yc.TrangThai, yc.NgayTao
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                    WHERE lmh.MaGiangVien = @MaGV
                    ORDER BY yc.NgayTao DESC;",
                    DbHelper.Param("@MaGV", userId));
            }
            else
            {
                metrics.Card1Title = "Lớp môn học đã tham gia";
                metrics.Card1Count = Convert.ToInt32(DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.ThanhVienLop WHERE MaSinhVien = @MaSV AND TrangThai = 'DaThamGia';",
                    DbHelper.Param("@MaSV", userId)));

                metrics.Card2Title = "Bảng chọn đang mở";
                metrics.Card2Count = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                    SELECT COUNT(*)
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.ThanhVienLop tv ON yc.MaLopMH = tv.MaLopMH
                    WHERE tv.MaSinhVien = @MaSV AND tv.TrangThai = 'DaThamGia' AND yc.TrangThai = 'DangMo';",
                    DbHelper.Param("@MaSV", userId)));

                metrics.Card3Title = "Lịch học bù đã chốt";
                metrics.Card3Count = Convert.ToInt32(DbHelper.ExecuteScalar(@"
                    SELECT COUNT(*)
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.ThanhVienLop tv ON yc.MaLopMH = tv.MaLopMH
                    WHERE tv.MaSinhVien = @MaSV AND tv.TrangThai = 'DaThamGia' AND yc.TrangThai = 'DaChot';",
                    DbHelper.Param("@MaSV", userId)));

                metrics.RecentItems = DbHelper.ExecuteQuery(@"
                    SELECT TOP 8 yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, yc.TieuDe,
                           yc.PhongHoc, yc.TrangThai, yc.NgayTao
                    FROM dbo.YeuCauDayBu yc
                    INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                    INNER JOIN dbo.ThanhVienLop tv ON yc.MaLopMH = tv.MaLopMH
                    WHERE tv.MaSinhVien = @MaSV
                      AND tv.TrangThai = 'DaThamGia'
                      AND yc.TrangThai IN ('DangMo', 'DaChot', 'DaHuy')
                    ORDER BY CASE WHEN yc.TrangThai = 'DangMo' THEN 0 WHEN yc.TrangThai = 'DaChot' THEN 1 ELSE 2 END, yc.NgayTao DESC;",
                    DbHelper.Param("@MaSV", userId));
            }

            return metrics;
        }
    }
}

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
        public string Avatar { get; set; }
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
                SELECT MaND, TenDangNhap, MatKhau, HoTen, Email, VaiTro, TrangThai, Avatar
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
                Avatar = row["Avatar"] == DBNull.Value ? string.Empty : Convert.ToString(row["Avatar"])
            };
            return true;
        }

        // Cho phép người dùng tự đổi mật khẩu sau khi xác thực mật khẩu hiện tại (SHA-256)
        public static bool ChangePassword(string userId, string currentPassword, string newPassword, string confirmPassword, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(userId))
            {
                errorMessage = "Phiên đăng nhập không hợp lệ.";
                return false;
            }
            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                errorMessage = "Vui lòng nhập đầy đủ mật khẩu hiện tại, mật khẩu mới và xác nhận mật khẩu.";
                return false;
            }
            if (newPassword.Length < 6)
            {
                errorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return false;
            }
            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                errorMessage = "Xác nhận mật khẩu mới không khớp.";
                return false;
            }
            if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
            {
                errorMessage = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return false;
            }

            object storedHashObj = DbHelper.ExecuteScalar(
                "SELECT MatKhau FROM dbo.NguoiDung WHERE MaND = @MaND AND TrangThai = 1;",
                DbHelper.Param("@MaND", userId));

            if (storedHashObj == null || storedHashObj == DBNull.Value)
            {
                errorMessage = "Không tìm thấy tài khoản hoặc tài khoản đang bị khóa.";
                return false;
            }

            if (!PasswordHelper.VerifyPassword(currentPassword, Convert.ToString(storedHashObj)))
            {
                errorMessage = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            string newHash = PasswordHelper.HashPassword(newPassword);
            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.NguoiDung SET MatKhau = @MatKhau WHERE MaND = @MaND;",
                DbHelper.Param("@MatKhau", newHash),
                DbHelper.Param("@MaND", userId));

            return true;
        }

        // Lưu tùy chỉnh avatar (preset màu/biểu tượng hoặc ảnh đã nén dạng data URL <= 65KB)
        public static bool UpdateAvatar(string userId, string avatarValue, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(userId))
            {
                errorMessage = "Phiên đăng nhập không hợp lệ.";
                return false;
            }

            avatarValue = (avatarValue ?? string.Empty).Trim();
            if (avatarValue.Length > 65000)
            {
                errorMessage = "Dung lượng ảnh đại diện sau khi nén vẫn vượt quá giới hạn cho phép.";
                return false;
            }

            if (!string.IsNullOrEmpty(avatarValue))
            {
                bool validPreset = avatarValue.StartsWith("preset:", StringComparison.Ordinal);
                bool validDataUrl = avatarValue.StartsWith("data:image/jpeg;base64,", StringComparison.Ordinal)
                    || avatarValue.StartsWith("data:image/png;base64,", StringComparison.Ordinal)
                    || avatarValue.StartsWith("data:image/webp;base64,", StringComparison.Ordinal);

                if (!validPreset && !validDataUrl)
                {
                    errorMessage = "Định dạng ảnh đại diện không hợp lệ.";
                    return false;
                }
            }

            // Đảm bảo tương thích nếu CSDL local chưa chạy lại script mới nhất
            DbHelper.ExecuteNonQuery(@"
                IF COL_LENGTH('dbo.NguoiDung', 'Avatar') IS NULL
                    ALTER TABLE dbo.NguoiDung ADD Avatar NVARCHAR(MAX) NULL;
                UPDATE dbo.NguoiDung SET Avatar = @Avatar WHERE MaND = @MaND;",
                DbHelper.Param("@Avatar", string.IsNullOrEmpty(avatarValue) ? null : avatarValue),
                DbHelper.Param("@MaND", userId));

            return true;
        }

        public static string GetAvatar(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return string.Empty;
            object val = DbHelper.ExecuteScalar(@"
                IF COL_LENGTH('dbo.NguoiDung', 'Avatar') IS NOT NULL
                    SELECT Avatar FROM dbo.NguoiDung WHERE MaND = @MaND
                ELSE
                    SELECT NULL;",
                DbHelper.Param("@MaND", userId));
            return val == null || val == DBNull.Value ? string.Empty : Convert.ToString(val);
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

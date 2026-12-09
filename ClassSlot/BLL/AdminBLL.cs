using System;
using System.Data;
using System.Data.SqlClient;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    public static class AdminBLL
    {
        public static DataTable GetUsers(string roleFilter, string keyword)
        {
            const string sql = @"
                SELECT MaND, TenDangNhap, HoTen, Email, VaiTro, TrangThai, NgayTao
                FROM dbo.NguoiDung
                WHERE (@VaiTro = '' OR VaiTro = @VaiTro)
                  AND (@Keyword = '' OR MaND LIKE @LikeKeyword OR TenDangNhap LIKE @LikeKeyword OR HoTen LIKE @LikeKeyword OR ISNULL(Email, '') LIKE @LikeKeyword)
                ORDER BY CASE VaiTro WHEN 'Admin' THEN 1 WHEN 'GiangVien' THEN 2 ELSE 3 END, MaND ASC;";

            string role = (roleFilter ?? string.Empty).Trim();
            string kw = (keyword ?? string.Empty).Trim();

            return DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@VaiTro", role),
                DbHelper.Param("@Keyword", kw),
                DbHelper.Param("@LikeKeyword", "%" + kw + "%"));
        }

        public static DataRow GetUserById(string userId)
        {
            const string sql = @"
                SELECT MaND, TenDangNhap, HoTen, Email, VaiTro, TrangThai, NgayTao
                FROM dbo.NguoiDung
                WHERE MaND = @MaND;";

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaND", userId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool CreateUser(string userId, string username, string password, string fullName, string email, string role, out string errorMessage)
        {
            errorMessage = string.Empty;
            userId = (userId ?? string.Empty).Trim();
            username = (username ?? string.Empty).Trim();
            fullName = (fullName ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();
            role = (role ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(userId) || userId.Length > 20)
            {
                errorMessage = "Mã người dùng không được để trống và tối đa 20 ký tự.";
                return false;
            }
            if (string.IsNullOrEmpty(username) || username.Length > 50)
            {
                errorMessage = "Tên đăng nhập không được để trống và tối đa 50 ký tự.";
                return false;
            }
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự.";
                return false;
            }
            if (string.IsNullOrEmpty(fullName) || fullName.Length > 100)
            {
                errorMessage = "Họ tên không được để trống và tối đa 100 ký tự.";
                return false;
            }
            if (!IsValidRole(role))
            {
                errorMessage = "Vai trò không hợp lệ.";
                return false;
            }

            int idExists = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE MaND = @MaND;",
                DbHelper.Param("@MaND", userId)));
            if (idExists > 0)
            {
                errorMessage = string.Format("Mã người dùng '{0}' đã tồn tại.", userId);
                return false;
            }

            int usernameExists = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE TenDangNhap = @TenDangNhap;",
                DbHelper.Param("@TenDangNhap", username)));
            if (usernameExists > 0)
            {
                errorMessage = string.Format("Tên đăng nhập '{0}' đã tồn tại.", username);
                return false;
            }

            const string sql = @"
                INSERT INTO dbo.NguoiDung (MaND, TenDangNhap, MatKhau, HoTen, Email, VaiTro, TrangThai)
                VALUES (@MaND, @TenDangNhap, @MatKhau, @HoTen, @Email, @VaiTro, 1);";

            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@MaND", userId),
                DbHelper.Param("@TenDangNhap", username),
                DbHelper.Param("@MatKhau", PasswordHelper.HashPassword(password)),
                DbHelper.Param("@HoTen", fullName),
                DbHelper.Param("@Email", string.IsNullOrEmpty(email) ? null : email),
                DbHelper.Param("@VaiTro", role));

            return true;
        }

        public static bool UpdateUser(string userId, string username, string fullName, string email, string role, string currentAdminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            userId = (userId ?? string.Empty).Trim();
            username = (username ?? string.Empty).Trim();
            fullName = (fullName ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();
            role = (role ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(userId))
            {
                errorMessage = "Không xác định được mã người dùng cần cập nhật.";
                return false;
            }
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(role, "Admin", StringComparison.Ordinal))
            {
                errorMessage = "Không thể tự thay đổi vai trò của tài khoản Admin đang đăng nhập.";
                return false;
            }
            if (string.IsNullOrEmpty(username) || username.Length > 50)
            {
                errorMessage = "Tên đăng nhập không được để trống và tối đa 50 ký tự.";
                return false;
            }
            if (string.IsNullOrEmpty(fullName) || fullName.Length > 100)
            {
                errorMessage = "Họ tên không được để trống và tối đa 100 ký tự.";
                return false;
            }
            if (!IsValidRole(role))
            {
                errorMessage = "Vai trò không hợp lệ.";
                return false;
            }

            int usernameExists = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.NguoiDung WHERE TenDangNhap = @TenDangNhap AND MaND <> @MaND;",
                DbHelper.Param("@TenDangNhap", username),
                DbHelper.Param("@MaND", userId)));
            if (usernameExists > 0)
            {
                errorMessage = string.Format("Tên đăng nhập '{0}' đã được tài khoản khác sử dụng.", username);
                return false;
            }

            const string sql = @"
                UPDATE dbo.NguoiDung
                SET TenDangNhap = @TenDangNhap,
                    HoTen = @HoTen,
                    Email = @Email,
                    VaiTro = @VaiTro
                WHERE MaND = @MaND;";

            int affected = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@TenDangNhap", username),
                DbHelper.Param("@HoTen", fullName),
                DbHelper.Param("@Email", string.IsNullOrEmpty(email) ? null : email),
                DbHelper.Param("@VaiTro", role),
                DbHelper.Param("@MaND", userId));

            if (affected == 0)
            {
                errorMessage = "Không tìm thấy người dùng cần cập nhật.";
                return false;
            }

            return true;
        }

        public static bool ToggleUserStatus(string userId, string currentAdminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }

            const string sql = @"
                UPDATE dbo.NguoiDung
                SET TrangThai = CASE WHEN TrangThai = 1 THEN 0 ELSE 1 END
                WHERE MaND = @MaND;";

            int affected = DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaND", userId));
            if (affected == 0)
            {
                errorMessage = "Không tìm thấy tài khoản.";
                return false;
            }

            return true;
        }

        public static bool ResetPassword(string userId, string newPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrEmpty(userId))
            {
                errorMessage = "Không xác định được tài khoản.";
                return false;
            }
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            {
                errorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return false;
            }

            const string sql = "UPDATE dbo.NguoiDung SET MatKhau = @MatKhau WHERE MaND = @MaND;";
            int affected = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@MatKhau", PasswordHelper.HashPassword(newPassword)),
                DbHelper.Param("@MaND", userId));

            if (affected == 0)
            {
                errorMessage = "Không tìm thấy tài khoản.";
                return false;
            }

            return true;
        }

        public static bool DeleteUserSafe(string userId, string currentAdminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Không thể xóa tài khoản đang đăng nhập.";
                return false;
            }

            const string checkSql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.LopMonHoc WHERE MaGiangVien = @MaND) +
                    (SELECT COUNT(*) FROM dbo.ThanhVienLop WHERE MaSinhVien = @MaND) +
                    (SELECT COUNT(*) FROM dbo.YeuCauDayBu WHERE MaNguoiDuyet = @MaND) +
                    (SELECT COUNT(*) FROM dbo.BinhChon WHERE MaSinhVien = @MaND) +
                    (SELECT COUNT(*) FROM dbo.ThongBao WHERE MaNguoiNhan = @MaND);";

            int refCount = Convert.ToInt32(DbHelper.ExecuteScalar(checkSql, DbHelper.Param("@MaND", userId)));
            if (refCount > 0)
            {
                errorMessage = "Tài khoản đã phát sinh dữ liệu liên quan trong hệ thống. Vui lòng dùng chức năng Khóa tài khoản thay cho xóa.";
                return false;
            }

            int affected = DbHelper.ExecuteNonQuery(
                "DELETE FROM dbo.NguoiDung WHERE MaND = @MaND;",
                DbHelper.Param("@MaND", userId));

            if (affected == 0)
            {
                errorMessage = "Không tìm thấy tài khoản cần xóa.";
                return false;
            }

            return true;
        }

        public static DataTable GetRequestsByStatus(string statusFilter)
        {
            const string sql = @"
                SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, lmh.HocKy, lmh.NamHoc,
                       lmh.MaGiangVien, gv.HoTen AS TenGiangVien,
                       yc.TieuDe, yc.LyDoNghi, yc.PhongHoc, yc.TrangThai, yc.LyDoTuChoi,
                       yc.MaNguoiDuyet, nd.HoTen AS TenNguoiDuyet,
                       yc.NgayTao, yc.NgayDuyet, yc.NgayChot,
                       (SELECT COUNT(*) FROM dbo.KhungGioDeXuat kg WHERE kg.MaYeuCau = yc.MaYeuCau) AS SoKhungGio
                FROM dbo.YeuCauDayBu yc
                INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                INNER JOIN dbo.NguoiDung gv ON lmh.MaGiangVien = gv.MaND
                LEFT JOIN dbo.NguoiDung nd ON yc.MaNguoiDuyet = nd.MaND
                WHERE (@TrangThai = '' OR yc.TrangThai = @TrangThai)
                ORDER BY CASE yc.TrangThai WHEN 'ChoDuyet' THEN 1 WHEN 'DangMo' THEN 2 WHEN 'DaChot' THEN 3 WHEN 'TuChoi' THEN 4 ELSE 5 END,
                         yc.NgayTao DESC;";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@TrangThai", (statusFilter ?? string.Empty).Trim()));
        }

        public static DataRow GetRequestDetail(int requestId)
        {
            const string sql = @"
                SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, lmh.HocKy, lmh.NamHoc,
                       lmh.MaGiangVien, gv.HoTen AS TenGiangVien,
                       yc.TieuDe, yc.LyDoNghi, yc.PhongHoc, yc.TrangThai, yc.LyDoTuChoi,
                       yc.MaNguoiDuyet, nd.HoTen AS TenNguoiDuyet,
                       yc.NgayTao, yc.NgayDuyet, yc.NgayChot
                FROM dbo.YeuCauDayBu yc
                INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                INNER JOIN dbo.NguoiDung gv ON lmh.MaGiangVien = gv.MaND
                LEFT JOIN dbo.NguoiDung nd ON yc.MaNguoiDuyet = nd.MaND
                WHERE yc.MaYeuCau = @MaYeuCau;";

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaYeuCau", requestId));
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static DataTable GetRequestSlots(int requestId)
        {
            const string sql = @"
                SELECT MaKhungGio, MaYeuCau, NgayHoc, TietBatDau, TietKetThuc, LaKhungGioChot
                FROM dbo.KhungGioDeXuat
                WHERE MaYeuCau = @MaYeuCau
                ORDER BY NgayHoc ASC, TietBatDau ASC;";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaYeuCau", requestId));
        }

        public static bool ApproveRequestWithRoom(int requestId, string room, string adminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            room = (room ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(room) || room.Length > 100)
            {
                errorMessage = "Vui lòng nhập phòng học hợp lệ (tối đa 100 ký tự).";
                return false;
            }

            DataRow req = GetRequestDetail(requestId);
            if (req == null)
            {
                errorMessage = "Không tìm thấy yêu cầu dạy bù.";
                return false;
            }
            if (!string.Equals(Convert.ToString(req["TrangThai"]), "ChoDuyet", StringComparison.Ordinal))
            {
                errorMessage = "Chỉ có thể duyệt các yêu cầu đang ở trạng thái Chờ duyệt.";
                return false;
            }

            string classId = Convert.ToString(req["MaLopMH"]);
            string subjectName = Convert.ToString(req["TenMonHoc"]);
            string lecturerId = Convert.ToString(req["MaGiangVien"]);

            bool updated = false;
            DbHelper.ExecuteInTransaction(delegate(SqlConnection conn, SqlTransaction tx)
            {
                const string updateSql = @"
                    UPDATE dbo.YeuCauDayBu
                    SET TrangThai = 'DangMo',
                        PhongHoc = @PhongHoc,
                        LyDoTuChoi = NULL,
                        MaNguoiDuyet = @MaNguoiDuyet,
                        NgayDuyet = GETDATE()
                    WHERE MaYeuCau = @MaYeuCau AND TrangThai = 'ChoDuyet';";

                int rows = DbHelper.ExecuteNonQuery(
                    conn, tx, updateSql,
                    DbHelper.Param("@PhongHoc", room),
                    DbHelper.Param("@MaNguoiDuyet", adminId),
                    DbHelper.Param("@MaYeuCau", requestId));

                if (rows == 0)
                {
                    return;
                }

                updated = true;

                string lecturerMsg = string.Format(
                    "Yêu cầu dạy bù lớp {0} ({1}) đã được duyệt. Phòng học: {2}. Bảng bình chọn đang mở.",
                    subjectName, classId, room);
                NotificationBLL.CreateNotification(conn, tx, lecturerId, requestId, lecturerMsg);

                string studentMsg = string.Format(
                    "Lớp {0} ({1}) vừa mở bảng chọn lịch học bù. Phòng dự kiến: {2}.",
                    subjectName, classId, room);
                NotificationBLL.NotifyEnrolledStudents(conn, tx, classId, requestId, studentMsg);
            });

            if (!updated)
            {
                errorMessage = "Yêu cầu đã được xử lý trước đó.";
                return false;
            }

            return true;
        }

        public static bool RejectRequest(int requestId, string reason, string adminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            reason = (reason ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(reason) || reason.Length > 500)
            {
                errorMessage = "Vui lòng nhập lý do từ chối (tối đa 500 ký tự).";
                return false;
            }

            DataRow req = GetRequestDetail(requestId);
            if (req == null)
            {
                errorMessage = "Không tìm thấy yêu cầu dạy bù.";
                return false;
            }
            if (!string.Equals(Convert.ToString(req["TrangThai"]), "ChoDuyet", StringComparison.Ordinal))
            {
                errorMessage = "Chỉ có thể từ chối các yêu cầu đang ở trạng thái Chờ duyệt.";
                return false;
            }

            string classId = Convert.ToString(req["MaLopMH"]);
            string subjectName = Convert.ToString(req["TenMonHoc"]);
            string lecturerId = Convert.ToString(req["MaGiangVien"]);

            bool updated = false;
            DbHelper.ExecuteInTransaction(delegate(SqlConnection conn, SqlTransaction tx)
            {
                const string updateSql = @"
                    UPDATE dbo.YeuCauDayBu
                    SET TrangThai = 'TuChoi',
                        LyDoTuChoi = @LyDoTuChoi,
                        MaNguoiDuyet = @MaNguoiDuyet,
                        NgayDuyet = GETDATE()
                    WHERE MaYeuCau = @MaYeuCau AND TrangThai = 'ChoDuyet';";

                int rows = DbHelper.ExecuteNonQuery(
                    conn, tx, updateSql,
                    DbHelper.Param("@LyDoTuChoi", reason),
                    DbHelper.Param("@MaNguoiDuyet", adminId),
                    DbHelper.Param("@MaYeuCau", requestId));

                if (rows == 0)
                {
                    return;
                }

                updated = true;

                string lecturerMsg = string.Format(
                    "Yêu cầu dạy bù lớp {0} ({1}) bị từ chối. Lý do: {2}",
                    subjectName, classId, reason);
                NotificationBLL.CreateNotification(conn, tx, lecturerId, requestId, lecturerMsg);
            });

            if (!updated)
            {
                errorMessage = "Yêu cầu đã được xử lý trước đó.";
                return false;
            }

            return true;
        }

        public static DataTable GetAcademicYears()
        {
            const string sql = "SELECT DISTINCT NamHoc FROM dbo.LopMonHoc ORDER BY NamHoc DESC;";
            return DbHelper.ExecuteQuery(sql);
        }

        public static DataRow GetStatusSummary(int? semester, string academicYear)
        {
            const string sql = @"
                SELECT
                    COUNT(yc.MaYeuCau) AS TongDot,
                    SUM(CASE WHEN yc.TrangThai = 'ChoDuyet' THEN 1 ELSE 0 END) AS SoChoDuyet,
                    SUM(CASE WHEN yc.TrangThai = 'DangMo' THEN 1 ELSE 0 END) AS SoDangMo,
                    SUM(CASE WHEN yc.TrangThai = 'DaChot' THEN 1 ELSE 0 END) AS SoDaChot,
                    SUM(CASE WHEN yc.TrangThai = 'TuChoi' THEN 1 ELSE 0 END) AS SoTuChoi,
                    SUM(CASE WHEN yc.TrangThai = 'DaHuy' THEN 1 ELSE 0 END) AS SoDaHuy
                FROM dbo.YeuCauDayBu yc
                INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                WHERE (@HocKy IS NULL OR lmh.HocKy = @HocKy)
                  AND (@NamHoc = '' OR lmh.NamHoc = @NamHoc);";

            DataTable dt = DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@HocKy", semester.HasValue ? (object)semester.Value : null),
                DbHelper.Param("@NamHoc", (academicYear ?? string.Empty).Trim()));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static DataTable GetStatsByLecturer(int? semester, string academicYear)
        {
            const string sql = @"
                SELECT nd.MaND AS MaGiangVien,
                       nd.HoTen AS TenGiangVien,
                       COUNT(DISTINCT lmh.MaLopMH) AS SoLopPhuTrach,
                       COUNT(yc.MaYeuCau) AS TongDot,
                       SUM(CASE WHEN yc.TrangThai = 'ChoDuyet' THEN 1 ELSE 0 END) AS SoChoDuyet,
                       SUM(CASE WHEN yc.TrangThai = 'DangMo' THEN 1 ELSE 0 END) AS SoDangMo,
                       SUM(CASE WHEN yc.TrangThai = 'DaChot' THEN 1 ELSE 0 END) AS SoDaChot,
                       SUM(CASE WHEN yc.TrangThai = 'TuChoi' THEN 1 ELSE 0 END) AS SoTuChoi,
                       SUM(CASE WHEN yc.TrangThai = 'DaHuy' THEN 1 ELSE 0 END) AS SoDaHuy
                FROM dbo.NguoiDung nd
                LEFT JOIN dbo.LopMonHoc lmh ON nd.MaND = lmh.MaGiangVien
                    AND (@HocKy IS NULL OR lmh.HocKy = @HocKy)
                    AND (@NamHoc = '' OR lmh.NamHoc = @NamHoc)
                LEFT JOIN dbo.YeuCauDayBu yc ON lmh.MaLopMH = yc.MaLopMH
                WHERE nd.VaiTro = 'GiangVien'
                GROUP BY nd.MaND, nd.HoTen
                ORDER BY TongDot DESC, nd.MaND ASC;";

            return DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@HocKy", semester.HasValue ? (object)semester.Value : null),
                DbHelper.Param("@NamHoc", (academicYear ?? string.Empty).Trim()));
        }

        public static DataTable GetStatsBySemester(int? semester, string academicYear)
        {
            const string sql = @"
                SELECT lmh.NamHoc,
                       lmh.HocKy,
                       COUNT(DISTINCT lmh.MaLopMH) AS SoLopMonHoc,
                       COUNT(yc.MaYeuCau) AS TongDot,
                       SUM(CASE WHEN yc.TrangThai = 'ChoDuyet' THEN 1 ELSE 0 END) AS SoChoDuyet,
                       SUM(CASE WHEN yc.TrangThai = 'DangMo' THEN 1 ELSE 0 END) AS SoDangMo,
                       SUM(CASE WHEN yc.TrangThai = 'DaChot' THEN 1 ELSE 0 END) AS SoDaChot,
                       SUM(CASE WHEN yc.TrangThai = 'TuChoi' THEN 1 ELSE 0 END) AS SoTuChoi,
                       SUM(CASE WHEN yc.TrangThai = 'DaHuy' THEN 1 ELSE 0 END) AS SoDaHuy
                FROM dbo.LopMonHoc lmh
                LEFT JOIN dbo.YeuCauDayBu yc ON lmh.MaLopMH = yc.MaLopMH
                WHERE (@HocKy IS NULL OR lmh.HocKy = @HocKy)
                  AND (@NamHoc = '' OR lmh.NamHoc = @NamHoc)
                GROUP BY lmh.NamHoc, lmh.HocKy
                ORDER BY lmh.NamHoc DESC, lmh.HocKy DESC;";

            return DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@HocKy", semester.HasValue ? (object)semester.Value : null),
                DbHelper.Param("@NamHoc", (academicYear ?? string.Empty).Trim()));
        }

        private static bool IsValidRole(string role)
        {
            return string.Equals(role, "Admin", StringComparison.Ordinal) ||
                   string.Equals(role, "GiangVien", StringComparison.Ordinal) ||
                   string.Equals(role, "SinhVien", StringComparison.Ordinal);
        }
    }
}

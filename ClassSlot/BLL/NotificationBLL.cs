using System;
using System.Data;
using System.Data.SqlClient;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Quản lý thông báo nội bộ cho cả 3 vai trò (dùng chung trong ucThongBao và các transaction nghiệp vụ)
    public static class NotificationBLL
    {
        public static DataTable GetNotificationsByUser(string userId, int top = 20)
        {
            string sql = string.Format(@"
                SELECT TOP ({0}) tb.MaThongBao, tb.MaYeuCau, tb.NoiDung, tb.DaDoc, tb.NgayTao,
                       yc.TrangThai AS TrangThaiYeuCau, yc.MaLopMH
                FROM dbo.ThongBao tb
                LEFT JOIN dbo.YeuCauDayBu yc ON tb.MaYeuCau = yc.MaYeuCau
                WHERE tb.MaNguoiNhan = @MaNguoiNhan
                ORDER BY tb.DaDoc ASC, tb.NgayTao DESC;", top);

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaNguoiNhan", userId));
        }

        public static int GetUnreadCount(string userId)
        {
            object val = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.ThongBao WHERE MaNguoiNhan = @MaNguoiNhan AND DaDoc = 0;",
                DbHelper.Param("@MaNguoiNhan", userId));
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }

        public static void MarkAsRead(int notificationId, string userId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.ThongBao SET DaDoc = 1 WHERE MaThongBao = @MaTB AND MaNguoiNhan = @MaND;",
                DbHelper.Param("@MaTB", notificationId),
                DbHelper.Param("@MaND", userId));
        }

        public static void MarkAllAsRead(string userId)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE dbo.ThongBao SET DaDoc = 1 WHERE MaNguoiNhan = @MaND AND DaDoc = 0;",
                DbHelper.Param("@MaND", userId));
        }

        // Gửi thông báo cho 1 người dùng cụ thể trong transaction
        public static void CreateNotification(SqlConnection conn, SqlTransaction tx, string recipientId, int? requestId, string content)
        {
            const string sql = @"
                INSERT INTO dbo.ThongBao (MaNguoiNhan, MaYeuCau, NoiDung, DaDoc)
                VALUES (@MaNguoiNhan, @MaYeuCau, @NoiDung, 0);";

            DbHelper.ExecuteNonQuery(
                conn, tx, sql,
                DbHelper.Param("@MaNguoiNhan", recipientId),
                DbHelper.Param("@MaYeuCau", requestId.HasValue ? (object)requestId.Value : null),
                DbHelper.Param("@NoiDung", content));
        }

        // Gửi thông báo hàng loạt cho tất cả sinh viên đã tham gia lớp môn học (DaThamGia) trong transaction
        public static void NotifyEnrolledStudents(SqlConnection conn, SqlTransaction tx, string classId, int requestId, string content)
        {
            const string sql = @"
                INSERT INTO dbo.ThongBao (MaNguoiNhan, MaYeuCau, NoiDung, DaDoc)
                SELECT tv.MaSinhVien, @MaYeuCau, @NoiDung, 0
                FROM dbo.ThanhVienLop tv
                WHERE tv.MaLopMH = @MaLopMH AND tv.TrangThai = 'DaThamGia';";

            DbHelper.ExecuteNonQuery(
                conn, tx, sql,
                DbHelper.Param("@MaYeuCau", requestId),
                DbHelper.Param("@NoiDung", content),
                DbHelper.Param("@MaLopMH", classId));
        }
    }
}

using System;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tiện ích thống kê bình chọn xếp hạng giảm dần dùng chung cho ucBangThongKe, GV và SV
    public static class PollStatBLL
    {
        public static DataTable GetSlotRanking(int requestId)
        {
            const string sql = @"
                SELECT kg.MaKhungGio, kg.MaYeuCau, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc,
                       kg.LaKhungGioChot, COUNT(bc.MaSinhVien) AS SoLuotChon
                FROM dbo.KhungGioDeXuat kg
                LEFT JOIN dbo.BinhChon bc ON kg.MaKhungGio = bc.MaKhungGio
                WHERE kg.MaYeuCau = @MaYeuCau
                GROUP BY kg.MaKhungGio, kg.MaYeuCau, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc, kg.LaKhungGioChot
                ORDER BY kg.LaKhungGioChot DESC, SoLuotChon DESC, kg.NgayHoc ASC, kg.TietBatDau ASC;";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaYeuCau", requestId));
        }

        public static int GetEnrolledStudentCountByRequest(int requestId)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.ThanhVienLop tv
                INNER JOIN dbo.YeuCauDayBu yc ON tv.MaLopMH = yc.MaLopMH
                WHERE yc.MaYeuCau = @MaYeuCau AND tv.TrangThai = 'DaThamGia';";

            object val = DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaYeuCau", requestId));
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }

        public static int GetVotedStudentCount(int requestId)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT bc.MaSinhVien)
                FROM dbo.BinhChon bc
                INNER JOIN dbo.KhungGioDeXuat kg ON bc.MaKhungGio = kg.MaKhungGio
                WHERE kg.MaYeuCau = @MaYeuCau;";

            object val = DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaYeuCau", requestId));
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }
    }
}

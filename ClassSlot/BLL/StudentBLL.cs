using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    public class StudentBLL
    {
        // 1. Lấy danh sách lớp của sinh viên (DaThamGia hoặc ChoDuyet)
        public DataTable GetMyClasses(string maSinhVien)
        {
            string sql = @"
                SELECT tv.MaLopMH, lm.TenMonHoc AS TenLopMH, lm.HocKy, lm.NamHoc, 
                       nd.HoTen AS TenGiangVien, tv.TrangThai, tv.NgayCapNhat AS NgayThamGia
                FROM ThanhVienLop tv
                INNER JOIN LopMonHoc lm ON tv.MaLopMH = lm.MaLopMH
                INNER JOIN NguoiDung nd ON lm.MaGiangVien = nd.MaND
                WHERE tv.MaSinhVien = @MaSV 
                  AND tv.TrangThai IN ('DaThamGia', 'ChoDuyet')
                ORDER BY tv.NgayCapNhat DESC";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaSV", maSinhVien));
        }

        // 2. Tìm kiếm thông tin lớp môn học theo MaLopMH
        public DataTable SearchClassByCode(string maLopMH, string maSinhVien)
        {
            string sql = @"
                SELECT lm.MaLopMH, lm.TenMonHoc AS TenLopMH, lm.HocKy, lm.NamHoc,
                       nd.HoTen AS TenGiangVien,
                       ISNULL(tv.TrangThai, 'ChuaThamGia') AS TrangThaiThamGia
                FROM LopMonHoc lm
                INNER JOIN NguoiDung nd ON lm.MaGiangVien = nd.MaND
                LEFT JOIN ThanhVienLop tv ON lm.MaLopMH = tv.MaLopMH AND tv.MaSinhVien = @MaSV
                WHERE lm.MaLopMH = @MaLopMH";

            return DbHelper.ExecuteQuery(sql,
                DbHelper.Param("@MaLopMH", maLopMH.Trim()),
                DbHelper.Param("@MaSV", maSinhVien));
        }

        // 3. Sinh viên gửi yêu cầu tham gia lớp (xử lý UPDATE nếu từng bị TuChoi)
        public string RequestJoinClass(string maLopMH, string maSinhVien)
        {
            string checkClassSql = "SELECT COUNT(1) FROM LopMonHoc WHERE MaLopMH = @MaLopMH";
            int exists = Convert.ToInt32(DbHelper.ExecuteScalar(checkClassSql, DbHelper.Param("@MaLopMH", maLopMH)));
            if (exists == 0)
            {
                return "Mã lớp môn học không tồn tại.";
            }

            string checkMemberSql = "SELECT TrangThai FROM ThanhVienLop WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV";
            DataTable dt = DbHelper.ExecuteQuery(checkMemberSql,
                DbHelper.Param("@MaLopMH", maLopMH),
                DbHelper.Param("@MaSV", maSinhVien));

            if (dt.Rows.Count > 0)
            {
                string status = dt.Rows[0]["TrangThai"].ToString();
                if (status == "DaThamGia")
                    return "Bạn đã tham gia lớp môn học này rồi.";
                if (status == "ChoDuyet")
                    return "Yêu cầu tham gia của bạn đang chờ giảng viên duyệt.";

                // Trường hợp từng bị TuChoi: UPDATE lại bản ghi cũ để tránh trùng khóa chính
                string updateSql = @"
                    UPDATE ThanhVienLop 
                    SET TrangThai = 'ChoDuyet', NguonThamGia = 'SV_XinVao', NgayCapNhat = GETDATE()
                    WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV";

                DbHelper.ExecuteNonQuery(updateSql,
                    DbHelper.Param("@MaLopMH", maLopMH),
                    DbHelper.Param("@MaSV", maSinhVien));

                return "OK";
            }
            else
            {
                string insertSql = @"
                    INSERT INTO ThanhVienLop (MaLopMH, MaSinhVien, NguonThamGia, TrangThai, NgayCapNhat)
                    VALUES (@MaLopMH, @MaSV, 'SV_XinVao', 'ChoDuyet', GETDATE())";

                DbHelper.ExecuteNonQuery(insertSql,
                    DbHelper.Param("@MaLopMH", maLopMH),
                    DbHelper.Param("@MaSV", maSinhVien));

                return "OK";
            }
        }

        // 4. Lấy thông tin chi tiết của một đợt yêu cầu dạy bù
        public DataRow GetMakeupRequestDetail(int maYeuCau)
        {
            string sql = @"
                SELECT yc.MaYeuCau, yc.MaLopMH, yc.TieuDe, yc.LyDoNghi AS LyDo, yc.TrangThai, yc.PhongHoc, yc.NgayTao,
                       lm.TenMonHoc AS TenLopMH, lm.HocKy, lm.NamHoc,
                       nd.HoTen AS TenGiangVien
                FROM YeuCauDayBu yc
                INNER JOIN LopMonHoc lm ON yc.MaLopMH = lm.MaLopMH
                INNER JOIN NguoiDung nd ON lm.MaGiangVien = nd.MaND
                WHERE yc.MaYeuCau = @MaYeuCau";

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaYeuCau", maYeuCau));
            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0];
            }
            return null;
        }

        // 5. Kiểm tra trạng thái tham gia lớp của SV
        public string GetStudentClassStatus(string maLopMH, string maSinhVien)
        {
            string sql = "SELECT TrangThai FROM ThanhVienLop WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV";
            object result = DbHelper.ExecuteScalar(sql,
                DbHelper.Param("@MaLopMH", maLopMH),
                DbHelper.Param("@MaSV", maSinhVien));

            return result == null || result == DBNull.Value ? "ChuaThamGia" : result.ToString();
        }

        // 6. Lấy danh sách khung giờ đề xuất của đợt dạy bù kèm trạng thái SV đã chọn chưa
        public DataTable GetProposedSlotsForStudent(int maYeuCau, string maSinhVien)
        {
            string sql = @"
                SELECT kg.MaKhungGio, kg.NgayHoc, kg.TietBatDau, kg.TietKetThuc, kg.LaKhungGioChot,
                       CASE WHEN bc.MaSinhVien IS NOT NULL THEN 1 ELSE 0 END AS DaChon
                FROM KhungGioDeXuat kg
                LEFT JOIN BinhChon bc ON kg.MaKhungGio = bc.MaKhungGio AND bc.MaSinhVien = @MaSV
                WHERE kg.MaYeuCau = @MaYeuCau
                ORDER BY kg.NgayHoc ASC, kg.TietBatDau ASC";

            return DbHelper.ExecuteQuery(sql,
                DbHelper.Param("@MaYeuCau", maYeuCau),
                DbHelper.Param("@MaSV", maSinhVien));
        }

        // 7. Lưu lựa chọn bình chọn của sinh viên trong Transaction
        public void SaveStudentVotes(int maYeuCau, string maSinhVien, List<int> selectedSlotIds)
        {
            DbHelper.ExecuteInTransaction((conn, tx) =>
            {
                string deleteSql = @"
                    DELETE bc 
                    FROM BinhChon bc
                    INNER JOIN KhungGioDeXuat kg ON bc.MaKhungGio = kg.MaKhungGio
                    WHERE kg.MaYeuCau = @MaYeuCau AND bc.MaSinhVien = @MaSV";

                using (SqlCommand cmdDel = new SqlCommand(deleteSql, conn, tx))
                {
                    cmdDel.Parameters.AddWithValue("@MaYeuCau", maYeuCau);
                    cmdDel.Parameters.AddWithValue("@MaSV", maSinhVien);
                    cmdDel.ExecuteNonQuery();
                }

                if (selectedSlotIds != null && selectedSlotIds.Count > 0)
                {
                    // Chỉ cho phép chèn các khung giờ thực sự thuộc đợt @MaYeuCau và khử trùng lặp ID
                    string insertSql = @"
                        INSERT INTO dbo.BinhChon (MaKhungGio, MaSinhVien, ThoiGianChon)
                        SELECT kg.MaKhungGio, @MaSV, GETDATE()
                        FROM dbo.KhungGioDeXuat kg
                        WHERE kg.MaKhungGio = @MaKhungGio AND kg.MaYeuCau = @MaYeuCau";

                    HashSet<int> uniqueSlotIds = new HashSet<int>(selectedSlotIds);
                    foreach (int slotId in uniqueSlotIds)
                    {
                        using (SqlCommand cmdIns = new SqlCommand(insertSql, conn, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@MaKhungGio", slotId);
                            cmdIns.Parameters.AddWithValue("@MaYeuCau", maYeuCau);
                            cmdIns.Parameters.AddWithValue("@MaSV", maSinhVien);
                            cmdIns.ExecuteNonQuery();
                        }
                    }
                }
            });
        }
    }
}


using System;
using System.Collections.Generic;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tầng nghiệp vụ cho cụm Giảng viên: lớp môn học, thành viên, tạo yêu cầu dạy bù, chốt lịch và hủy đợt
    public static class LecturerBLL
    {
        #region Quản lý Lớp môn học

        public static DataTable GetClassesByLecturer(string lecturerId)
        {
            const string sql = @"
                SELECT lmh.MaLopMH, lmh.TenMonHoc, lmh.HocKy, lmh.NamHoc, lmh.NgayTao,
                       (SELECT COUNT(*) FROM dbo.ThanhVienLop tv
                        WHERE tv.MaLopMH = lmh.MaLopMH AND tv.TrangThai = 'DaThamGia') AS SoSVThamGia,
                       (SELECT COUNT(*) FROM dbo.ThanhVienLop tv
                        WHERE tv.MaLopMH = lmh.MaLopMH AND tv.TrangThai = 'ChoDuyet') AS SoSVChoDuyet
                FROM dbo.LopMonHoc lmh
                WHERE lmh.MaGiangVien = @MaGiangVien
                ORDER BY lmh.NamHoc DESC, lmh.HocKy DESC, lmh.MaLopMH ASC;";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaGiangVien", lecturerId));
        }

        public static DataRow GetClassById(string classId, string lecturerId)
        {
            const string sql = @"
                SELECT MaLopMH, TenMonHoc, HocKy, NamHoc, MaGiangVien, NgayTao
                FROM dbo.LopMonHoc
                WHERE MaLopMH = @MaLopMH AND MaGiangVien = @MaGiangVien;";

            DataTable dt = DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaGiangVien", lecturerId));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static bool IsClassOwnedByLecturer(string classId, string lecturerId)
        {
            object val = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.LopMonHoc WHERE MaLopMH = @MaLopMH AND MaGiangVien = @MaGV;",
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaGV", lecturerId));

            return val != null && val != DBNull.Value && Convert.ToInt32(val) > 0;
        }

        public static bool CreateClass(string classId, string subjectName, int semester, string academicYear, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            classId = (classId ?? string.Empty).Trim().ToUpperInvariant();
            subjectName = (subjectName ?? string.Empty).Trim();
            academicYear = (academicYear ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(classId) || classId.Length > 30)
            {
                errorMessage = "Mã lớp môn học không được để trống và tối đa 30 ký tự.";
                return false;
            }
            if (string.IsNullOrEmpty(subjectName))
            {
                errorMessage = "Vui lòng nhập tên môn học.";
                return false;
            }
            if (semester < 1 || semester > 3)
            {
                errorMessage = "Học kỳ chỉ nhận giá trị 1, 2 hoặc 3.";
                return false;
            }
            if (string.IsNullOrEmpty(academicYear))
            {
                errorMessage = "Vui lòng nhập năm học (ví dụ: 2026-2027).";
                return false;
            }

            int exists = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.LopMonHoc WHERE MaLopMH = @MaLopMH;",
                DbHelper.Param("@MaLopMH", classId)));
            if (exists > 0)
            {
                errorMessage = string.Format("Mã lớp môn học '{0}' đã tồn tại trong hệ thống.", classId);
                return false;
            }

            const string sql = @"
                INSERT INTO dbo.LopMonHoc (MaLopMH, TenMonHoc, HocKy, NamHoc, MaGiangVien)
                VALUES (@MaLopMH, @TenMonHoc, @HocKy, @NamHoc, @MaGiangVien);";

            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@TenMonHoc", subjectName),
                DbHelper.Param("@HocKy", semester),
                DbHelper.Param("@NamHoc", academicYear),
                DbHelper.Param("@MaGiangVien", lecturerId));

            return true;
        }

        public static bool UpdateClass(string classId, string subjectName, int semester, string academicYear, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            subjectName = (subjectName ?? string.Empty).Trim();
            academicYear = (academicYear ?? string.Empty).Trim();

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Bạn không có quyền chỉnh sửa lớp môn học này.";
                return false;
            }
            if (string.IsNullOrEmpty(subjectName))
            {
                errorMessage = "Tên môn học không được để trống.";
                return false;
            }
            if (semester < 1 || semester > 3)
            {
                errorMessage = "Học kỳ chỉ nhận giá trị 1, 2 hoặc 3.";
                return false;
            }
            if (string.IsNullOrEmpty(academicYear))
            {
                errorMessage = "Năm học không được để trống.";
                return false;
            }

            const string sql = @"
                UPDATE dbo.LopMonHoc
                SET TenMonHoc = @TenMonHoc, HocKy = @HocKy, NamHoc = @NamHoc
                WHERE MaLopMH = @MaLopMH AND MaGiangVien = @MaGiangVien;";

            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@TenMonHoc", subjectName),
                DbHelper.Param("@HocKy", semester),
                DbHelper.Param("@NamHoc", academicYear),
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaGiangVien", lecturerId));

            return true;
        }

        // Chỉ cho phép xóa lớp khi chưa phát sinh thành viên hoặc yêu cầu dạy bù để tránh lỗi khóa ngoại
        public static bool DeleteClassSafe(string classId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Bạn không có quyền xóa lớp môn học này.";
                return false;
            }

            int requestCount = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.YeuCauDayBu WHERE MaLopMH = @MaLopMH;",
                DbHelper.Param("@MaLopMH", classId)));
            if (requestCount > 0)
            {
                errorMessage = "Không thể xóa lớp vì đã có yêu cầu dạy bù gắn với lớp này.";
                return false;
            }

            int memberCount = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.ThanhVienLop WHERE MaLopMH = @MaLopMH;",
                DbHelper.Param("@MaLopMH", classId)));
            if (memberCount > 0)
            {
                errorMessage = "Không thể xóa lớp vì vẫn còn danh sách sinh viên trong lớp.";
                return false;
            }

            DbHelper.ExecuteNonQuery(
                "DELETE FROM dbo.LopMonHoc WHERE MaLopMH = @MaLopMH AND MaGiangVien = @MaGiangVien;",
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaGiangVien", lecturerId));

            return true;
        }

        #endregion

        #region Quản lý Thành viên lớp (Mời SV & Duyệt yêu cầu xin vào lớp)

        public static DataTable GetMembersByClass(string classId, string lecturerId, string statusFilter = "")
        {
            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                return new DataTable();
            }

            const string sql = @"
                SELECT tv.MaLopMH, tv.MaSinhVien, nd.TenDangNhap, nd.HoTen, nd.Email, nd.LopHanhChinh,
                       tv.NguonThamGia, tv.TrangThai, tv.NgayCapNhat
                FROM dbo.ThanhVienLop tv
                INNER JOIN dbo.NguoiDung nd ON tv.MaSinhVien = nd.MaND
                WHERE tv.MaLopMH = @MaLopMH
                  AND (@TrangThai = '' OR tv.TrangThai = @TrangThai)
                ORDER BY CASE tv.TrangThai WHEN 'ChoDuyet' THEN 0 WHEN 'DaThamGia' THEN 1 ELSE 2 END,
                         tv.NgayCapNhat DESC, nd.MaND ASC;";

            return DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@TrangThai", statusFilter ?? string.Empty));
        }

        // Lấy danh sách sinh viên đang hoạt động chưa ở trạng thái DaThamGia của lớp để mời nhanh
        public static DataTable GetAvailableStudentsToInvite(string classId)
        {
            const string sql = @"
                SELECT nd.MaND,
                       nd.MaND + ' - ' + nd.HoTen + ISNULL(' (' + nd.LopHanhChinh + ')', '') AS HienThi
                FROM dbo.NguoiDung nd
                WHERE nd.VaiTro = 'SinhVien'
                  AND nd.TrangThai = 1
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.ThanhVienLop tv
                      WHERE tv.MaLopMH = @MaLopMH
                        AND tv.MaSinhVien = nd.MaND
                        AND tv.TrangThai = 'DaThamGia'
                  )
                ORDER BY nd.MaND ASC;";

            return DbHelper.ExecuteQuery(sql, DbHelper.Param("@MaLopMH", classId));
        }

        // Mời sinh viên vào lớp (GV_Moi -> DaThamGia); tự động UPDATE nếu đã có bản ghi ChoDuyet/TuChoi để tránh trùng PK
        public static bool InviteStudent(string classId, string lecturerId, string studentIdOrUsername, out string errorMessage)
        {
            errorMessage = string.Empty;
            studentIdOrUsername = (studentIdOrUsername ?? string.Empty).Trim();

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Bạn không có quyền mời sinh viên vào lớp này.";
                return false;
            }
            if (string.IsNullOrEmpty(studentIdOrUsername))
            {
                errorMessage = "Vui lòng chọn hoặc nhập mã/tên đăng nhập sinh viên cần mời.";
                return false;
            }

            DataTable dtStudent = DbHelper.ExecuteQuery(@"
                SELECT TOP 1 MaND, HoTen, TrangThai
                FROM dbo.NguoiDung
                WHERE VaiTro = 'SinhVien'
                  AND (MaND = @Keyword OR TenDangNhap = @Keyword);",
                DbHelper.Param("@Keyword", studentIdOrUsername));

            if (dtStudent.Rows.Count == 0)
            {
                errorMessage = string.Format("Không tìm thấy sinh viên với mã hoặc tên đăng nhập '{0}'.", studentIdOrUsername);
                return false;
            }

            if (!Convert.ToBoolean(dtStudent.Rows[0]["TrangThai"]))
            {
                errorMessage = "Tài khoản sinh viên này đang bị khóa.";
                return false;
            }

            string studentId = Convert.ToString(dtStudent.Rows[0]["MaND"]);

            object existingStatusObj = DbHelper.ExecuteScalar(
                "SELECT TrangThai FROM dbo.ThanhVienLop WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV;",
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaSV", studentId));

            if (existingStatusObj != null && existingStatusObj != DBNull.Value)
            {
                string existingStatus = Convert.ToString(existingStatusObj);
                if (existingStatus == "DaThamGia")
                {
                    errorMessage = "Sinh viên này đã tham gia lớp môn học rồi.";
                    return false;
                }

                DbHelper.ExecuteNonQuery(@"
                    UPDATE dbo.ThanhVienLop
                    SET NguonThamGia = 'GV_Moi', TrangThai = 'DaThamGia', NgayCapNhat = GETDATE()
                    WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV;",
                    DbHelper.Param("@MaLopMH", classId),
                    DbHelper.Param("@MaSV", studentId));
            }
            else
            {
                DbHelper.ExecuteNonQuery(@"
                    INSERT INTO dbo.ThanhVienLop (MaLopMH, MaSinhVien, NguonThamGia, TrangThai)
                    VALUES (@MaLopMH, @MaSV, 'GV_Moi', 'DaThamGia');",
                    DbHelper.Param("@MaLopMH", classId),
                    DbHelper.Param("@MaSV", studentId));
            }

            return true;
        }

        public static bool UpdateJoinRequestStatus(string classId, string lecturerId, string studentId, string newStatus, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Bạn không có quyền xử lý thành viên của lớp này.";
                return false;
            }
            if (newStatus != "DaThamGia" && newStatus != "TuChoi")
            {
                errorMessage = "Trạng thái cập nhật không hợp lệ.";
                return false;
            }

            int affected = DbHelper.ExecuteNonQuery(@"
                UPDATE dbo.ThanhVienLop
                SET TrangThai = @TrangThai, NgayCapNhat = GETDATE()
                WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV;",
                DbHelper.Param("@TrangThai", newStatus),
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaSV", studentId));

            if (affected == 0)
            {
                errorMessage = "Không tìm thấy bản ghi thành viên để cập nhật.";
                return false;
            }

            return true;
        }

        public static bool RemoveStudentFromClass(string classId, string lecturerId, string studentId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Bạn không có quyền xóa sinh viên khỏi lớp này.";
                return false;
            }

            DbHelper.ExecuteNonQuery(
                "DELETE FROM dbo.ThanhVienLop WHERE MaLopMH = @MaLopMH AND MaSinhVien = @MaSV;",
                DbHelper.Param("@MaLopMH", classId),
                DbHelper.Param("@MaSV", studentId));

            return true;
        }

        #endregion

        #region Tạo & Quản lý Yêu cầu dạy bù (Chống trùng lịch, Chốt lịch, Hủy đợt)

        // Tạo yêu cầu dạy bù mới kèm các khung giờ rảnh sau khi kiểm tra chống chồng lấn ở Backend
        public static bool CreateMakeupRequest(
            string lecturerId,
            string classId,
            string title,
            string reason,
            IList<TimeSlotItem> proposedSlots,
            out int newRequestId,
            out string errorMessage)
        {
            newRequestId = 0;
            errorMessage = string.Empty;
            title = (title ?? string.Empty).Trim();
            reason = (reason ?? string.Empty).Trim();

            if (!IsClassOwnedByLecturer(classId, lecturerId))
            {
                errorMessage = "Lớp môn học không hợp lệ hoặc không thuộc quyền phụ trách của bạn.";
                return false;
            }
            if (string.IsNullOrEmpty(title))
            {
                errorMessage = "Vui lòng nhập tiêu đề đợt dạy bù.";
                return false;
            }

            // Bước kiểm tra chống chồng lấn cuối cùng ở Backend (chặn cả trùng nội bộ và trùng CSDL)
            if (!OverlapChecker.ValidateProposedSlots(lecturerId, proposedSlots, out errorMessage))
            {
                return false;
            }

            int createdId = 0;
            DataRow classRow = GetClassById(classId, lecturerId);
            string subjectName = classRow != null ? Convert.ToString(classRow["TenMonHoc"]) : classId;

            DbHelper.ExecuteInTransaction((conn, tx) =>
            {
                object idObj = DbHelper.ExecuteScalar(
                    conn, tx,
                    @"INSERT INTO dbo.YeuCauDayBu (MaLopMH, TieuDe, LyDoNghi, TrangThai)
                      VALUES (@MaLopMH, @TieuDe, @LyDoNghi, 'ChoDuyet');
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@MaLopMH", classId),
                    DbHelper.Param("@TieuDe", title),
                    DbHelper.Param("@LyDoNghi", string.IsNullOrEmpty(reason) ? null : reason));

                createdId = Convert.ToInt32(idObj);

                foreach (var slot in proposedSlots)
                {
                    DbHelper.ExecuteNonQuery(
                        conn, tx,
                        @"INSERT INTO dbo.KhungGioDeXuat (MaYeuCau, NgayHoc, TietBatDau, TietKetThuc, LaKhungGioChot)
                          VALUES (@MaYeuCau, @NgayHoc, @TietBatDau, @TietKetThuc, 0);",
                        DbHelper.Param("@MaYeuCau", createdId),
                        DbHelper.Param("@NgayHoc", slot.StudyDate.Date),
                        DbHelper.Param("@TietBatDau", slot.StartPeriod),
                        DbHelper.Param("@TietKetThuc", slot.EndPeriod));
                }

                // Gửi thông báo cho các Admin đang hoạt động biết có yêu cầu dạy bù mới cần duyệt
                string adminMsg = string.Format(
                    "Có yêu cầu dạy bù mới cho lớp {0} ({1}): \"{2}\" ({3} khung giờ đề xuất) đang chờ duyệt.",
                    subjectName, classId, title, proposedSlots.Count);

                DbHelper.ExecuteNonQuery(
                    conn, tx,
                    @"INSERT INTO dbo.ThongBao (MaNguoiNhan, MaYeuCau, NoiDung, DaDoc)
                      SELECT MaND, @MaYeuCau, @NoiDung, 0
                      FROM dbo.NguoiDung
                      WHERE VaiTro = 'Admin' AND TrangThai = 1;",
                    DbHelper.Param("@MaYeuCau", createdId),
                    DbHelper.Param("@NoiDung", adminMsg));
            });

            newRequestId = createdId;
            return true;
        }

        public static DataTable GetRequestsByLecturer(string lecturerId, string classFilter = "", string statusFilter = "")
        {
            const string sql = @"
                SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, yc.TieuDe, yc.LyDoNghi,
                       yc.PhongHoc, yc.TrangThai, yc.LyDoTuChoi, yc.NgayTao, yc.NgayDuyet, yc.NgayChot,
                       (SELECT COUNT(*) FROM dbo.KhungGioDeXuat kg WHERE kg.MaYeuCau = yc.MaYeuCau) AS SoKhungGio,
                       (SELECT COUNT(DISTINCT bc.MaSinhVien)
                        FROM dbo.BinhChon bc
                        INNER JOIN dbo.KhungGioDeXuat kg ON bc.MaKhungGio = kg.MaKhungGio
                        WHERE kg.MaYeuCau = yc.MaYeuCau) AS SoSVDaChon
                FROM dbo.YeuCauDayBu yc
                INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                WHERE lmh.MaGiangVien = @MaGiangVien
                  AND (@MaLopMH = '' OR yc.MaLopMH = @MaLopMH)
                  AND (@TrangThai = '' OR yc.TrangThai = @TrangThai)
                ORDER BY CASE yc.TrangThai
                             WHEN 'DangMo' THEN 0
                             WHEN 'ChoDuyet' THEN 1
                             WHEN 'DaChot' THEN 2
                             ELSE 3
                         END,
                         yc.NgayTao DESC;";

            return DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@MaGiangVien", lecturerId),
                DbHelper.Param("@MaLopMH", classFilter ?? string.Empty),
                DbHelper.Param("@TrangThai", statusFilter ?? string.Empty));
        }

        public static DataRow GetRequestDetailForLecturer(int requestId, string lecturerId)
        {
            const string sql = @"
                SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, lmh.HocKy, lmh.NamHoc,
                       yc.TieuDe, yc.LyDoNghi, yc.PhongHoc, yc.TrangThai, yc.LyDoTuChoi,
                       yc.NgayTao, yc.NgayDuyet, yc.NgayChot, ndDuyet.HoTen AS TenNguoiDuyet
                FROM dbo.YeuCauDayBu yc
                INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                LEFT JOIN dbo.NguoiDung ndDuyet ON yc.MaNguoiDuyet = ndDuyet.MaND
                WHERE yc.MaYeuCau = @MaYeuCau AND lmh.MaGiangVien = @MaGiangVien;";

            DataTable dt = DbHelper.ExecuteQuery(
                sql,
                DbHelper.Param("@MaYeuCau", requestId),
                DbHelper.Param("@MaGiangVien", lecturerId));

            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        // Chốt 1 khung giờ chính thức trong Transaction: đánh dấu LaKhungGioChot = 1, khóa bình chọn và thông báo cả lớp
        public static bool FinalizeSchedule(int requestId, int slotId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            string localError = string.Empty;
            bool ok = false;

            DbHelper.ExecuteInTransaction((conn, tx) =>
            {
                DataTable dtReq = DbHelper.ExecuteQuery(
                    conn, tx,
                    @"SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, yc.PhongHoc, yc.TrangThai
                      FROM dbo.YeuCauDayBu yc
                      INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                      WHERE yc.MaYeuCau = @MaYeuCau AND lmh.MaGiangVien = @MaGV;",
                    DbHelper.Param("@MaYeuCau", requestId),
                    DbHelper.Param("@MaGV", lecturerId));

                if (dtReq.Rows.Count == 0)
                {
                    localError = "Không tìm thấy đợt dạy bù hoặc bạn không có quyền thao tác.";
                    return;
                }

                DataRow reqRow = dtReq.Rows[0];
                if (Convert.ToString(reqRow["TrangThai"]) != "DangMo")
                {
                    localError = "Chỉ có thể chốt lịch khi đợt dạy bù đang ở trạng thái 'Đang mở bình chọn'.";
                    return;
                }

                DataTable dtSlot = DbHelper.ExecuteQuery(
                    conn, tx,
                    @"SELECT MaKhungGio, NgayHoc, TietBatDau, TietKetThuc
                      FROM dbo.KhungGioDeXuat
                      WHERE MaKhungGio = @MaKhungGio AND MaYeuCau = @MaYeuCau;",
                    DbHelper.Param("@MaKhungGio", slotId),
                    DbHelper.Param("@MaYeuCau", requestId));

                if (dtSlot.Rows.Count == 0)
                {
                    localError = "Khung giờ được chọn không thuộc đợt dạy bù này.";
                    return;
                }

                DataRow slotRow = dtSlot.Rows[0];
                DateTime studyDate = Convert.ToDateTime(slotRow["NgayHoc"]);
                int startPeriod = Convert.ToInt32(slotRow["TietBatDau"]);
                int endPeriod = Convert.ToInt32(slotRow["TietKetThuc"]);

                DbHelper.ExecuteNonQuery(
                    conn, tx,
                    "UPDATE dbo.KhungGioDeXuat SET LaKhungGioChot = 0 WHERE MaYeuCau = @MaYeuCau;",
                    DbHelper.Param("@MaYeuCau", requestId));

                DbHelper.ExecuteNonQuery(
                    conn, tx,
                    "UPDATE dbo.KhungGioDeXuat SET LaKhungGioChot = 1 WHERE MaKhungGio = @MaKhungGio AND MaYeuCau = @MaYeuCau;",
                    DbHelper.Param("@MaKhungGio", slotId),
                    DbHelper.Param("@MaYeuCau", requestId));

                DbHelper.ExecuteNonQuery(
                    conn, tx,
                    "UPDATE dbo.YeuCauDayBu SET TrangThai = 'DaChot', NgayChot = GETDATE() WHERE MaYeuCau = @MaYeuCau;",
                    DbHelper.Param("@MaYeuCau", requestId));

                string classId = Convert.ToString(reqRow["MaLopMH"]);
                string subjectName = Convert.ToString(reqRow["TenMonHoc"]);
                string room = Convert.ToString(reqRow["PhongHoc"]);
                string rangeText = PeriodHelper.FormatPeriodRange(startPeriod, endPeriod);

                string message = string.Format(
                    "Lớp {0} ({1}) đã chốt lịch học bù chính thức: ngày {2:dd/MM/yyyy}, {3}, phòng {4}.",
                    subjectName, classId, studyDate, rangeText, string.IsNullOrEmpty(room) ? "Chưa cập nhật" : room);

                NotificationBLL.NotifyEnrolledStudents(conn, tx, classId, requestId, message);
                ok = true;
            });

            errorMessage = localError;
            return ok;
        }

        // Hủy đợt dạy bù (cho phép khi đang ChoDuyet hoặc DangMo); giải phóng lịch bận và thông báo SV nếu đang mở
        public static bool CancelRequest(int requestId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            string localError = string.Empty;
            bool ok = false;

            DbHelper.ExecuteInTransaction((conn, tx) =>
            {
                DataTable dtReq = DbHelper.ExecuteQuery(
                    conn, tx,
                    @"SELECT yc.MaYeuCau, yc.MaLopMH, lmh.TenMonHoc, yc.TieuDe, yc.TrangThai
                      FROM dbo.YeuCauDayBu yc
                      INNER JOIN dbo.LopMonHoc lmh ON yc.MaLopMH = lmh.MaLopMH
                      WHERE yc.MaYeuCau = @MaYeuCau AND lmh.MaGiangVien = @MaGV;",
                    DbHelper.Param("@MaYeuCau", requestId),
                    DbHelper.Param("@MaGV", lecturerId));

                if (dtReq.Rows.Count == 0)
                {
                    localError = "Không tìm thấy đợt dạy bù hoặc bạn không có quyền thao tác.";
                    return;
                }

                DataRow reqRow = dtReq.Rows[0];
                string currentStatus = Convert.ToString(reqRow["TrangThai"]);
                if (currentStatus != "ChoDuyet" && currentStatus != "DangMo")
                {
                    localError = "Chỉ có thể hủy đợt dạy bù đang ở trạng thái Chờ duyệt hoặc Đang mở.";
                    return;
                }

                DbHelper.ExecuteNonQuery(
                    conn, tx,
                    "UPDATE dbo.YeuCauDayBu SET TrangThai = 'DaHuy' WHERE MaYeuCau = @MaYeuCau;",
                    DbHelper.Param("@MaYeuCau", requestId));

                if (currentStatus == "DangMo")
                {
                    string classId = Convert.ToString(reqRow["MaLopMH"]);
                    string subjectName = Convert.ToString(reqRow["TenMonHoc"]);
                    string title = Convert.ToString(reqRow["TieuDe"]);

                    string message = string.Format(
                        "Đợt học bù \"{0}\" của lớp {1} ({2}) đã được giảng viên hủy. Bảng bình chọn đã đóng.",
                        title, subjectName, classId);

                    NotificationBLL.NotifyEnrolledStudents(conn, tx, classId, requestId, message);
                }

                ok = true;
            });

            errorMessage = localError;
            return ok;
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using ClassSlot.DAL;
using ClassSlot.Models;

namespace ClassSlot.BLL
{
    public static class LecturerBLL
    {
        public static DataTable GetClassesByLecturer(string lecturerId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = db.LopMonHocs.AsNoTracking()
                    .Where(classItem => classItem.MaGiangVien == lecturerId)
                    .OrderByDescending(classItem => classItem.NamHoc)
                    .ThenByDescending(classItem => classItem.HocKy)
                    .ThenBy(classItem => classItem.MaLopMH)
                    .Select(classItem => new
                    {
                        classItem.MaLopMH,
                        classItem.TenMonHoc,
                        classItem.HocKy,
                        classItem.NamHoc,
                        classItem.NgayTao,
                        SoSVThamGia = classItem.ThanhVienLops.Count(member => member.TrangThai == "DaThamGia"),
                        SoSVChoDuyet = classItem.ThanhVienLops.Count(member => member.TrangThai == "ChoDuyet")
                    })
                    .ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataRow GetClassById(string classId, string lecturerId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var row = db.LopMonHocs.AsNoTracking()
                    .Where(classItem => classItem.MaLopMH == classId && classItem.MaGiangVien == lecturerId)
                    .Select(classItem => new
                    {
                        classItem.MaLopMH,
                        classItem.TenMonHoc,
                        classItem.HocKy,
                        classItem.NamHoc,
                        classItem.MaGiangVien,
                        classItem.NgayTao
                    })
                    .FirstOrDefault();
                return DataTableHelper.ToDataRow(row);
            }
        }

        public static bool IsClassOwnedByLecturer(string classId, string lecturerId)
        {
            using (var db = new ClassSlotDbContext())
            {
                return db.LopMonHocs.AsNoTracking().Any(classItem =>
                    classItem.MaLopMH == classId && classItem.MaGiangVien == lecturerId);
            }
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (db.LopMonHocs.Any(item => item.MaLopMH == classId))
                    {
                        errorMessage = string.Format("Mã lớp môn học '{0}' đã tồn tại trong hệ thống.", classId);
                        tx.Rollback();
                        return false;
                    }

                    db.LopMonHocs.Add(new LopMonHoc
                    {
                        MaLopMH = classId,
                        TenMonHoc = subjectName,
                        HocKy = semester,
                        NamHoc = academicYear,
                        MaGiangVien = lecturerId,
                        NgayTao = DateTime.Now
                    });
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    LopMonHoc classItem = db.LopMonHocs.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaGiangVien == lecturerId);
                    if (classItem == null)
                    {
                        errorMessage = "Bạn không có quyền chỉnh sửa lớp môn học này.";
                        tx.Rollback();
                        return false;
                    }

                    classItem.TenMonHoc = subjectName;
                    classItem.HocKy = semester;
                    classItem.NamHoc = academicYear;
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static bool DeleteClassSafe(string classId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    LopMonHoc classItem = db.LopMonHocs.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaGiangVien == lecturerId);
                    if (classItem == null)
                    {
                        errorMessage = "Bạn không có quyền xóa lớp môn học này.";
                        tx.Rollback();
                        return false;
                    }

                    if (db.YeuCauDayBus.Count(item => item.MaLopMH == classId) > 0)
                    {
                        errorMessage = "Không thể xóa lớp vì đã có yêu cầu dạy bù gắn với lớp này.";
                        tx.Rollback();
                        return false;
                    }
                    if (db.ThanhVienLops.Count(item => item.MaLopMH == classId) > 0)
                    {
                        errorMessage = "Không thể xóa lớp vì vẫn còn danh sách sinh viên trong lớp.";
                        tx.Rollback();
                        return false;
                    }

                    db.LopMonHocs.Remove(classItem);
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static DataTable GetMembersByClass(string classId, string lecturerId, string statusFilter = "")
        {
            using (var db = new ClassSlotDbContext())
            {
                if (!db.LopMonHocs.AsNoTracking().Any(item =>
                    item.MaLopMH == classId && item.MaGiangVien == lecturerId))
                {
                    return new DataTable();
                }

                string status = statusFilter ?? string.Empty;
                var rows = (from member in db.ThanhVienLops.AsNoTracking()
                            join student in db.NguoiDungs.AsNoTracking() on member.MaSinhVien equals student.MaND
                            where member.MaLopMH == classId && (status == string.Empty || member.TrangThai == status)
                            orderby (member.TrangThai == "ChoDuyet" ? 0 : member.TrangThai == "DaThamGia" ? 1 : 2),
                                member.NgayCapNhat descending, student.MaND
                            select new
                            {
                                member.MaLopMH,
                                member.MaSinhVien,
                                student.TenDangNhap,
                                student.HoTen,
                                student.Email,
                                member.NguonThamGia,
                                member.TrangThai,
                                member.NgayCapNhat
                            }).ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static bool InviteStudent(string classId, string lecturerId, string studentIdOrUsername, out string errorMessage)
        {
            errorMessage = string.Empty;
            studentIdOrUsername = (studentIdOrUsername ?? string.Empty).Trim();

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (!db.LopMonHocs.Any(item => item.MaLopMH == classId && item.MaGiangVien == lecturerId))
                    {
                        errorMessage = "Bạn không có quyền mời sinh viên vào lớp này.";
                        tx.Rollback();
                        return false;
                    }

                    if (string.IsNullOrEmpty(studentIdOrUsername))
                    {
                        errorMessage = "Vui lòng chọn hoặc nhập mã/tên đăng nhập sinh viên cần mời.";
                        tx.Rollback();
                        return false;
                    }

                    NguoiDung student = db.NguoiDungs.FirstOrDefault(user => user.VaiTro == "SinhVien"
                        && (user.MaND == studentIdOrUsername || user.TenDangNhap == studentIdOrUsername));
                    if (student == null)
                    {
                        errorMessage = string.Format("Không tìm thấy sinh viên với mã hoặc tên đăng nhập '{0}'.", studentIdOrUsername);
                        tx.Rollback();
                        return false;
                    }
                    if (!student.TrangThai)
                    {
                        errorMessage = "Tài khoản sinh viên này đang bị khóa.";
                        tx.Rollback();
                        return false;
                    }

                    ThanhVienLop member = db.ThanhVienLops.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaSinhVien == student.MaND);
                    if (member != null)
                    {
                        if (member.TrangThai == "DaThamGia")
                        {
                            errorMessage = "Sinh viên này đã tham gia lớp môn học rồi.";
                            tx.Rollback();
                            return false;
                        }

                        member.NguonThamGia = "GV_Moi";
                        member.TrangThai = "DaThamGia";
                        member.NgayCapNhat = DateTime.Now;
                    }
                    else
                    {
                        db.ThanhVienLops.Add(new ThanhVienLop
                        {
                            MaLopMH = classId,
                            MaSinhVien = student.MaND,
                            NguonThamGia = "GV_Moi",
                            TrangThai = "DaThamGia",
                            NgayCapNhat = DateTime.Now
                        });
                    }

                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static bool UpdateJoinRequestStatus(string classId, string lecturerId, string studentId, string newStatus, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (!db.LopMonHocs.Any(item => item.MaLopMH == classId && item.MaGiangVien == lecturerId))
                    {
                        errorMessage = "Bạn không có quyền xử lý thành viên của lớp này.";
                        tx.Rollback();
                        return false;
                    }

                    if (newStatus != "DaThamGia" && newStatus != "TuChoi")
                    {
                        errorMessage = "Trạng thái cập nhật không hợp lệ.";
                        tx.Rollback();
                        return false;
                    }

                    ThanhVienLop member = db.ThanhVienLops.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaSinhVien == studentId);
                    if (member == null)
                    {
                        errorMessage = "Không tìm thấy bản ghi thành viên để cập nhật.";
                        tx.Rollback();
                        return false;
                    }

                    member.TrangThai = newStatus;
                    member.NgayCapNhat = DateTime.Now;
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static bool RemoveStudentFromClass(string classId, string lecturerId, string studentId, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (!db.LopMonHocs.Any(item => item.MaLopMH == classId && item.MaGiangVien == lecturerId))
                    {
                        errorMessage = "Bạn không có quyền xóa sinh viên khỏi lớp này.";
                        tx.Rollback();
                        return false;
                    }

                    ThanhVienLop member = db.ThanhVienLops.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaSinhVien == studentId);
                    if (member != null) db.ThanhVienLops.Remove(member);
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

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
            if (!OverlapChecker.ValidateProposedSlots(lecturerId, proposedSlots, out errorMessage))
            {
                return false;
            }

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    LopMonHoc classItem = db.LopMonHocs.SingleOrDefault(item =>
                        item.MaLopMH == classId && item.MaGiangVien == lecturerId);
                    if (classItem == null)
                    {
                        errorMessage = "Lớp môn học không hợp lệ hoặc không thuộc quyền phụ trách của bạn.";
                        tx.Rollback();
                        return false;
                    }

                    var request = new YeuCauDayBu
                    {
                        MaLopMH = classId,
                        TieuDe = title,
                        LyDoNghi = string.IsNullOrEmpty(reason) ? null : reason,
                        TrangThai = "ChoDuyet",
                        NgayTao = DateTime.Now
                    };
                    db.YeuCauDayBus.Add(request);
                    db.SaveChanges();

                    db.KhungGioDeXuats.AddRange(proposedSlots.Select(slot => new KhungGioDeXuat
                    {
                        MaYeuCau = request.MaYeuCau,
                        NgayHoc = slot.StudyDate.Date,
                        TietBatDau = slot.StartPeriod,
                        TietKetThuc = slot.EndPeriod,
                        LaKhungGioChot = false
                    }));

                    string adminMessage = string.Format(
                        "Có yêu cầu dạy bù mới cho lớp {0} ({1}): \"{2}\" ({3} khung giờ đề xuất) đang chờ duyệt.",
                        classItem.TenMonHoc, classId, title, proposedSlots.Count);
                    var adminIds = db.NguoiDungs.AsNoTracking()
                        .Where(user => user.VaiTro == "Admin" && user.TrangThai)
                        .Select(user => user.MaND)
                        .ToList();
                    db.ThongBaos.AddRange(adminIds.Select(adminId => new ThongBao
                    {
                        MaNguoiNhan = adminId,
                        MaYeuCau = request.MaYeuCau,
                        NoiDung = adminMessage,
                        DaDoc = false,
                        NgayTao = DateTime.Now
                    }));

                    db.SaveChanges();
                    tx.Commit();
                    newRequestId = request.MaYeuCau;
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static DataTable GetRequestsByLecturer(string lecturerId, string classFilter = "", string statusFilter = "")
        {
            string classId = classFilter ?? string.Empty;
            string status = statusFilter ?? string.Empty;
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from request in db.YeuCauDayBus.AsNoTracking()
                            join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                            where classItem.MaGiangVien == lecturerId
                                  && (classId == string.Empty || request.MaLopMH == classId)
                                  && (status == string.Empty || request.TrangThai == status)
                            orderby (request.TrangThai == "DangMo" ? 0 : request.TrangThai == "ChoDuyet" ? 1
                                : request.TrangThai == "DaChot" ? 2 : 3), request.NgayTao descending
                            select new
                            {
                                request.MaYeuCau,
                                request.MaLopMH,
                                classItem.TenMonHoc,
                                request.TieuDe,
                                request.LyDoNghi,
                                request.PhongHoc,
                                request.TrangThai,
                                request.LyDoTuChoi,
                                request.NgayTao,
                                request.NgayDuyet,
                                request.NgayChot,
                                SoKhungGio = request.KhungGios.Count(),
                                SoSVDaChon = db.BinhChons
                                    .Where(vote => vote.KhungGioDeXuat.MaYeuCau == request.MaYeuCau)
                                    .Select(vote => vote.MaSinhVien)
                                    .Distinct()
                                    .Count()
                            }).ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataRow GetRequestDetailForLecturer(int requestId, string lecturerId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var row = (from request in db.YeuCauDayBus.AsNoTracking()
                           join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                           join approverItem in db.NguoiDungs.AsNoTracking() on request.MaNguoiDuyet equals approverItem.MaND into approvers
                           from approver in approvers.DefaultIfEmpty()
                           where request.MaYeuCau == requestId && classItem.MaGiangVien == lecturerId
                           select new
                           {
                               request.MaYeuCau,
                               request.MaLopMH,
                               classItem.TenMonHoc,
                               classItem.HocKy,
                               classItem.NamHoc,
                               request.TieuDe,
                               request.LyDoNghi,
                               request.PhongHoc,
                               request.TrangThai,
                               request.LyDoTuChoi,
                               request.NgayTao,
                               request.NgayDuyet,
                               request.NgayChot,
                               TenNguoiDuyet = approver == null ? null : approver.HoTen
                           }).FirstOrDefault();
                return DataTableHelper.ToDataRow(row);
            }
        }

        public static bool FinalizeSchedule(int requestId, int slotId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    YeuCauDayBu request = db.YeuCauDayBus.SingleOrDefault(item =>
                        item.MaYeuCau == requestId && item.LopMonHoc.MaGiangVien == lecturerId);
                    if (request == null)
                    {
                        errorMessage = "Không tìm thấy đợt dạy bù hoặc bạn không có quyền thao tác.";
                        tx.Rollback();
                        return false;
                    }
                    if (request.TrangThai != "DangMo")
                    {
                        errorMessage = "Chỉ có thể chốt lịch khi đợt dạy bù đang ở trạng thái 'Đang mở bình chọn'.";
                        tx.Rollback();
                        return false;
                    }

                    KhungGioDeXuat selectedSlot = db.KhungGioDeXuats.SingleOrDefault(slot =>
                        slot.MaKhungGio == slotId && slot.MaYeuCau == requestId);
                    if (selectedSlot == null)
                    {
                        errorMessage = "Khung giờ được chọn không thuộc đợt dạy bù này.";
                        tx.Rollback();
                        return false;
                    }

                    LopMonHoc classItem = db.LopMonHocs.Single(item => item.MaLopMH == request.MaLopMH);
                    List<KhungGioDeXuat> requestSlots = db.KhungGioDeXuats
                        .Where(slot => slot.MaYeuCau == requestId)
                        .ToList();
                    foreach (KhungGioDeXuat slot in requestSlots)
                    {
                        slot.LaKhungGioChot = false;
                    }
                    db.SaveChanges();

                    selectedSlot.LaKhungGioChot = true;
                    request.TrangThai = "DaChot";
                    request.NgayChot = DateTime.Now;
                    string periodRange = PeriodHelper.FormatPeriodRange(selectedSlot.TietBatDau, selectedSlot.TietKetThuc);
                    string room = string.IsNullOrEmpty(request.PhongHoc) ? "Chưa cập nhật" : request.PhongHoc;
                    string message = string.Format(
                        "Lớp {0} ({1}) đã chốt lịch học bù chính thức: ngày {2:dd/MM/yyyy}, {3}, phòng {4}.",
                        classItem.TenMonHoc, classItem.MaLopMH, selectedSlot.NgayHoc, periodRange, room);
                    NotificationBLL.NotifyEnrolledStudents(db, classItem.MaLopMH, requestId, message);
                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public static bool CancelRequest(int requestId, string lecturerId, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    YeuCauDayBu request = db.YeuCauDayBus.SingleOrDefault(item =>
                        item.MaYeuCau == requestId && item.LopMonHoc.MaGiangVien == lecturerId);
                    if (request == null)
                    {
                        errorMessage = "Không tìm thấy đợt dạy bù hoặc bạn không có quyền thao tác.";
                        tx.Rollback();
                        return false;
                    }

                    string currentStatus = request.TrangThai;
                    if (currentStatus != "ChoDuyet" && currentStatus != "DangMo")
                    {
                        errorMessage = "Chỉ có thể hủy đợt dạy bù đang ở trạng thái Chờ duyệt hoặc Đang mở.";
                        tx.Rollback();
                        return false;
                    }

                    request.TrangThai = "DaHuy";
                    if (currentStatus == "DangMo")
                    {
                        LopMonHoc classItem = db.LopMonHocs.Single(item => item.MaLopMH == request.MaLopMH);
                        string message = string.Format(
                            "Đợt học bù \"{0}\" của lớp {1} ({2}) đã được giảng viên hủy. Bảng bình chọn đã đóng.",
                            request.TieuDe, classItem.TenMonHoc, classItem.MaLopMH);
                        NotificationBLL.NotifyEnrolledStudents(db, classItem.MaLopMH, requestId, message);
                    }

                    db.SaveChanges();
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}

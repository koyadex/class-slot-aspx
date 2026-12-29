using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using ClassSlot.DAL;
using ClassSlot.Models;

namespace ClassSlot.BLL
{
    public static class AdminBLL
    {
        public static DataTable GetUsers(string roleFilter, string keyword)
        {
            string role = (roleFilter ?? string.Empty).Trim();
            string keywordValue = (keyword ?? string.Empty).Trim();
            string pattern = "%" + keywordValue + "%";

            using (var db = new ClassSlotDbContext())
            {
                var rows = db.NguoiDungs.AsNoTracking()
                    .Where(user => (role == string.Empty || user.VaiTro == role)
                        && (keywordValue == string.Empty
                            || DbFunctions.Like(user.MaND, pattern)
                            || DbFunctions.Like(user.TenDangNhap, pattern)
                            || DbFunctions.Like(user.HoTen, pattern)
                            || DbFunctions.Like(user.Email ?? string.Empty, pattern)))
                    .OrderBy(user => user.VaiTro == "Admin" ? 1 : user.VaiTro == "GiangVien" ? 2 : 3)
                    .ThenBy(user => user.MaND)
                    .Select(user => new
                    {
                        user.MaND,
                        user.TenDangNhap,
                        user.HoTen,
                        user.Email,
                        user.VaiTro,
                        user.TrangThai,
                        user.NgayTao
                    })
                    .ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataRow GetUserById(string userId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var row = db.NguoiDungs.AsNoTracking()
                    .Where(user => user.MaND == userId)
                    .Select(user => new
                    {
                        user.MaND,
                        user.TenDangNhap,
                        user.HoTen,
                        user.Email,
                        user.VaiTro,
                        user.TrangThai,
                        user.NgayTao
                    })
                    .FirstOrDefault();
                return DataTableHelper.ToDataRow(row);
            }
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (db.NguoiDungs.Any(user => user.MaND == userId))
                    {
                        errorMessage = string.Format("Mã người dùng '{0}' đã tồn tại.", userId);
                        tx.Rollback();
                        return false;
                    }
                    if (db.NguoiDungs.Any(user => user.TenDangNhap == username))
                    {
                        errorMessage = string.Format("Tên đăng nhập '{0}' đã tồn tại.", username);
                        tx.Rollback();
                        return false;
                    }

                    db.NguoiDungs.Add(new NguoiDung
                    {
                        MaND = userId,
                        TenDangNhap = username,
                        MatKhau = PasswordHelper.HashPassword(password),
                        HoTen = fullName,
                        Email = string.IsNullOrEmpty(email) ? null : email,
                        VaiTro = role,
                        TrangThai = true,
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
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(role, "Admin", StringComparison.Ordinal))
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    if (db.NguoiDungs.Any(existingUser => existingUser.TenDangNhap == username && existingUser.MaND != userId))
                    {
                        errorMessage = string.Format("Tên đăng nhập '{0}' đã được tài khoản khác sử dụng.", username);
                        tx.Rollback();
                        return false;
                    }

                    NguoiDung user = db.NguoiDungs.SingleOrDefault(item => item.MaND == userId);
                    if (user == null)
                    {
                        errorMessage = "Không tìm thấy người dùng cần cập nhật.";
                        tx.Rollback();
                        return false;
                    }

                    user.TenDangNhap = username;
                    user.HoTen = fullName;
                    user.Email = string.IsNullOrEmpty(email) ? null : email;
                    user.VaiTro = role;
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

        public static bool ToggleUserStatus(string userId, string currentAdminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Không thể tự khóa tài khoản đang đăng nhập.";
                return false;
            }

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    NguoiDung user = db.NguoiDungs.SingleOrDefault(item => item.MaND == userId);
                    if (user == null)
                    {
                        errorMessage = "Không tìm thấy tài khoản.";
                        tx.Rollback();
                        return false;
                    }

                    user.TrangThai = !user.TrangThai;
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    NguoiDung user = db.NguoiDungs.SingleOrDefault(item => item.MaND == userId);
                    if (user == null)
                    {
                        errorMessage = "Không tìm thấy tài khoản.";
                        tx.Rollback();
                        return false;
                    }

                    user.MatKhau = PasswordHelper.HashPassword(newPassword);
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

        public static bool DeleteUserSafe(string userId, string currentAdminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.Equals(userId, currentAdminId, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Không thể xóa tài khoản đang đăng nhập.";
                return false;
            }

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int referenceCount = db.LopMonHocs.Count(x => x.MaGiangVien == userId)
                        + db.ThanhVienLops.Count(x => x.MaSinhVien == userId)
                        + db.YeuCauDayBus.Count(x => x.MaNguoiDuyet == userId)
                        + db.BinhChons.Count(x => x.MaSinhVien == userId)
                        + db.ThongBaos.Count(x => x.MaNguoiNhan == userId);
                    if (referenceCount > 0)
                    {
                        errorMessage = "Tài khoản đã phát sinh dữ liệu liên quan trong hệ thống. Vui lòng dùng chức năng Khóa tài khoản thay cho xóa.";
                        tx.Rollback();
                        return false;
                    }

                    NguoiDung user = db.NguoiDungs.SingleOrDefault(item => item.MaND == userId);
                    if (user == null)
                    {
                        errorMessage = "Không tìm thấy tài khoản cần xóa.";
                        tx.Rollback();
                        return false;
                    }

                    db.NguoiDungs.Remove(user);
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

        public static DataTable GetRequestsByStatus(string statusFilter)
        {
            string status = (statusFilter ?? string.Empty).Trim();
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from request in db.YeuCauDayBus.AsNoTracking()
                            join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                            join lecturer in db.NguoiDungs.AsNoTracking() on classItem.MaGiangVien equals lecturer.MaND
                            join approverItem in db.NguoiDungs.AsNoTracking() on request.MaNguoiDuyet equals approverItem.MaND into approvers
                            from approver in approvers.DefaultIfEmpty()
                            where status == string.Empty || request.TrangThai == status
                            orderby (request.TrangThai == "ChoDuyet" ? 1 : request.TrangThai == "DangMo" ? 2
                                : request.TrangThai == "DaChot" ? 3 : request.TrangThai == "TuChoi" ? 4 : 5),
                                request.NgayTao descending
                            select new
                            {
                                request.MaYeuCau,
                                request.MaLopMH,
                                classItem.TenMonHoc,
                                classItem.HocKy,
                                classItem.NamHoc,
                                classItem.MaGiangVien,
                                TenGiangVien = lecturer.HoTen,
                                request.TieuDe,
                                request.LyDoNghi,
                                request.PhongHoc,
                                request.TrangThai,
                                request.LyDoTuChoi,
                                request.MaNguoiDuyet,
                                TenNguoiDuyet = approver == null ? null : approver.HoTen,
                                request.NgayTao,
                                request.NgayDuyet,
                                request.NgayChot,
                                SoKhungGio = request.KhungGios.Count()
                            }).ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataRow GetRequestDetail(int requestId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var row = (from request in db.YeuCauDayBus.AsNoTracking()
                           join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                           join lecturer in db.NguoiDungs.AsNoTracking() on classItem.MaGiangVien equals lecturer.MaND
                           join approverItem in db.NguoiDungs.AsNoTracking() on request.MaNguoiDuyet equals approverItem.MaND into approvers
                           from approver in approvers.DefaultIfEmpty()
                           where request.MaYeuCau == requestId
                           select new
                           {
                               request.MaYeuCau,
                               request.MaLopMH,
                               classItem.TenMonHoc,
                               classItem.HocKy,
                               classItem.NamHoc,
                               classItem.MaGiangVien,
                               TenGiangVien = lecturer.HoTen,
                               request.TieuDe,
                               request.LyDoNghi,
                               request.PhongHoc,
                               request.TrangThai,
                               request.LyDoTuChoi,
                               request.MaNguoiDuyet,
                               TenNguoiDuyet = approver == null ? null : approver.HoTen,
                               request.NgayTao,
                               request.NgayDuyet,
                               request.NgayChot
                           }).FirstOrDefault();
                return DataTableHelper.ToDataRow(row);
            }
        }

        public static DataTable GetRequestSlots(int requestId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = db.KhungGioDeXuats.AsNoTracking()
                    .Where(slot => slot.MaYeuCau == requestId)
                    .OrderBy(slot => slot.NgayHoc)
                    .ThenBy(slot => slot.TietBatDau)
                    .Select(slot => new
                    {
                        slot.MaKhungGio,
                        slot.MaYeuCau,
                        slot.NgayHoc,
                        slot.TietBatDau,
                        slot.TietKetThuc,
                        slot.LaKhungGioChot
                    })
                    .ToList();
                return DataTableHelper.ToDataTable(rows);
            }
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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    YeuCauDayBu request = db.YeuCauDayBus.SingleOrDefault(x => x.MaYeuCau == requestId);
                    if (request == null)
                    {
                        errorMessage = "Không tìm thấy yêu cầu dạy bù.";
                        tx.Rollback();
                        return false;
                    }
                    if (request.TrangThai != "ChoDuyet")
                    {
                        errorMessage = "Chỉ có thể duyệt các yêu cầu đang ở trạng thái Chờ duyệt.";
                        tx.Rollback();
                        return false;
                    }

                    LopMonHoc classItem = db.LopMonHocs.Single(x => x.MaLopMH == request.MaLopMH);
                    string lecturerId = classItem.MaGiangVien;
                    string studentMessage = string.Format(
                        "Lớp {0} ({1}) vừa mở bảng chọn lịch học bù. Phòng dự kiến: {2}.",
                        classItem.TenMonHoc, classItem.MaLopMH, room);
                    string lecturerMessage = string.Format(
                        "Yêu cầu dạy bù lớp {0} ({1}) đã được duyệt. Phòng học: {2}. Bảng bình chọn đang mở.",
                        classItem.TenMonHoc, classItem.MaLopMH, room);

                    request.TrangThai = "DangMo";
                    request.PhongHoc = room;
                    request.LyDoTuChoi = null;
                    request.MaNguoiDuyet = adminId;
                    request.NgayDuyet = DateTime.Now;
                    NotificationBLL.CreateNotification(db, lecturerId, requestId, lecturerMessage);
                    NotificationBLL.NotifyEnrolledStudents(db, classItem.MaLopMH, requestId, studentMessage);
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

        public static bool RejectRequest(int requestId, string reason, string adminId, out string errorMessage)
        {
            errorMessage = string.Empty;
            reason = (reason ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(reason) || reason.Length > 500)
            {
                errorMessage = "Vui lòng nhập lý do từ chối (tối đa 500 ký tự).";
                return false;
            }

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    YeuCauDayBu request = db.YeuCauDayBus.SingleOrDefault(x => x.MaYeuCau == requestId);
                    if (request == null)
                    {
                        errorMessage = "Không tìm thấy yêu cầu dạy bù.";
                        tx.Rollback();
                        return false;
                    }
                    if (request.TrangThai != "ChoDuyet")
                    {
                        errorMessage = "Chỉ có thể từ chối các yêu cầu đang ở trạng thái Chờ duyệt.";
                        tx.Rollback();
                        return false;
                    }

                    LopMonHoc classItem = db.LopMonHocs.Single(x => x.MaLopMH == request.MaLopMH);
                    string lecturerMessage = string.Format(
                        "Yêu cầu dạy bù lớp {0} ({1}) bị từ chối. Lý do: {2}",
                        classItem.TenMonHoc, classItem.MaLopMH, reason);
                    request.TrangThai = "TuChoi";
                    request.LyDoTuChoi = reason;
                    request.MaNguoiDuyet = adminId;
                    request.NgayDuyet = DateTime.Now;
                    NotificationBLL.CreateNotification(db, classItem.MaGiangVien, requestId, lecturerMessage);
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

        public static DataTable GetAcademicYears()
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = db.LopMonHocs.AsNoTracking()
                    .Select(classItem => classItem.NamHoc)
                    .Distinct()
                    .OrderByDescending(year => year)
                    .Select(year => new { NamHoc = year })
                    .ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataRow GetStatusSummary(int? semester, string academicYear)
        {
            string year = (academicYear ?? string.Empty).Trim();
            using (var db = new ClassSlotDbContext())
            {
                var requests = from request in db.YeuCauDayBus.AsNoTracking()
                               join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                               where (!semester.HasValue || classItem.HocKy == semester.Value)
                                     && (year == string.Empty || classItem.NamHoc == year)
                               select request;
                var summary = requests.GroupBy(item => 1).Select(group => new
                {
                    TongDot = group.Count(),
                    SoChoDuyet = group.Count(item => item.TrangThai == "ChoDuyet"),
                    SoDangMo = group.Count(item => item.TrangThai == "DangMo"),
                    SoDaChot = group.Count(item => item.TrangThai == "DaChot"),
                    SoTuChoi = group.Count(item => item.TrangThai == "TuChoi"),
                    SoDaHuy = group.Count(item => item.TrangThai == "DaHuy")
                }).FirstOrDefault();

                if (summary == null)
                {
                    return DataTableHelper.ToDataRow(new
                    {
                        TongDot = 0,
                        SoChoDuyet = 0,
                        SoDangMo = 0,
                        SoDaChot = 0,
                        SoTuChoi = 0,
                        SoDaHuy = 0
                    });
                }
                return DataTableHelper.ToDataRow(summary);
            }
        }

        public static DataTable GetStatsByLecturer(int? semester, string academicYear)
        {
            string year = (academicYear ?? string.Empty).Trim();
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from lecturer in db.NguoiDungs.AsNoTracking()
                            where lecturer.VaiTro == "GiangVien"
                            let classes = db.LopMonHocs.Where(classItem => classItem.MaGiangVien == lecturer.MaND
                                && (!semester.HasValue || classItem.HocKy == semester.Value)
                                && (year == string.Empty || classItem.NamHoc == year))
                            let requests = db.YeuCauDayBus.Where(request => classes.Any(classItem => classItem.MaLopMH == request.MaLopMH))
                            orderby requests.Count() descending, lecturer.MaND ascending
                            select new
                            {
                                MaGiangVien = lecturer.MaND,
                                TenGiangVien = lecturer.HoTen,
                                SoLopPhuTrach = classes.Count(),
                                TongDot = requests.Count(),
                                SoChoDuyet = requests.Count(item => item.TrangThai == "ChoDuyet"),
                                SoDangMo = requests.Count(item => item.TrangThai == "DangMo"),
                                SoDaChot = requests.Count(item => item.TrangThai == "DaChot"),
                                SoTuChoi = requests.Count(item => item.TrangThai == "TuChoi"),
                                SoDaHuy = requests.Count(item => item.TrangThai == "DaHuy")
                            }).ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static DataTable GetStatsBySemester(int? semester, string academicYear)
        {
            string year = (academicYear ?? string.Empty).Trim();
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from classItem in db.LopMonHocs.AsNoTracking()
                            where (!semester.HasValue || classItem.HocKy == semester.Value)
                                  && (year == string.Empty || classItem.NamHoc == year)
                            join requestItem in db.YeuCauDayBus.AsNoTracking() on classItem.MaLopMH equals requestItem.MaLopMH into requests
                            from request in requests.DefaultIfEmpty()
                            group new { classItem, request } by new { classItem.NamHoc, classItem.HocKy } into groupRows
                            orderby groupRows.Key.NamHoc descending, groupRows.Key.HocKy descending
                            select new
                            {
                                groupRows.Key.NamHoc,
                                groupRows.Key.HocKy,
                                SoLopMonHoc = groupRows.Select(item => item.classItem.MaLopMH).Distinct().Count(),
                                TongDot = groupRows.Count(item => item.request != null),
                                SoChoDuyet = groupRows.Count(item => item.request != null && item.request.TrangThai == "ChoDuyet"),
                                SoDangMo = groupRows.Count(item => item.request != null && item.request.TrangThai == "DangMo"),
                                SoDaChot = groupRows.Count(item => item.request != null && item.request.TrangThai == "DaChot"),
                                SoTuChoi = groupRows.Count(item => item.request != null && item.request.TrangThai == "TuChoi"),
                                SoDaHuy = groupRows.Count(item => item.request != null && item.request.TrangThai == "DaHuy")
                            }).ToList();
                return DataTableHelper.ToDataTable(rows);
            }
        }

        private static bool IsValidRole(string role)
        {
            return string.Equals(role, "Admin", StringComparison.Ordinal)
                || string.Equals(role, "GiangVien", StringComparison.Ordinal)
                || string.Equals(role, "SinhVien", StringComparison.Ordinal);
        }
    }
}

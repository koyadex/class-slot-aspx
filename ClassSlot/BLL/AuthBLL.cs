using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using ClassSlot.DAL;
using ClassSlot.Models;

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

            using (var db = new ClassSlotDbContext())
            {
                NguoiDung account = db.NguoiDungs.AsNoTracking()
                    .SingleOrDefault(x => x.TenDangNhap == username.Trim());
                if (account == null)
                {
                    errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                    return false;
                }
                if (!account.TrangThai)
                {
                    errorMessage = "Tài khoản này đã bị khóa. Vui lòng liên hệ quản trị viên.";
                    return false;
                }
                if (!PasswordHelper.VerifyPassword(password, account.MatKhau))
                {
                    errorMessage = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                    return false;
                }

                user = new UserSessionInfo
                {
                    UserId = account.MaND,
                    Username = account.TenDangNhap,
                    FullName = account.HoTen,
                    Email = account.Email ?? string.Empty,
                    Role = account.VaiTro,
                    Avatar = account.Avatar ?? string.Empty
                };
                return true;
            }
        }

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

            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    NguoiDung account = db.NguoiDungs.SingleOrDefault(x => x.MaND == userId && x.TrangThai);
                    if (account == null)
                    {
                        errorMessage = "Không tìm thấy tài khoản hoặc tài khoản đang bị khóa.";
                        tx.Rollback();
                        return false;
                    }
                    if (!PasswordHelper.VerifyPassword(currentPassword, account.MatKhau))
                    {
                        errorMessage = "Mật khẩu hiện tại không chính xác.";
                        tx.Rollback();
                        return false;
                    }

                    account.MatKhau = PasswordHelper.HashPassword(newPassword);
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

            using (var db = new ClassSlotDbContext())
            {
                NguoiDung account = db.NguoiDungs.SingleOrDefault(x => x.MaND == userId);
                if (account == null)
                {
                    errorMessage = "Không tìm thấy tài khoản.";
                    return false;
                }

                account.Avatar = string.IsNullOrEmpty(avatarValue) ? null : avatarValue;
                db.SaveChanges();
                return true;
            }
        }

        public static string GetAvatar(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return string.Empty;

            using (var db = new ClassSlotDbContext())
            {
                return db.NguoiDungs.AsNoTracking()
                    .Where(x => x.MaND == userId)
                    .Select(x => x.Avatar)
                    .FirstOrDefault() ?? string.Empty;
            }
        }

        public static DashboardMetrics GetDashboardMetrics(string userId, string role)
        {
            var metrics = new DashboardMetrics();
            using (var db = new ClassSlotDbContext())
            {
                if (role == "Admin")
                {
                    metrics.Card1Title = "Yêu cầu chờ duyệt";
                    metrics.Card1Count = db.YeuCauDayBus.Count(x => x.TrangThai == "ChoDuyet");
                    metrics.Card2Title = "Bảng chọn đang mở";
                    metrics.Card2Count = db.YeuCauDayBus.Count(x => x.TrangThai == "DangMo");
                    metrics.Card3Title = "Đợt đã chốt lịch";
                    metrics.Card3Count = db.YeuCauDayBus.Count(x => x.TrangThai == "DaChot");

                    var rows = (from request in db.YeuCauDayBus.AsNoTracking()
                                join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                                join lecturer in db.NguoiDungs.AsNoTracking() on classItem.MaGiangVien equals lecturer.MaND
                                orderby (request.TrangThai == "ChoDuyet" ? 0 : 1), request.NgayTao descending
                                select new
                                {
                                    request.MaYeuCau,
                                    request.MaLopMH,
                                    classItem.TenMonHoc,
                                    TenGiangVien = lecturer.HoTen,
                                    request.TieuDe,
                                    request.PhongHoc,
                                    request.TrangThai,
                                    request.NgayTao
                                }).Take(8).ToList();
                    metrics.RecentItems = DataTableHelper.ToDataTable(rows);
                }
                else if (role == "GiangVien")
                {
                    metrics.Card1Title = "Lớp môn học phụ trách";
                    metrics.Card1Count = db.LopMonHocs.Count(x => x.MaGiangVien == userId);
                    metrics.Card2Title = "Yêu cầu SV xin vào lớp";
                    metrics.Card2Count = (from member in db.ThanhVienLops
                                          join classItem in db.LopMonHocs on member.MaLopMH equals classItem.MaLopMH
                                          where classItem.MaGiangVien == userId && member.TrangThai == "ChoDuyet"
                                          select member).Count();
                    metrics.Card3Title = "Bảng chọn đang mở";
                    metrics.Card3Count = (from request in db.YeuCauDayBus
                                          join classItem in db.LopMonHocs on request.MaLopMH equals classItem.MaLopMH
                                          where classItem.MaGiangVien == userId && request.TrangThai == "DangMo"
                                          select request).Count();

                    var rows = (from request in db.YeuCauDayBus.AsNoTracking()
                                join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                                where classItem.MaGiangVien == userId
                                orderby request.NgayTao descending
                                select new
                                {
                                    request.MaYeuCau,
                                    request.MaLopMH,
                                    classItem.TenMonHoc,
                                    request.TieuDe,
                                    request.PhongHoc,
                                    request.TrangThai,
                                    request.NgayTao
                                }).Take(8).ToList();
                    metrics.RecentItems = DataTableHelper.ToDataTable(rows);
                }
                else
                {
                    metrics.Card1Title = "Lớp môn học đã tham gia";
                    metrics.Card1Count = db.ThanhVienLops.Count(x =>
                        x.MaSinhVien == userId && x.TrangThai == "DaThamGia");
                    metrics.Card2Title = "Bảng chọn đang mở";
                    metrics.Card2Count = (from request in db.YeuCauDayBus
                                          join member in db.ThanhVienLops on request.MaLopMH equals member.MaLopMH
                                          where member.MaSinhVien == userId && member.TrangThai == "DaThamGia"
                                                && request.TrangThai == "DangMo"
                                          select request).Count();
                    metrics.Card3Title = "Lịch học bù đã chốt";
                    metrics.Card3Count = (from request in db.YeuCauDayBus
                                          join member in db.ThanhVienLops on request.MaLopMH equals member.MaLopMH
                                          where member.MaSinhVien == userId && member.TrangThai == "DaThamGia"
                                                && request.TrangThai == "DaChot"
                                          select request).Count();

                    var rows = (from request in db.YeuCauDayBus.AsNoTracking()
                                join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                                join member in db.ThanhVienLops.AsNoTracking() on request.MaLopMH equals member.MaLopMH
                                where member.MaSinhVien == userId && member.TrangThai == "DaThamGia"
                                      && (request.TrangThai == "DangMo" || request.TrangThai == "DaChot" || request.TrangThai == "DaHuy")
                                orderby (request.TrangThai == "DangMo" ? 0 : request.TrangThai == "DaChot" ? 1 : 2),
                                    request.NgayTao descending
                                select new
                                {
                                    request.MaYeuCau,
                                    request.MaLopMH,
                                    classItem.TenMonHoc,
                                    request.TieuDe,
                                    request.PhongHoc,
                                    request.TrangThai,
                                    request.NgayTao
                                }).Take(8).ToList();
                    metrics.RecentItems = DataTableHelper.ToDataTable(rows);
                }
            }

            return metrics;
        }
    }
}

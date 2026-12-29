using System;
using System.Data;
using System.Linq;
using ClassSlot.DAL;
using ClassSlot.Models;

namespace ClassSlot.BLL
{
    public static class NotificationBLL
    {
        public static DataTable GetNotificationsByUser(string userId, int top = 20)
        {
            if (top < 0) throw new ArgumentOutOfRangeException("top");

            using (var db = new ClassSlotDbContext())
            {
                var rows = (from notification in db.ThongBaos.AsNoTracking()
                            where notification.MaNguoiNhan == userId
                            orderby notification.DaDoc, notification.NgayTao descending
                            select new
                            {
                                notification.MaThongBao,
                                notification.MaYeuCau,
                                notification.NoiDung,
                                notification.DaDoc,
                                notification.NgayTao,
                                TrangThaiYeuCau = notification.YeuCauDayBu == null ? null : notification.YeuCauDayBu.TrangThai,
                                MaLopMH = notification.YeuCauDayBu == null ? null : notification.YeuCauDayBu.MaLopMH
                            }).Take(top).ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static int GetUnreadCount(string userId)
        {
            using (var db = new ClassSlotDbContext())
            {
                return db.ThongBaos.Count(x => x.MaNguoiNhan == userId && !x.DaDoc);
            }
        }

        public static void MarkAsRead(int notificationId, string userId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var notification = db.ThongBaos.SingleOrDefault(x =>
                    x.MaThongBao == notificationId && x.MaNguoiNhan == userId);
                if (notification == null) return;

                notification.DaDoc = true;
                db.SaveChanges();
            }
        }

        public static void MarkAllAsRead(string userId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var notifications = db.ThongBaos.Where(x => x.MaNguoiNhan == userId && !x.DaDoc).ToList();
                foreach (ThongBao notification in notifications)
                {
                    notification.DaDoc = true;
                }
                if (notifications.Count > 0) db.SaveChanges();
            }
        }

        public static void CreateNotification(ClassSlotDbContext db, string recipientId, int? requestId, string content)
        {
            if (db == null) throw new ArgumentNullException("db");

            db.ThongBaos.Add(new ThongBao
            {
                MaNguoiNhan = recipientId,
                MaYeuCau = requestId,
                NoiDung = content,
                DaDoc = false,
                NgayTao = DateTime.Now
            });
        }

        public static void NotifyEnrolledStudents(ClassSlotDbContext db, string classId, int requestId, string content)
        {
            if (db == null) throw new ArgumentNullException("db");

            var recipientIds = db.ThanhVienLops.AsNoTracking()
                .Where(x => x.MaLopMH == classId && x.TrangThai == "DaThamGia")
                .Select(x => x.MaSinhVien)
                .ToList();

            db.ThongBaos.AddRange(recipientIds.Select(recipientId => new ThongBao
            {
                MaNguoiNhan = recipientId,
                MaYeuCau = requestId,
                NoiDung = content,
                DaDoc = false,
                NgayTao = DateTime.Now
            }));
        }
    }
}

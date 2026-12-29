using System;
using System.Collections.Generic;
using System.Linq;
using ClassSlot.DAL;
using System.Data.Entity;

namespace ClassSlot.BLL
{
    // Mô hình một khung giờ dạy bù (dùng cho kiểm tra chồng lấn và hiển thị lưới bận)
    public class TimeSlotItem
    {
        public DateTime StudyDate { get; set; }
        public int StartPeriod { get; set; }
        public int EndPeriod { get; set; }
        public int RequestId { get; set; }
        public string ClassId { get; set; }
        public string SubjectName { get; set; }
        public string RequestTitle { get; set; }
        public string Status { get; set; }
    }

    // Giải thuật kiểm tra chồng lấn khoảng tiết (Interval Overlap Detection) cho giảng viên
    public static class OverlapChecker
    {
        // Hai khoảng tiết [startA, endA] và [startB, endB] cùng ngày dẫm chân lên nhau khi thỏa bất đẳng thức
        public static bool IsOverlap(int startA, int endA, int startB, int endB)
        {
            return startA <= endB && endA >= startB;
        }

        // Lấy danh sách khung giờ đang bận của giảng viên trên tất cả các lớp phụ trách:
        // - Mọi khung giờ của yêu cầu ở trạng thái ChoDuyet, DangMo
        // - Chỉ khung giờ đã chốt (LaKhungGioChot = 1) của yêu cầu ở trạng thái DaChot
        public static List<TimeSlotItem> GetBusySlotsForLecturer(string lecturerId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new ClassSlotDbContext())
            {
                var query = from slot in db.KhungGioDeXuats.AsNoTracking()
                            join request in db.YeuCauDayBus.AsNoTracking() on slot.MaYeuCau equals request.MaYeuCau
                            join classItem in db.LopMonHocs.AsNoTracking() on request.MaLopMH equals classItem.MaLopMH
                            where classItem.MaGiangVien == lecturerId
                                  && (request.TrangThai == "ChoDuyet" || request.TrangThai == "DangMo"
                                      || (request.TrangThai == "DaChot" && slot.LaKhungGioChot))
                            select new
                            {
                                slot.NgayHoc,
                                slot.TietBatDau,
                                slot.TietKetThuc,
                                request.MaYeuCau,
                                request.MaLopMH,
                                classItem.TenMonHoc,
                                request.TieuDe,
                                request.TrangThai
                            };

                if (fromDate.HasValue)
                {
                    DateTime startDate = fromDate.Value.Date;
                    query = query.Where(slot => slot.NgayHoc >= startDate);
                }
                if (toDate.HasValue)
                {
                    DateTime endDate = toDate.Value.Date;
                    query = query.Where(slot => slot.NgayHoc <= endDate);
                }

                return query.OrderBy(slot => slot.NgayHoc)
                    .ThenBy(slot => slot.TietBatDau)
                    .ToList()
                    .Select(slot => new TimeSlotItem
                    {
                        StudyDate = slot.NgayHoc.Date,
                        StartPeriod = slot.TietBatDau,
                        EndPeriod = slot.TietKetThuc,
                        RequestId = slot.MaYeuCau,
                        ClassId = slot.MaLopMH,
                        SubjectName = slot.TenMonHoc,
                        RequestTitle = slot.TieuDe,
                        Status = slot.TrangThai
                    })
                    .ToList();
            }
        }

        // Tạo từ điển tra cứu O(1) theo khóa "yyyy-MM-dd|tiet" để tô xám (disable) ô bận trên lưới tuần 16 tiết
        public static Dictionary<string, TimeSlotItem> GetBusyPeriodMap(string lecturerId, DateTime weekStart, DateTime weekEnd)
        {
            var map = new Dictionary<string, TimeSlotItem>(StringComparer.Ordinal);
            var busySlots = GetBusySlotsForLecturer(lecturerId, weekStart.Date, weekEnd.Date);

            foreach (var slot in busySlots)
            {
                string dateKey = slot.StudyDate.ToString("yyyy-MM-dd");
                for (int p = slot.StartPeriod; p <= slot.EndPeriod; p++)
                {
                    string key = dateKey + "|" + p;
                    if (!map.ContainsKey(key))
                    {
                        map[key] = slot;
                    }
                }
            }

            return map;
        }

        // Kiểm tra toàn bộ khung giờ đề xuất ở Backend (hợp lệ biên, tự trùng nội bộ, và trùng lịch bận trong CSDL)
        public static bool ValidateProposedSlots(string lecturerId, IList<TimeSlotItem> proposedSlots, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (proposedSlots == null || proposedSlots.Count == 0)
            {
                errorMessage = "Vui lòng chọn ít nhất một khung giờ rảnh để đề xuất.";
                return false;
            }

            DateTime today = DateTime.Today;
            for (int i = 0; i < proposedSlots.Count; i++)
            {
                var slot = proposedSlots[i];
                if (slot.StudyDate.Date < today)
                {
                    errorMessage = string.Format("Ngày học {0:dd/MM/yyyy} không được nhỏ hơn ngày hiện tại.", slot.StudyDate);
                    return false;
                }

                if (slot.StartPeriod < PeriodHelper.MinPeriod || slot.EndPeriod > PeriodHelper.MaxPeriod || slot.StartPeriod > slot.EndPeriod)
                {
                    errorMessage = string.Format("Khung giờ ngày {0:dd/MM/yyyy} có tiết không hợp lệ (chỉ chấp nhận từ tiết {1} đến {2}).",
                        slot.StudyDate, PeriodHelper.MinPeriod, PeriodHelper.MaxPeriod);
                    return false;
                }
            }

            // Kiểm tra tự chồng lấn nội bộ giữa các khung giờ trong cùng một lần gửi
            for (int i = 0; i < proposedSlots.Count; i++)
            {
                for (int j = i + 1; j < proposedSlots.Count; j++)
                {
                    var a = proposedSlots[i];
                    var b = proposedSlots[j];
                    if (a.StudyDate.Date == b.StudyDate.Date && IsOverlap(a.StartPeriod, a.EndPeriod, b.StartPeriod, b.EndPeriod))
                    {
                        errorMessage = string.Format(
                            "Các khung giờ bạn vừa chọn bị chồng lấn nhau vào ngày {0:dd/MM/yyyy} (Tiết {1}-{2} và Tiết {3}-{4}).",
                            a.StudyDate, a.StartPeriod, a.EndPeriod, b.StartPeriod, b.EndPeriod);
                        return false;
                    }
                }
            }

            // Kiểm tra chồng lấn với các khung giờ đang hiệu lực trong SQL Server
            DateTime minDate = proposedSlots.Min(s => s.StudyDate.Date);
            DateTime maxDate = proposedSlots.Max(s => s.StudyDate.Date);
            var busySlots = GetBusySlotsForLecturer(lecturerId, minDate, maxDate);

            foreach (var proposed in proposedSlots)
            {
                foreach (var busy in busySlots)
                {
                    if (proposed.StudyDate.Date == busy.StudyDate.Date &&
                        IsOverlap(proposed.StartPeriod, proposed.EndPeriod, busy.StartPeriod, busy.EndPeriod))
                    {
                        errorMessage = string.Format(
                            "Khung giờ ngày {0:dd/MM/yyyy} (Tiết {1}-{2}) bị trùng với lịch dạy bù của lớp {3} ({4}, Tiết {5}-{6}).",
                            proposed.StudyDate, proposed.StartPeriod, proposed.EndPeriod,
                            busy.ClassId, busy.Status, busy.StartPeriod, busy.EndPeriod);
                        return false;
                    }
                }
            }

            return true;
        }
    }
}

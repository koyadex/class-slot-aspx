using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassSlot.BLL
{
    // Thông tin chi tiết từng tiết học theo khung 16 tiết/ngày của Trường ĐH Đồng Tháp
    public class PeriodInfo
    {
        public int Period { get; set; }
        public string SessionCode { get; set; }
        public string SessionLabel { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Note { get; set; }
    }

    // Khoảng tiết đã được gom liên tiếp trong cùng một buổi
    public class PeriodRange
    {
        public DateTime StudyDate { get; set; }
        public int StartPeriod { get; set; }
        public int EndPeriod { get; set; }
    }

    public static class PeriodHelper
    {
        public const int MinPeriod = 1;
        public const int MaxPeriod = 16;

        private static readonly List<PeriodInfo> _periods = new List<PeriodInfo>
        {
            // Buổi Sáng: Tiết 1 - 6
            new PeriodInfo { Period = 1,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "07:00", EndTime = "07:50", Note = "" },
            new PeriodInfo { Period = 2,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "07:50", EndTime = "08:40", Note = "" },
            new PeriodInfo { Period = 3,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "08:45", EndTime = "09:35", Note = "" },
            new PeriodInfo { Period = 4,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "09:40", EndTime = "10:30", Note = "" },
            new PeriodInfo { Period = 5,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "10:30", EndTime = "11:20", Note = "" },
            new PeriodInfo { Period = 6,  SessionCode = "Sang",  SessionLabel = "Sáng",  StartTime = "11:20", EndTime = "12:10", Note = "Phát sinh khi cần thiết" },

            // Buổi Chiều: Tiết 7 - 11
            new PeriodInfo { Period = 7,  SessionCode = "Chieu", SessionLabel = "Chiều", StartTime = "13:00", EndTime = "13:50", Note = "" },
            new PeriodInfo { Period = 8,  SessionCode = "Chieu", SessionLabel = "Chiều", StartTime = "13:50", EndTime = "14:40", Note = "" },
            new PeriodInfo { Period = 9,  SessionCode = "Chieu", SessionLabel = "Chiều", StartTime = "14:45", EndTime = "15:35", Note = "" },
            new PeriodInfo { Period = 10, SessionCode = "Chieu", SessionLabel = "Chiều", StartTime = "15:40", EndTime = "16:30", Note = "" },
            new PeriodInfo { Period = 11, SessionCode = "Chieu", SessionLabel = "Chiều", StartTime = "16:30", EndTime = "17:20", Note = "" },

            // Buổi Tối: Tiết 12 - 16
            new PeriodInfo { Period = 12, SessionCode = "Toi",   SessionLabel = "Tối",   StartTime = "17:30", EndTime = "18:20", Note = "" },
            new PeriodInfo { Period = 13, SessionCode = "Toi",   SessionLabel = "Tối",   StartTime = "18:20", EndTime = "19:10", Note = "" },
            new PeriodInfo { Period = 14, SessionCode = "Toi",   SessionLabel = "Tối",   StartTime = "19:10", EndTime = "20:00", Note = "" },
            new PeriodInfo { Period = 15, SessionCode = "Toi",   SessionLabel = "Tối",   StartTime = "20:00", EndTime = "20:50", Note = "Phát sinh khi cần thiết" },
            new PeriodInfo { Period = 16, SessionCode = "Toi",   SessionLabel = "Tối",   StartTime = "20:50", EndTime = "21:40", Note = "Phát sinh khi cần thiết" }
        };

        public static IReadOnlyList<PeriodInfo> GetAllPeriods()
        {
            return _periods;
        }

        public static PeriodInfo GetPeriod(int period)
        {
            return _periods.FirstOrDefault(p => p.Period == period);
        }

        public static string GetSessionCode(int period)
        {
            var info = GetPeriod(period);
            return info != null ? info.SessionCode : "";
        }

        public static string GetSessionLabel(int period)
        {
            var info = GetPeriod(period);
            return info != null ? info.SessionLabel : "";
        }

        public static string FormatPeriodRange(int startPeriod, int endPeriod)
        {
            var start = GetPeriod(startPeriod);
            var end = GetPeriod(endPeriod);
            if (start == null || end == null)
            {
                return string.Format("Tiết {0} - {1}", startPeriod, endPeriod);
            }

            string sessionText = start.SessionLabel == end.SessionLabel
                ? start.SessionLabel
                : string.Format("{0} - {1}", start.SessionLabel, end.SessionLabel);

            return string.Format("Tiết {0} - {1} ({2} - {3}, {4})",
                startPeriod, endPeriod, start.StartTime, end.EndTime, sessionText);
        }

        // Gom các tiết được chọn trên lưới thành các khoảng liên tiếp, tự tách theo buổi (Sáng/Chiều/Tối)
        public static List<PeriodRange> GroupSelectedPeriodsBySession(DateTime studyDate, IEnumerable<int> selectedPeriods)
        {
            var result = new List<PeriodRange>();
            if (selectedPeriods == null) return result;

            var sorted = selectedPeriods
                .Where(p => p >= MinPeriod && p <= MaxPeriod)
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            if (sorted.Count == 0) return result;

            int rangeStart = sorted[0];
            int prev = sorted[0];
            string prevSession = GetSessionCode(prev);

            for (int i = 1; i < sorted.Count; i++)
            {
                int current = sorted[i];
                string currentSession = GetSessionCode(current);

                // Tách khoảng mới nếu không liên tiếp hoặc nhảy sang buổi khác (tránh xuyên giờ nghỉ trưa/tối)
                if (current != prev + 1 || !string.Equals(currentSession, prevSession, StringComparison.Ordinal))
                {
                    result.Add(new PeriodRange
                    {
                        StudyDate = studyDate.Date,
                        StartPeriod = rangeStart,
                        EndPeriod = prev
                    });
                    rangeStart = current;
                }

                prev = current;
                prevSession = currentSession;
            }

            result.Add(new PeriodRange
            {
                StudyDate = studyDate.Date,
                StartPeriod = rangeStart,
                EndPeriod = prev
            });

            return result;
        }
    }
}

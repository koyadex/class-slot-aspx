using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_TaoYeuCau : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        private DateTime CurrentWeekStart
        {
            get
            {
                if (ViewState["CurrentWeekStart"] != null)
                {
                    return (DateTime)ViewState["CurrentWeekStart"];
                }
                return GetMondayOfWeek(DateTime.Today);
            }
            set { ViewState["CurrentWeekStart"] = value.Date; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CurrentWeekStart = GetMondayOfWeek(DateTime.Today);
                BindClasses();
                RenderWeeklyGrid();
            }
        }

        private void BindClasses()
        {
            DataTable dt = LecturerBLL.GetClassesByLecturer(CurrentUserId);
            bool hasClasses = dt.Rows.Count > 0;
            pnlNoClassWarning.Visible = !hasClasses;
            pnlFormContent.Visible = hasClasses;

            ddlLopMonHoc.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                string id = Convert.ToString(row["MaLopMH"]);
                string name = Convert.ToString(row["TenMonHoc"]);
                string text = string.Format("{0} — {1} (HK{2} {3})", id, name, row["HocKy"], row["NamHoc"]);
                ddlLopMonHoc.Items.Add(new ListItem(text, id));
            }
        }

        private void RenderWeeklyGrid()
        {
            DateTime weekStart = CurrentWeekStart;
            DateTime weekEnd = weekStart.AddDays(6);
            DateTime today = DateTime.Today;

            lblWeekRange.Text = string.Format("{0:dd/MM/yyyy} &rarr; {1:dd/MM/yyyy}", weekStart, weekEnd);

            // Lấy bản đồ ô bận O(1) từ OverlapChecker để tô xám (disable) trực tiếp trên lưới
            Dictionary<string, TimeSlotItem> busyMap = OverlapChecker.GetBusyPeriodMap(CurrentUserId, weekStart, weekEnd);

            // Hiển thị tóm tắt ngắn các lịch bận sắp tới của giảng viên để dễ quan sát chuyển tuần
            List<TimeSlotItem> upcomingBusy = OverlapChecker.GetBusySlotsForLecturer(CurrentUserId, today, null);
            if (upcomingBusy.Count > 0)
            {
                pnlBusyHint.Visible = true;
                var summaries = upcomingBusy.Take(6).Select(s =>
                    string.Format("{0:dd/MM} (Tiết {1}-{2}, {3})", s.StudyDate, s.StartPeriod, s.EndPeriod, s.ClassId));
                string extra = upcomingBusy.Count > 6 ? string.Format(" (+{0} khung khác)", upcomingBusy.Count - 6) : "";
                lblBusyHint.Text = Server.HtmlEncode(string.Join("; ", summaries) + extra);
            }
            else
            {
                pnlBusyHint.Visible = false;
            }

            // Đọc các ô đã chọn từ HiddenField để giữ nguyên trạng thái khi chuyển tuần
            var selectedKeys = ParseSelectedKeys(hfSelectedCells.Value);

            var sb = new StringBuilder(8192);
            sb.Append("<table class=\"table table-bordered schedule-grid mb-0\">");
            sb.Append("<thead class=\"table-light\"><tr>");
            sb.Append("<th class=\"period-col\">Tiết / Giờ</th>");

            string[] dayNames = { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ Nhật" };
            for (int d = 0; d < 7; d++)
            {
                DateTime colDate = weekStart.AddDays(d);
                string todayCls = colDate == today ? " table-primary" : "";
                sb.AppendFormat("<th class=\"{0}\"><div>{1}</div><div class=\"small fw-normal text-muted\">{2:dd/MM}</div></th>",
                    todayCls, dayNames[d], colDate);
            }
            sb.Append("</tr></thead><tbody>");

            string currentSession = "";
            foreach (var pInfo in PeriodHelper.GetAllPeriods())
            {
                if (pInfo.SessionCode != currentSession)
                {
                    currentSession = pInfo.SessionCode;
                    string sessionHeading = currentSession == "Sang"
                        ? "BUỔI SÁNG (Tiết 1 - 6)"
                        : (currentSession == "Chieu" ? "BUỔI CHIỀU (Tiết 7 - 11)" : "BUỔI TỐI (Tiết 12 - 16)");
                    sb.AppendFormat("<tr class=\"session-row\"><td colspan=\"8\">{0}</td></tr>", sessionHeading);
                }

                sb.Append("<tr>");
                string optStar = string.IsNullOrEmpty(pInfo.Note)
                    ? ""
                    : string.Format(" <span class=\"text-warning fw-bold\" title=\"{0}\">*</span>", HttpUtility.HtmlAttributeEncode(pInfo.Note));

                sb.AppendFormat(
                    "<td class=\"period-col\"><strong>Tiết {0}</strong>{1}<div class=\"text-muted\" style=\"font-size:0.74rem;\">{2} - {3}</div></td>",
                    pInfo.Period, optStar, pInfo.StartTime, pInfo.EndTime);

                for (int d = 0; d < 7; d++)
                {
                    DateTime colDate = weekStart.AddDays(d);
                    string cellKey = colDate.ToString("yyyy-MM-dd") + "|" + pInfo.Period;

                    sb.Append("<td>");
                    if (colDate < today)
                    {
                        sb.Append("<div class=\"slot-cell slot-past\" title=\"Ngày đã qua\">&mdash;</div>");
                    }
                    else if (busyMap.ContainsKey(cellKey))
                    {
                        TimeSlotItem busy = busyMap[cellKey];
                        string tooltip = string.Format("Đã bận: {0} ({1}) - Trạng thái: {2} - Tiết {3}-{4}",
                            busy.SubjectName, busy.ClassId, busy.Status, busy.StartPeriod, busy.EndPeriod);
                        sb.AppendFormat(
                            "<div class=\"slot-cell slot-busy\" title=\"{0}\">{1}</div>",
                            HttpUtility.HtmlAttributeEncode(tooltip),
                            HttpUtility.HtmlEncode(busy.ClassId));
                    }
                    else
                    {
                        bool isSelected = selectedKeys.Contains(cellKey);
                        string cls = isSelected ? "slot-cell slot-free slot-selected" : "slot-cell slot-free";
                        string text = isSelected ? "&#10003; Chọn" : "";
                        sb.AppendFormat(
                            "<div class=\"{0}\" data-cell=\"{1}\" title=\"Click để chọn/bỏ chọn tiết {2} ngày {3:dd/MM/yyyy}\">{4}</div>",
                            cls, cellKey, pInfo.Period, colDate, text);
                    }
                    sb.Append("</td>");
                }

                sb.Append("</tr>");
            }

            sb.Append("</tbody></table>");
            litScheduleGrid.Text = sb.ToString();
        }

        protected void btnPrevWeek_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            CurrentWeekStart = CurrentWeekStart.AddDays(-7);
            RenderWeeklyGrid();
        }

        protected void btnCurrentWeek_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            CurrentWeekStart = GetMondayOfWeek(DateTime.Today);
            RenderWeeklyGrid();
        }

        protected void btnNextWeek_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            CurrentWeekStart = CurrentWeekStart.AddDays(7);
            RenderWeeklyGrid();
        }

        protected void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            lnkCreatedRequest.Visible = false;

            List<TimeSlotItem> proposedSlots = BuildProposedSlotsFromSelection(hfSelectedCells.Value);
            int newRequestId;
            string error;

            if (LecturerBLL.CreateMakeupRequest(
                CurrentUserId,
                ddlLopMonHoc.SelectedValue,
                txtTieuDe.Text,
                txtLyDoNghi.Text,
                proposedSlots,
                out newRequestId,
                out error))
            {
                txtTieuDe.Text = string.Empty;
                txtLyDoNghi.Text = string.Empty;
                hfSelectedCells.Value = string.Empty;

                ShowMessage(
                    pnlMessage,
                    lblMessage,
                    string.Format("Đã gửi yêu cầu dạy bù (#{0}) với {1} khung giờ lên Admin xét duyệt thành công!", newRequestId, proposedSlots.Count),
                    true);
                lnkCreatedRequest.Visible = true;
                lnkCreatedRequest.NavigateUrl = "~/GV_QuanLyDayBu.aspx?id=" + newRequestId;
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
            }

            // Vẽ lại lưới để các khung giờ vừa tạo lập tức được tô xám (bận)
            RenderWeeklyGrid();
        }

        private static HashSet<string> ParseSelectedKeys(string raw)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrWhiteSpace(raw)) return set;

            string[] tokens = raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in tokens)
            {
                set.Add(token.Trim());
            }
            return set;
        }

        private static List<TimeSlotItem> BuildProposedSlotsFromSelection(string raw)
        {
            var byDate = new Dictionary<DateTime, List<int>>();
            foreach (string key in ParseSelectedKeys(raw))
            {
                string[] parts = key.Split('|');
                if (parts.Length != 2) continue;

                DateTime date;
                int period;
                if (DateTime.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                    && int.TryParse(parts[1], out period))
                {
                    if (!byDate.ContainsKey(date.Date))
                    {
                        byDate[date.Date] = new List<int>();
                    }
                    byDate[date.Date].Add(period);
                }
            }

            var slots = new List<TimeSlotItem>();
            foreach (DateTime date in byDate.Keys.OrderBy(d => d))
            {
                // Gom tiết liên tiếp và tách riêng theo 3 buổi (Sáng 1-6 | Chiều 7-11 | Tối 12-16)
                var ranges = PeriodHelper.GroupSelectedPeriodsBySession(date, byDate[date]);
                foreach (var r in ranges)
                {
                    slots.Add(new TimeSlotItem
                    {
                        StudyDate = r.StudyDate,
                        StartPeriod = r.StartPeriod,
                        EndPeriod = r.EndPeriod
                    });
                }
            }

            return slots;
        }

        private static DateTime GetMondayOfWeek(DateTime date)
        {
            int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }
    }
}

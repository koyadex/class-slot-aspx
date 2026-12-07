using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClassSlot.BLL;

namespace ClassSlot.Controls
{
    public class SlotFinalizeEventArgs : EventArgs
    {
        public int SlotId { get; set; }
    }

    public partial class ucBangThongKe : UserControl
    {
        public event EventHandler<SlotFinalizeEventArgs> FinalizeSlotRequested;

        public int RequestId
        {
            get { return ViewState["RequestId"] != null ? (int)ViewState["RequestId"] : 0; }
            set { ViewState["RequestId"] = value; }
        }

        // Cho phép hiển thị nút "Chốt lịch này" (chỉ bật ở trang GV_QuanLyDayBu khi đợt đang ở trạng thái DangMo)
        public bool ShowFinalizeButton
        {
            get { return ViewState["ShowFinalizeButton"] != null && (bool)ViewState["ShowFinalizeButton"]; }
            set { ViewState["ShowFinalizeButton"] = value; }
        }

        protected int EnrolledCount
        {
            get { return ViewState["EnrolledCount"] != null ? (int)ViewState["EnrolledCount"] : 0; }
            set { ViewState["EnrolledCount"] = value; }
        }

        public void BindStatistics(int requestId, bool showFinalizeButton)
        {
            RequestId = requestId;
            ShowFinalizeButton = showFinalizeButton;
            BindStatistics();
        }

        public void BindStatistics()
        {
            if (RequestId <= 0)
            {
                pnlEmpty.Visible = true;
                gvThongKe.Visible = false;
                lblSummary.Text = "";
                return;
            }

            DataTable dt = PollStatBLL.GetSlotRanking(RequestId);
            EnrolledCount = PollStatBLL.GetEnrolledStudentCountByRequest(RequestId);
            int votedStudents = PollStatBLL.GetVotedStudentCount(RequestId);

            lblSummary.Text = string.Format("Đã có {0}/{1} sinh viên tham gia bình chọn", votedStudents, EnrolledCount);

            bool hasRows = dt != null && dt.Rows.Count > 0;
            pnlEmpty.Visible = !hasRows;
            gvThongKe.Visible = hasRows;

            // Ẩn cột nút Chốt nếu không ở chế độ giảng viên chốt lịch
            gvThongKe.Columns[3].Visible = ShowFinalizeButton;

            if (hasRows)
            {
                gvThongKe.DataSource = dt;
                gvThongKe.DataBind();
            }
        }

        protected void gvThongKe_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool isFinal = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "LaKhungGioChot"));
                if (isFinal)
                {
                    e.Row.CssClass = "slot-finalized";
                }
            }
        }

        protected void gvThongKe_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "FinalizeSlot")
            {
                int slotId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out slotId))
                {
                    var handler = FinalizeSlotRequested;
                    if (handler != null)
                    {
                        handler(this, new SlotFinalizeEventArgs { SlotId = slotId });
                    }
                }
            }
        }

        protected string FormatRange(object startObj, object endObj)
        {
            return PeriodHelper.FormatPeriodRange(Convert.ToInt32(startObj), Convert.ToInt32(endObj));
        }

        protected int GetVotePercent(object countObj)
        {
            if (EnrolledCount <= 0) return 0;
            int count = Convert.ToInt32(countObj);
            int pct = (int)Math.Round(count * 100.0 / EnrolledCount);
            return pct > 100 ? 100 : pct;
        }

        protected string GetVietnameseDayOfWeek(DateTime date)
        {
            switch (date.DayOfWeek)
            {
                case DayOfWeek.Monday: return "Thứ Hai";
                case DayOfWeek.Tuesday: return "Thứ Ba";
                case DayOfWeek.Wednesday: return "Thứ Tư";
                case DayOfWeek.Thursday: return "Thứ Năm";
                case DayOfWeek.Friday: return "Thứ Sáu";
                case DayOfWeek.Saturday: return "Thứ Bảy";
                default: return "Chủ Nhật";
            }
        }
    }
}

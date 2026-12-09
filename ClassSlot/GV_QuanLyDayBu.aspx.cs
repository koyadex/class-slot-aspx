using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Controls;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_QuanLyDayBu : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        private int SelectedRequestId
        {
            get { return ViewState["SelectedRequestId"] != null ? (int)ViewState["SelectedRequestId"] : 0; }
            set { ViewState["SelectedRequestId"] = value; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            ucBangThongKe.FinalizeSlotRequested += UcBangThongKe_FinalizeSlotRequested;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindClassFilter();
                BindRequests();

                // Nếu mở từ Dashboard/Thông báo/Tạo yêu cầu kèm ?id=<MaYeuCau> thì chọn hiển thị ngay
                int queryId;
                if (int.TryParse(Request.QueryString["id"], out queryId) && queryId > 0)
                {
                    BindDetail(queryId);
                }
                else
                {
                    DataTable dt = LecturerBLL.GetRequestsByLecturer(CurrentUserId);
                    if (dt.Rows.Count > 0)
                    {
                        BindDetail(Convert.ToInt32(dt.Rows[0]["MaYeuCau"]));
                    }
                }
            }
        }

        private void BindClassFilter()
        {
            ddlFilterClass.Items.Clear();
            ddlFilterClass.Items.Add(new ListItem("Tất cả lớp môn học", ""));

            DataTable dt = LecturerBLL.GetClassesByLecturer(CurrentUserId);
            foreach (DataRow row in dt.Rows)
            {
                string id = Convert.ToString(row["MaLopMH"]);
                string text = string.Format("{0} — {1}", id, row["TenMonHoc"]);
                ddlFilterClass.Items.Add(new ListItem(text, id));
            }
        }

        private void BindRequests()
        {
            DataTable dt = LecturerBLL.GetRequestsByLecturer(
                CurrentUserId,
                ddlFilterClass.SelectedValue,
                ddlFilterStatus.SelectedValue);

            bool hasRows = dt.Rows.Count > 0;
            pnlNoRequests.Visible = !hasRows;
            gvRequests.Visible = hasRows;

            if (hasRows)
            {
                gvRequests.DataSource = dt;
                gvRequests.DataBind();
            }
        }

        private void BindDetail(int requestId)
        {
            DataRow row = LecturerBLL.GetRequestDetailForLecturer(requestId, CurrentUserId);
            if (row == null)
            {
                SelectedRequestId = 0;
                pnlDetail.Visible = false;
                return;
            }

            SelectedRequestId = requestId;
            pnlDetail.Visible = true;

            string status = Convert.ToString(row["TrangThai"]);
            string room = Convert.ToString(row["PhongHoc"]);
            string reason = Convert.ToString(row["LyDoNghi"]);
            string rejectReason = Convert.ToString(row["LyDoTuChoi"]);

            lblDetailId.Text = requestId.ToString();
            lblDetailTitle.Text = Server.HtmlEncode(Convert.ToString(row["TieuDe"]));
            lblDetailClass.Text = Server.HtmlEncode(string.Format("{0} ({1})", row["TenMonHoc"], row["MaLopMH"]));
            lblDetailRoom.Text = string.IsNullOrEmpty(room) ? "Chưa cấp phòng" : Server.HtmlEncode(room);
            lblDetailReason.Text = string.IsNullOrEmpty(reason) ? "Không ghi chú" : Server.HtmlEncode(reason);
            litDetailStatus.Text = GetStatusBadgeHtml(status);

            var dateParts = new List<string>();
            dateParts.Add("Tạo: " + Convert.ToDateTime(row["NgayTao"]).ToString("dd/MM/yyyy HH:mm"));
            if (row["NgayDuyet"] != DBNull.Value)
            {
                dateParts.Add("Duyệt: " + Convert.ToDateTime(row["NgayDuyet"]).ToString("dd/MM/yyyy HH:mm"));
            }
            if (row["NgayChot"] != DBNull.Value)
            {
                dateParts.Add("Chốt: " + Convert.ToDateTime(row["NgayChot"]).ToString("dd/MM/yyyy HH:mm"));
            }
            lblDetailDates.Text = Server.HtmlEncode(string.Join(" | ", dateParts));

            pnlRejectReason.Visible = status == "TuChoi" && !string.IsNullOrEmpty(rejectReason);
            lblRejectReason.Text = Server.HtmlEncode(rejectReason);

            // Chỉ hiện link chia sẻ bình chọn khi Admin đã duyệt mở (DangMo) hoặc đã chốt (DaChot)
            bool showShare = status == "DangMo" || status == "DaChot";
            pnlShareUrl.Visible = showShare;
            if (showShare)
            {
                txtShareUrl.Text = BuildPublicOrigin() + ResolveUrl("~/SV_BinhChon.aspx?id=" + requestId);
            }

            // Cho phép hủy khi yêu cầu còn ChoDuyet hoặc DangMo
            btnCancelRequest.Visible = status == "ChoDuyet" || status == "DangMo";

            // Bật nút "Chốt lịch này" trên ucBangThongKe khi bảng đang ở trạng thái DangMo
            ucBangThongKe.BindStatistics(requestId, status == "DangMo");
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            BindRequests();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            BindRequests();
            if (SelectedRequestId > 0)
            {
                BindDetail(SelectedRequestId);
            }
        }

        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            pnlMessage.Visible = false;
            if (e.CommandName == "SelectRequest")
            {
                int requestId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out requestId))
                {
                    BindDetail(requestId);
                }
            }
        }

        private void UcBangThongKe_FinalizeSlotRequested(object sender, SlotFinalizeEventArgs e)
        {
            pnlMessage.Visible = false;
            if (SelectedRequestId <= 0) return;

            string error;
            if (LecturerBLL.FinalizeSchedule(SelectedRequestId, e.SlotId, CurrentUserId, out error))
            {
                BindRequests();
                BindDetail(SelectedRequestId);
                ShowMessage(pnlMessage, lblMessage, "Đã chốt lịch học bù chính thức, khóa bình chọn và gửi thông báo đến toàn bộ sinh viên trong lớp!", true);
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
            }
        }

        protected void btnCancelRequest_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            if (SelectedRequestId <= 0) return;

            string error;
            if (LecturerBLL.CancelRequest(SelectedRequestId, CurrentUserId, out error))
            {
                BindRequests();
                BindDetail(SelectedRequestId);
                ShowMessage(pnlMessage, lblMessage, "Đã hủy đợt dạy bù và giải phóng toàn bộ khung giờ bận.", true);
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
            }
        }

        // Ưu tiên X-Forwarded-Host / X-Forwarded-Proto từ Reverse Proxy (Cloudflare Worker) để link chia sẻ đúng domain riêng
        private string BuildPublicOrigin()
        {
            string forwardedHost = Request.Headers["X-Forwarded-Host"];
            if (!string.IsNullOrWhiteSpace(forwardedHost))
            {
                string host = forwardedHost.Split(',')[0].Trim();
                if (!string.IsNullOrEmpty(host) && host.IndexOfAny(new[] { ' ', '/', '\\', '\r', '\n' }) < 0)
                {
                    string proto = Request.Headers["X-Forwarded-Proto"];
                    string scheme = string.Equals(proto, "http", StringComparison.OrdinalIgnoreCase) ? "http" : "https";
                    return scheme + "://" + host;
                }
            }

            return Request.Url.GetLeftPart(UriPartial.Authority);
        }
    }
}

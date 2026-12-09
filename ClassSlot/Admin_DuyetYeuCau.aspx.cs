using System;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_DuyetYeuCau : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        private int SelectedRequestId
        {
            get { return ViewState["SelectedRequestId"] != null ? Convert.ToInt32(ViewState["SelectedRequestId"]) : 0; }
            set { ViewState["SelectedRequestId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRequests();

                // Nếu đi từ Dashboard hoặc Thông báo kèm ?id=<MaYeuCau> thì tự mở chi tiết yêu cầu đó
                int queryId;
                if (int.TryParse(Request.QueryString["id"], out queryId) && queryId > 0)
                {
                    BindRequestDetail(queryId);
                }
            }
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindRequests();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindRequests();
            if (SelectedRequestId > 0)
            {
                BindRequestDetail(SelectedRequestId);
            }
        }

        protected void gvRequests_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SelectRequest")
            {
                int requestId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out requestId))
                {
                    BindRequestDetail(requestId);
                }
            }
        }

        protected void btnApprove_Click(object sender, EventArgs e)
        {
            if (SelectedRequestId <= 0)
            {
                ShowMessage(pnlMessage, lblMessage, "Vui lòng chọn một yêu cầu dạy bù để duyệt.", false);
                return;
            }

            string error;
            if (!AdminBLL.ApproveRequestWithRoom(SelectedRequestId, txtPhongHoc.Text, CurrentUserId, out error))
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
                return;
            }

            BindRequests();
            BindRequestDetail(SelectedRequestId);
            ShowMessage(pnlMessage, lblMessage, string.Format("Đã duyệt yêu cầu #{0}, cấp phòng {1} và gửi thông báo cho giảng viên, sinh viên.", SelectedRequestId, txtPhongHoc.Text.Trim()), true);
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            if (SelectedRequestId <= 0)
            {
                ShowMessage(pnlMessage, lblMessage, "Vui lòng chọn một yêu cầu dạy bù để từ chối.", false);
                return;
            }

            string error;
            if (!AdminBLL.RejectRequest(SelectedRequestId, txtLyDoTuChoi.Text, CurrentUserId, out error))
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
                return;
            }

            BindRequests();
            BindRequestDetail(SelectedRequestId);
            ShowMessage(pnlMessage, lblMessage, string.Format("Đã từ chối yêu cầu #{0} và gửi thông báo cho giảng viên.", SelectedRequestId), true);
        }

        private void BindRequests()
        {
            DataTable dt = AdminBLL.GetRequestsByStatus(ddlFilterStatus.SelectedValue);
            gvRequests.DataSource = dt;
            gvRequests.DataBind();
            pnlNoRequests.Visible = dt.Rows.Count == 0;
        }

        private void BindRequestDetail(int requestId)
        {
            DataRow row = AdminBLL.GetRequestDetail(requestId);
            if (row == null)
            {
                SelectedRequestId = 0;
                pnlDetail.Visible = false;
                ShowMessage(pnlMessage, lblMessage, "Không tìm thấy yêu cầu dạy bù.", false);
                return;
            }

            SelectedRequestId = requestId;
            pnlDetail.Visible = true;

            string status = Convert.ToString(row["TrangThai"]);
            string room = Convert.ToString(row["PhongHoc"]);
            string rejectReason = Convert.ToString(row["LyDoTuChoi"]);
            string approver = Convert.ToString(row["TenNguoiDuyet"]);

            lblDetailId.Text = requestId.ToString();
            lblDetailTitle.Text = Server.HtmlEncode(Convert.ToString(row["TieuDe"]));
            litDetailStatus.Text = GetStatusBadgeHtml(status);
            lblDetailClass.Text = Server.HtmlEncode(string.Format("{0} ({1}) - HK{2} ({3})",
                row["TenMonHoc"], row["MaLopMH"], row["HocKy"], row["NamHoc"]));
            lblDetailLecturer.Text = Server.HtmlEncode(string.Format("{0} ({1})",
                row["TenGiangVien"], row["MaGiangVien"]));
            lblDetailReason.Text = string.IsNullOrEmpty(Convert.ToString(row["LyDoNghi"]))
                ? "Không có"
                : Server.HtmlEncode(Convert.ToString(row["LyDoNghi"]));

            if (row["NgayDuyet"] != DBNull.Value)
            {
                string dateText = Convert.ToDateTime(row["NgayDuyet"]).ToString("dd/MM/yyyy HH:mm");
                string roomText = string.IsNullOrEmpty(room) ? "Chưa cấp phòng" : "Phòng " + room;
                lblDetailApprovalInfo.Text = Server.HtmlEncode(string.Format("{0} lúc {1} ({2})", approver, dateText, roomText));
            }
            else
            {
                lblDetailApprovalInfo.Text = "Chưa xét duyệt";
            }

            pnlRejectReasonView.Visible = status == "TuChoi" && !string.IsNullOrEmpty(rejectReason);
            lblDetailRejectReason.Text = Server.HtmlEncode(rejectReason);

            gvSlots.DataSource = AdminBLL.GetRequestSlots(requestId);
            gvSlots.DataBind();

            bool isPending = string.Equals(status, "ChoDuyet", StringComparison.Ordinal);
            pnlActionForms.Visible = isPending;
            if (isPending)
            {
                txtPhongHoc.Text = string.Empty;
                txtLyDoTuChoi.Text = string.Empty;
            }
        }
    }
}

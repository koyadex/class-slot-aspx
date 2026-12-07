using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClassSlot.BLL;

namespace ClassSlot.Controls
{
    public partial class ucThongBao : UserControl
    {
        public int MaxItems { get; set; }

        public ucThongBao()
        {
            MaxItems = 15;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindNotifications();
            }
        }

        public void BindNotifications()
        {
            string userId = Convert.ToString(Session["MaND"]);
            if (string.IsNullOrEmpty(userId))
            {
                pnlEmpty.Visible = true;
                rptThongBao.Visible = false;
                btnMarkAllRead.Visible = false;
                return;
            }

            DataTable dt = NotificationBLL.GetNotificationsByUser(userId, MaxItems);
            bool hasRows = dt != null && dt.Rows.Count > 0;
            pnlEmpty.Visible = !hasRows;
            rptThongBao.Visible = hasRows;
            btnMarkAllRead.Visible = hasRows;

            if (hasRows)
            {
                rptThongBao.DataSource = dt;
                rptThongBao.DataBind();
            }
        }

        protected void rptThongBao_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "MarkRead")
            {
                string userId = Convert.ToString(Session["MaND"]);
                int notificationId;
                if (!string.IsNullOrEmpty(userId) && int.TryParse(Convert.ToString(e.CommandArgument), out notificationId))
                {
                    NotificationBLL.MarkAsRead(notificationId, userId);
                    BindNotifications();
                }
            }
        }

        protected void btnMarkAllRead_Click(object sender, EventArgs e)
        {
            string userId = Convert.ToString(Session["MaND"]);
            if (!string.IsNullOrEmpty(userId))
            {
                NotificationBLL.MarkAllAsRead(userId);
                BindNotifications();
            }
        }

        // Tự động điều hướng link thông báo đúng trang theo vai trò hiện tại
        protected string GetTargetUrl(object maYeuCauObj)
        {
            if (maYeuCauObj == null || maYeuCauObj == DBNull.Value) return "#";
            string id = maYeuCauObj.ToString();
            string role = Convert.ToString(Session["VaiTro"]);

            if (string.Equals(role, "SinhVien", StringComparison.OrdinalIgnoreCase))
            {
                return "~/SV_BinhChon.aspx?id=" + id;
            }
            if (string.Equals(role, "GiangVien", StringComparison.OrdinalIgnoreCase))
            {
                return "~/GV_QuanLyDayBu.aspx?id=" + id;
            }
            return "~/Admin_DuyetYeuCau.aspx?id=" + id;
        }
    }
}

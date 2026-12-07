using System;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Dashboard : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlAccessDenied.Visible = Request.QueryString["denied"] == "1";
                lblWelcomeName.Text = Server.HtmlEncode(CurrentFullName);

                ConfigureQuickAction();
                BindDashboard();
            }
        }

        private void ConfigureQuickAction()
        {
            if (CurrentRole == "Admin")
            {
                lnkQuickAction.Visible = true;
                lnkQuickAction.Text = "Duyệt yêu cầu dạy bù";
                lnkQuickAction.NavigateUrl = "~/Admin_DuyetYeuCau.aspx";
            }
            else if (CurrentRole == "GiangVien")
            {
                lnkQuickAction.Visible = true;
                lnkQuickAction.Text = "+ Tạo yêu cầu dạy bù";
                lnkQuickAction.NavigateUrl = "~/GV_TaoYeuCau.aspx";
            }
            else if (CurrentRole == "SinhVien")
            {
                lnkQuickAction.Visible = true;
                lnkQuickAction.Text = "Lớp môn học của tôi";
                lnkQuickAction.NavigateUrl = "~/SV_LopCuaToi.aspx";
            }
        }

        private void BindDashboard()
        {
            DashboardMetrics metrics = AuthBLL.GetDashboardMetrics(CurrentUserId, CurrentRole);
            lblCard1Title.Text = metrics.Card1Title;
            lblCard1Count.Text = metrics.Card1Count.ToString();
            lblCard2Title.Text = metrics.Card2Title;
            lblCard2Count.Text = metrics.Card2Count.ToString();
            lblCard3Title.Text = metrics.Card3Title;
            lblCard3Count.Text = metrics.Card3Count.ToString();

            bool hasRows = metrics.RecentItems != null && metrics.RecentItems.Rows.Count > 0;
            pnlNoRecent.Visible = !hasRows;
            gvRecent.Visible = hasRows;
            if (hasRows)
            {
                gvRecent.DataSource = metrics.RecentItems;
                gvRecent.DataBind();
            }
        }

        protected string GetDetailUrl(object maYeuCauObj)
        {
            string id = Convert.ToString(maYeuCauObj);
            if (CurrentRole == "Admin") return "Admin_DuyetYeuCau.aspx?id=" + id;
            if (CurrentRole == "GiangVien") return "GV_QuanLyDayBu.aspx?id=" + id;
            return "SV_BinhChon.aspx?id=" + id;
        }
    }
}

using System;
using System.Web.UI;
using ClassSlot.BLL;

namespace ClassSlot
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Convert.ToString(Session["VaiTro"]);
            string fullName = Convert.ToString(Session["HoTen"]);
            string userId = Convert.ToString(Session["MaND"]);

            lblHoTen.Text = Server.HtmlEncode(fullName ?? "");
            lblVaiTro.Text = GetRoleLabel(role);

            // Tự động ẩn/hiện cụm menu điều hướng theo vai trò đăng nhập
            phAdminMenu.Visible = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            phLecturerMenu.Visible = string.Equals(role, "GiangVien", StringComparison.OrdinalIgnoreCase);
            phStudentMenu.Visible = string.Equals(role, "SinhVien", StringComparison.OrdinalIgnoreCase);

            if (!string.IsNullOrEmpty(userId))
            {
                try
                {
                    int unread = NotificationBLL.GetUnreadCount(userId);
                    lblUnreadBadge.Visible = unread > 0;
                    lblUnreadBadge.Text = unread > 99 ? "99+" : unread.ToString();
                }
                catch
                {
                    lblUnreadBadge.Visible = false;
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", true);
        }

        private static string GetRoleLabel(string role)
        {
            switch (role)
            {
                case "Admin":
                    return "Admin (Giáo vụ)";
                case "GiangVien":
                    return "Giảng viên";
                case "SinhVien":
                    return "Sinh viên";
                default:
                    return "";
            }
        }
    }
}

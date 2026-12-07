using System;
using System.Web.UI;
using ClassSlot.BLL;

namespace ClassSlot
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["MaND"] != null && Session["VaiTro"] != null)
            {
                RedirectAfterLogin();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            pnlError.Visible = false;

            try
            {
                UserSessionInfo user;
                string errorMessage;
                if (!AuthBLL.Login(txtUsername.Text, txtPassword.Text, out user, out errorMessage))
                {
                    pnlError.Visible = true;
                    lblError.Text = Server.HtmlEncode(errorMessage);
                    return;
                }

                // Lưu thông tin phiên đăng nhập chuẩn cho toàn bộ hệ thống phân quyền
                Session["MaND"] = user.UserId;
                Session["TenDangNhap"] = user.Username;
                Session["HoTen"] = user.FullName;
                Session["VaiTro"] = user.Role;
                Session["Email"] = user.Email;
                Session["LopHanhChinh"] = user.AdminClass;
                Session["Avatar"] = user.Avatar;

                RedirectAfterLogin();
            }
            catch (Exception ex)
            {
                pnlError.Visible = true;
                lblError.Text = Server.HtmlEncode("Không thể kết nối CSDL: " + ex.Message);
            }
        }

        private void RedirectAfterLogin()
        {
            string returnUrl = Request.QueryString["returnUrl"];
            // Chỉ cho phép chuyển hướng URL nội bộ (bắt đầu bằng "/" và không phải "//") để chống Open Redirect
            if (!string.IsNullOrEmpty(returnUrl) && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//"))
            {
                Response.Redirect(returnUrl, true);
                return;
            }

            Response.Redirect("~/Dashboard.aspx", true);
        }
    }
}

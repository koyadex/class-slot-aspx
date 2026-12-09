using System;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_NguoiDung : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        private string EditingUserId
        {
            get { return Convert.ToString(ViewState["EditingUserId"]); }
            set { ViewState["EditingUserId"] = value; }
        }

        private string ResetTargetUserId
        {
            get { return Convert.ToString(ViewState["ResetTargetUserId"]); }
            set { ViewState["ResetTargetUserId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnResetFilter_Click(object sender, EventArgs e)
        {
            ddlFilterRole.SelectedValue = string.Empty;
            txtKeyword.Text = string.Empty;
            BindUsers();
        }

        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            string error;
            if (string.IsNullOrEmpty(EditingUserId))
            {
                bool ok = AdminBLL.CreateUser(
                    txtMaND.Text,
                    txtTenDangNhap.Text,
                    txtMatKhau.Text,
                    txtHoTen.Text,
                    txtEmail.Text,
                    ddlVaiTro.SelectedValue,
                    out error);

                if (!ok)
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                    return;
                }

                ResetForm();
                BindUsers();
                ShowMessage(pnlMessage, lblMessage, "Đã tạo tài khoản người dùng mới.", true);
            }
            else
            {
                bool ok = AdminBLL.UpdateUser(
                    EditingUserId,
                    txtTenDangNhap.Text,
                    txtHoTen.Text,
                    txtEmail.Text,
                    ddlVaiTro.SelectedValue,
                    CurrentUserId,
                    out error);

                if (!ok)
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                    return;
                }

                ResetForm();
                BindUsers();
                ShowMessage(pnlMessage, lblMessage, "Đã cập nhật thông tin tài khoản.", true);
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnConfirmReset_Click(object sender, EventArgs e)
        {
            string error;
            if (!AdminBLL.ResetPassword(ResetTargetUserId, txtNewPassword.Text, out error))
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
                return;
            }

            string targetId = ResetTargetUserId;
            ResetTargetUserId = null;
            txtNewPassword.Text = string.Empty;
            pnlResetPassword.Visible = false;
            ShowMessage(pnlMessage, lblMessage, string.Format("Đã đặt lại mật khẩu cho tài khoản {0}.", targetId), true);
        }

        protected void btnCancelReset_Click(object sender, EventArgs e)
        {
            ResetTargetUserId = null;
            txtNewPassword.Text = string.Empty;
            pnlResetPassword.Visible = false;
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string userId = Convert.ToString(e.CommandArgument);
            string error;

            switch (e.CommandName)
            {
                case "EditUser":
                    LoadUserForEdit(userId);
                    break;

                case "ToggleStatus":
                    if (!AdminBLL.ToggleUserStatus(userId, CurrentUserId, out error))
                    {
                        ShowMessage(pnlMessage, lblMessage, error, false);
                        return;
                    }
                    BindUsers();
                    ShowMessage(pnlMessage, lblMessage, string.Format("Đã cập nhật trạng thái tài khoản {0}.", userId), true);
                    break;

                case "ResetPass":
                    ResetTargetUserId = userId;
                    lblResetTarget.Text = Server.HtmlEncode(userId);
                    txtNewPassword.Text = string.Empty;
                    pnlResetPassword.Visible = true;
                    break;

                case "DeleteUser":
                    if (!AdminBLL.DeleteUserSafe(userId, CurrentUserId, out error))
                    {
                        ShowMessage(pnlMessage, lblMessage, error, false);
                        return;
                    }
                    if (string.Equals(EditingUserId, userId, StringComparison.OrdinalIgnoreCase))
                    {
                        ResetForm();
                    }
                    if (string.Equals(ResetTargetUserId, userId, StringComparison.OrdinalIgnoreCase))
                    {
                        ResetTargetUserId = null;
                        pnlResetPassword.Visible = false;
                    }
                    BindUsers();
                    ShowMessage(pnlMessage, lblMessage, string.Format("Đã xóa tài khoản {0}.", userId), true);
                    break;
            }
        }

        protected static string GetRoleBadgeHtml(string role)
        {
            switch (role)
            {
                case "Admin":
                    return "<span class=\"badge bg-danger\">Admin</span>";
                case "GiangVien":
                    return "<span class=\"badge bg-primary\">Giảng viên</span>";
                case "SinhVien":
                    return "<span class=\"badge bg-info text-dark\">Sinh viên</span>";
                default:
                    return "<span class=\"badge bg-light text-dark\">" + System.Web.HttpUtility.HtmlEncode(role ?? string.Empty) + "</span>";
            }
        }

        private void BindUsers()
        {
            DataTable dt = AdminBLL.GetUsers(ddlFilterRole.SelectedValue, txtKeyword.Text);
            gvUsers.DataSource = dt;
            gvUsers.DataBind();
            pnlNoUsers.Visible = dt.Rows.Count == 0;
        }

        private void LoadUserForEdit(string userId)
        {
            DataRow row = AdminBLL.GetUserById(userId);
            if (row == null)
            {
                ShowMessage(pnlMessage, lblMessage, "Không tìm thấy tài khoản.", false);
                return;
            }

            EditingUserId = Convert.ToString(row["MaND"]);
            txtMaND.Text = EditingUserId;
            txtMaND.Enabled = false;
            txtTenDangNhap.Text = Convert.ToString(row["TenDangNhap"]);
            txtHoTen.Text = Convert.ToString(row["HoTen"]);
            txtEmail.Text = Convert.ToString(row["Email"]);
            ddlVaiTro.SelectedValue = Convert.ToString(row["VaiTro"]);

            pnlPasswordCreate.Visible = false;
            lblFormTitle.Text = "Cập nhật tài khoản";
            btnSaveUser.Text = "Lưu thay đổi";
            btnCancelEdit.Visible = true;
        }

        private void ResetForm()
        {
            EditingUserId = null;
            txtMaND.Text = string.Empty;
            txtMaND.Enabled = true;
            txtTenDangNhap.Text = string.Empty;
            txtMatKhau.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtEmail.Text = string.Empty;
            ddlVaiTro.SelectedValue = "SinhVien";

            pnlPasswordCreate.Visible = true;
            lblFormTitle.Text = "Thêm tài khoản mới";
            btnSaveUser.Text = "Tạo tài khoản";
            btnCancelEdit.Visible = false;
        }
    }
}

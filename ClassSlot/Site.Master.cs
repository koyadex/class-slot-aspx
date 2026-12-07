using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using ClassSlot.BLL;

namespace ClassSlot
{
    public partial class SiteMaster : MasterPage
    {
        protected string CurrentInitial { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Convert.ToString(Session["VaiTro"]);
            string fullName = Convert.ToString(Session["HoTen"]) ?? "";
            string username = Convert.ToString(Session["TenDangNhap"]) ?? "";
            string userId = Convert.ToString(Session["MaND"]);

            CurrentInitial = GetInitial(fullName);

            lblHoTen.Text = Server.HtmlEncode(fullName);
            lblMenuFullName.Text = Server.HtmlEncode(fullName);
            lblMenuUsername.Text = Server.HtmlEncode(username);
            lblVaiTro.Text = GetRoleLabel(role);
            lblTodayDate.Text = FormatVietnameseDate(DateTime.Today);

            SetBreadcrumb(role);

            // Tự động ẩn/hiện cụm menu cột trái theo vai trò đăng nhập
            phAdminMenu.Visible = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
            phLecturerMenu.Visible = string.Equals(role, "GiangVien", StringComparison.OrdinalIgnoreCase);
            phStudentMenu.Visible = string.Equals(role, "SinhVien", StringComparison.OrdinalIgnoreCase);

            // Nạp avatar từ Session (tải từ DB nếu phiên cũ chưa có khóa Session["Avatar"])
            string avatarValue = Session["Avatar"] != null ? Convert.ToString(Session["Avatar"]) : null;
            if (avatarValue == null && !string.IsNullOrEmpty(userId))
            {
                try
                {
                    avatarValue = AuthBLL.GetAvatar(userId);
                    Session["Avatar"] = avatarValue;
                }
                catch
                {
                    avatarValue = string.Empty;
                }
            }

            if (!IsPostBack)
            {
                hfAvatarValue.Value = avatarValue ?? string.Empty;
            }
            RenderAvatarMarkup(avatarValue ?? string.Empty);

            if (!string.IsNullOrEmpty(userId))
            {
                try
                {
                    int unread = NotificationBLL.GetUnreadCount(userId);
                    string badgeText = unread > 99 ? "99+" : unread.ToString();
                    lblUnreadBadge.Visible = unread > 0;
                    lblUnreadBadge.Text = badgeText;
                    lblTopUnreadBadge.Visible = unread > 0;
                    lblTopUnreadBadge.Text = badgeText;
                }
                catch
                {
                    lblUnreadBadge.Visible = false;
                    lblTopUnreadBadge.Visible = false;
                }
            }
        }

        protected void btnSaveAvatar_Click(object sender, EventArgs e)
        {
            string userId = Convert.ToString(Session["MaND"]);
            if (string.IsNullOrEmpty(userId)) return;

            string newValue = hfAvatarValue.Value;
            string error;
            if (AuthBLL.UpdateAvatar(userId, newValue, out error))
            {
                Session["Avatar"] = newValue ?? string.Empty;
                RenderAvatarMarkup(newValue ?? string.Empty);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string userId = Convert.ToString(Session["MaND"]);
            if (string.IsNullOrEmpty(userId)) return;

            string error;
            bool ok = AuthBLL.ChangePassword(
                userId,
                txtCurrentPassword.Text,
                txtNewPassword.Text,
                txtConfirmPassword.Text,
                out error);

            pnlPasswordMsg.Visible = true;
            hfReopenPasswordModal.Value = "1";

            if (ok)
            {
                pnlPasswordMsg.CssClass = "alert alert-success py-2 small";
                lblPasswordMsg.Text = "Đổi mật khẩu thành công!";
                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;
            }
            else
            {
                pnlPasswordMsg.CssClass = "alert alert-danger py-2 small";
                lblPasswordMsg.Text = Server.HtmlEncode(error);
            }
        }

        // Tô sáng mục menu đang mở trên sidebar
        protected string GetNavLinkClass(string pageFileName)
        {
            string currentFile = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath) ?? "";
            bool isActive = string.Equals(currentFile, pageFileName, StringComparison.OrdinalIgnoreCase);
            return isActive ? "sidebar-link active" : "sidebar-link";
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", true);
        }

        private void RenderAvatarMarkup(string avatarValue)
        {
            litTopAvatar.Text = BuildAvatarHtml(avatarValue, "user-avatar user-avatar-sm");
            litMenuAvatar.Text = BuildAvatarHtml(avatarValue, "user-avatar user-avatar-md");
        }

        private string BuildAvatarHtml(string avatarValue, string cssClass)
        {
            if (!string.IsNullOrEmpty(avatarValue) &&
                (avatarValue.StartsWith("data:image/jpeg;base64,", StringComparison.Ordinal) ||
                 avatarValue.StartsWith("data:image/png;base64,", StringComparison.Ordinal) ||
                 avatarValue.StartsWith("data:image/webp;base64,", StringComparison.Ordinal)))
            {
                return string.Format(
                    "<span class=\"{0}\"><img src=\"{1}\" alt=\"Avatar\" /></span>",
                    cssClass,
                    HttpUtility.HtmlAttributeEncode(avatarValue));
            }

            string color = "#2563eb";
            string icon = "initial";

            if (!string.IsNullOrEmpty(avatarValue) && avatarValue.StartsWith("preset:", StringComparison.Ordinal))
            {
                string[] parts = avatarValue.Substring(7).Split('|');
                if (parts.Length >= 1 && Regex.IsMatch(parts[0], "^#[0-9a-fA-F]{6}$"))
                {
                    color = parts[0];
                }
                if (parts.Length >= 2 && Regex.IsMatch(parts[1], "^(initial|bi-[a-z0-9-]+)$"))
                {
                    icon = parts[1];
                }
            }

            string inner = icon == "initial"
                ? Server.HtmlEncode(CurrentInitial)
                : string.Format("<i class=\"bi {0}\"></i>", icon);

            return string.Format(
                "<span class=\"{0}\" style=\"background-color:{1};\">{2}</span>",
                cssClass, color, inner);
        }

        private void SetBreadcrumb(string role)
        {
            lblBreadcrumbSection.Text = GetRoleLabel(role);
            string currentFile = (Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath) ?? "").ToLowerInvariant();

            switch (currentFile)
            {
                case "dashboard.aspx": lblBreadcrumbPage.Text = "Tổng quan"; break;
                case "admin_nguoidung.aspx": lblBreadcrumbPage.Text = "Quản lý người dùng"; break;
                case "admin_duyetyeucau.aspx": lblBreadcrumbPage.Text = "Duyệt yêu cầu dạy bù"; break;
                case "admin_thongke.aspx": lblBreadcrumbPage.Text = "Thống kê tổng hợp"; break;
                case "gv_lopmonhoc.aspx": lblBreadcrumbPage.Text = "Lớp môn học"; break;
                case "gv_taoyeucau.aspx": lblBreadcrumbPage.Text = "Tạo yêu cầu dạy bù"; break;
                case "gv_quanlydaybu.aspx": lblBreadcrumbPage.Text = "Quản lý dạy bù"; break;
                case "sv_lopcuatoi.aspx": lblBreadcrumbPage.Text = "Lớp môn học của tôi"; break;
                case "sv_binhchon.aspx": lblBreadcrumbPage.Text = "Bình chọn lịch học bù"; break;
                default: lblBreadcrumbPage.Text = "ClassSlot"; break;
            }
        }

        private static string GetInitial(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "U";
            string[] parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string lastWord = parts[parts.Length - 1];
            return lastWord.Substring(0, 1).ToUpperInvariant();
        }

        private static string FormatVietnameseDate(DateTime date)
        {
            string dow;
            switch (date.DayOfWeek)
            {
                case DayOfWeek.Monday: dow = "T2"; break;
                case DayOfWeek.Tuesday: dow = "T3"; break;
                case DayOfWeek.Wednesday: dow = "T4"; break;
                case DayOfWeek.Thursday: dow = "T5"; break;
                case DayOfWeek.Friday: dow = "T6"; break;
                case DayOfWeek.Saturday: dow = "T7"; break;
                default: dow = "CN"; break;
            }
            return string.Format("{0}, {1:dd/MM/yyyy}", dow, date);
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
                    return "Hệ thống";
            }
        }
    }
}

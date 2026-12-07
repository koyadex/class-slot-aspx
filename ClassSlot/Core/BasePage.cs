using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ClassSlot.Core
{
    // Lớp nền cho mọi trang cần đăng nhập, tự động kiểm tra Session và phân quyền theo vai trò
    public abstract class BasePage : Page
    {
        protected string CurrentUserId
        {
            get { return Convert.ToString(Session["MaND"]); }
        }

        protected string CurrentUsername
        {
            get { return Convert.ToString(Session["TenDangNhap"]); }
        }

        protected string CurrentFullName
        {
            get { return Convert.ToString(Session["HoTen"]); }
        }

        protected string CurrentRole
        {
            get { return Convert.ToString(Session["VaiTro"]); }
        }

        protected bool IsAuthenticated
        {
            get { return !string.IsNullOrEmpty(CurrentUserId) && !string.IsNullOrEmpty(CurrentRole); }
        }

        // Ghi đè thuộc tính này ở trang con để giới hạn vai trò được phép truy cập (null = mọi vai trò đã đăng nhập)
        protected virtual string[] AllowedRoles
        {
            get { return null; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (!IsAuthenticated)
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect("~/Login.aspx?returnUrl=" + returnUrl, true);
                return;
            }

            if (AllowedRoles != null && AllowedRoles.Length > 0 &&
                !AllowedRoles.Contains(CurrentRole, StringComparer.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Dashboard.aspx?denied=1", true);
            }
        }

        // Hàm hỗ trợ hiển thị badge trạng thái thống nhất trên toàn website
        public static string GetStatusBadgeHtml(string status)
        {
            switch (status)
            {
                case "ChoDuyet":
                    return "<span class=\"badge bg-warning text-dark\">Chờ duyệt</span>";
                case "DangMo":
                    return "<span class=\"badge bg-primary\">Đang mở bình chọn</span>";
                case "DaChot":
                    return "<span class=\"badge bg-success\">Đã chốt lịch</span>";
                case "TuChoi":
                    return "<span class=\"badge bg-danger\">Bị từ chối</span>";
                case "DaHuy":
                    return "<span class=\"badge bg-secondary\">Đã hủy</span>";
                case "DaThamGia":
                    return "<span class=\"badge bg-success\">Đã tham gia</span>";
                default:
                    return "<span class=\"badge bg-light text-dark\">" + HttpUtility.HtmlEncode(status ?? "") + "</span>";
            }
        }

        protected static void ShowMessage(Panel container, Label label, string message, bool isSuccess)
        {
            if (container == null || label == null) return;
            container.Visible = true;
            container.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            label.Text = HttpUtility.HtmlEncode(message);
        }
    }
}

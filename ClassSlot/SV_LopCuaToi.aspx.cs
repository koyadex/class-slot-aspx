using System;
using System.Data;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class SV_LopCuaToi : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new string[] { "SinhVien" }; }
        }

        private readonly StudentBLL _studentBll = new StudentBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMyClasses();
            }
        }

        private void LoadMyClasses()
        {
            DataTable dt = _studentBll.GetMyClasses(CurrentUserId);
            gvLopCuaToi.DataSource = dt;
            gvLopCuaToi.DataBind();
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            string keyword = txtMaLopSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                ShowMessage(pnlMessage, lblMessage, "Vui lòng nhập mã lớp môn học cần tìm.", false);
                pnlKetQuaTimKiem.Visible = false;
                return;
            }

            DataTable dt = _studentBll.SearchClassByCode(keyword, CurrentUserId);
            if (dt.Rows.Count == 0)
            {
                ShowMessage(pnlMessage, lblMessage, "Không tìm thấy lớp môn học có mã: " + keyword, false);
                pnlKetQuaTimKiem.Visible = false;
                return;
            }

            DataRow row = dt.Rows[0];
            string maLop = row["MaLopMH"].ToString();
            string status = row["TrangThaiThamGia"].ToString();

            hfFoundMaLop.Value = maLop;
            lblSearchMaLop.Text = Server.HtmlEncode(maLop);
            lblSearchTenLop.Text = Server.HtmlEncode(Convert.ToString(row["TenLopMH"]));
            lblSearchGV.Text = Server.HtmlEncode(Convert.ToString(row["TenGiangVien"]));
            lblSearchHK.Text = Server.HtmlEncode(Convert.ToString(row["HocKy"]));
            lblSearchNH.Text = Server.HtmlEncode(Convert.ToString(row["NamHoc"]));

            if (status == "DaThamGia")
            {
                lblSearchStatus.Text = "Đã tham gia";
                lblSearchStatus.CssClass = "badge bg-success";
                btnXinVaoLop.Visible = false;
            }
            else if (status == "ChoDuyet")
            {
                lblSearchStatus.Text = "Đang chờ giảng viên duyệt";
                lblSearchStatus.CssClass = "badge bg-warning text-dark";
                btnXinVaoLop.Visible = false;
            }
            else
            {
                lblSearchStatus.Text = status == "TuChoi" ? "Từng bị từ chối" : "Chưa tham gia";
                lblSearchStatus.CssClass = "badge bg-secondary me-2";
                btnXinVaoLop.Visible = true;
            }

            pnlKetQuaTimKiem.Visible = true;
        }

        protected void btnXinVaoLop_Click(object sender, EventArgs e)
        {
            string maLop = hfFoundMaLop.Value;
            if (string.IsNullOrEmpty(maLop)) return;

            string result = _studentBll.RequestJoinClass(maLop, CurrentUserId);
            if (result == "OK")
            {
                ShowMessage(pnlMessage, lblMessage, "Đã gửi yêu cầu tham gia lớp " + maLop + ". Vui lòng chờ giảng viên duyệt.", true);
                pnlKetQuaTimKiem.Visible = false;
                txtMaLopSearch.Text = string.Empty;
                LoadMyClasses();
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, result, false);
            }
        }
    }
}

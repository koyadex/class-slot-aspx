using System;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_ThongKe : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindAcademicYears();
                BindStatistics();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            BindStatistics();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindStatistics();
        }

        private void BindAcademicYears()
        {
            ddlFilterYear.Items.Clear();
            ddlFilterYear.Items.Add(new ListItem("Tất cả năm học", string.Empty));

            DataTable years = AdminBLL.GetAcademicYears();
            foreach (DataRow row in years.Rows)
            {
                string year = Convert.ToString(row["NamHoc"]);
                if (!string.IsNullOrEmpty(year))
                {
                    ddlFilterYear.Items.Add(new ListItem(year, year));
                }
            }
        }

        private void BindStatistics()
        {
            int? semester = null;
            int parsedSemester;
            if (int.TryParse(ddlFilterSemester.SelectedValue, out parsedSemester))
            {
                semester = parsedSemester;
            }
            string academicYear = ddlFilterYear.SelectedValue;

            DataRow summary = AdminBLL.GetStatusSummary(semester, academicYear);
            if (summary != null)
            {
                lblTongDot.Text = ToSafeIntString(summary["TongDot"]);
                lblChoDuyet.Text = ToSafeIntString(summary["SoChoDuyet"]);
                lblDangMo.Text = ToSafeIntString(summary["SoDangMo"]);
                lblDaChot.Text = ToSafeIntString(summary["SoDaChot"]);
                lblTuChoi.Text = ToSafeIntString(summary["SoTuChoi"]);
                lblDaHuy.Text = ToSafeIntString(summary["SoDaHuy"]);
            }

            DataTable lecturerStats = AdminBLL.GetStatsByLecturer(semester, academicYear);
            gvByLecturer.DataSource = lecturerStats;
            gvByLecturer.DataBind();
            pnlNoLecturerStats.Visible = lecturerStats.Rows.Count == 0;

            DataTable semesterStats = AdminBLL.GetStatsBySemester(semester, academicYear);
            gvBySemester.DataSource = semesterStats;
            gvBySemester.DataBind();
            pnlNoSemesterStats.Visible = semesterStats.Rows.Count == 0;
        }

        private static string ToSafeIntString(object value)
        {
            return value == null || value == DBNull.Value ? "0" : Convert.ToInt32(value).ToString();
        }
    }
}

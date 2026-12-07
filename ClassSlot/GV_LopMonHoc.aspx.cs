using System;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_LopMonHoc : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        private string SelectedClassId
        {
            get { return Convert.ToString(ViewState["SelectedClassId"]); }
            set { ViewState["SelectedClassId"] = value; }
        }

        private string EditingClassId
        {
            get { return Convert.ToString(ViewState["EditingClassId"]); }
            set { ViewState["EditingClassId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindClasses();

                // Tự động mở danh sách thành viên của lớp đầu tiên để tiện thao tác ngay
                DataTable dt = LecturerBLL.GetClassesByLecturer(CurrentUserId);
                if (dt.Rows.Count > 0)
                {
                    SelectClass(Convert.ToString(dt.Rows[0]["MaLopMH"]));
                }
            }
        }

        private void BindClasses()
        {
            DataTable dt = LecturerBLL.GetClassesByLecturer(CurrentUserId);
            bool hasRows = dt.Rows.Count > 0;
            pnlNoClass.Visible = !hasRows;
            gvClasses.Visible = hasRows;

            if (hasRows)
            {
                gvClasses.DataSource = dt;
                gvClasses.DataBind();
            }
        }

        private void SelectClass(string classId)
        {
            DataRow row = LecturerBLL.GetClassById(classId, CurrentUserId);
            if (row == null)
            {
                SelectedClassId = string.Empty;
                pnlNoSelectedClass.Visible = true;
                pnlMemberSection.Visible = false;
                return;
            }

            SelectedClassId = classId;
            lblSelectedClassTitle.Text = Server.HtmlEncode(
                string.Format("{0} ({1})", Convert.ToString(row["TenMonHoc"]), classId));
            pnlNoSelectedClass.Visible = false;
            pnlMemberSection.Visible = true;

            BindAvailableStudents();
            BindMembers();
        }

        private void BindAvailableStudents()
        {
            ddlAvailableStudents.Items.Clear();
            ddlAvailableStudents.Items.Add(new ListItem("-- Chọn sinh viên --", ""));

            if (string.IsNullOrEmpty(SelectedClassId)) return;

            DataTable dt = LecturerBLL.GetAvailableStudentsToInvite(SelectedClassId);
            foreach (DataRow row in dt.Rows)
            {
                ddlAvailableStudents.Items.Add(new ListItem(
                    Convert.ToString(row["HienThi"]),
                    Convert.ToString(row["MaND"])));
            }
        }

        private void BindMembers()
        {
            if (string.IsNullOrEmpty(SelectedClassId)) return;

            DataTable dt = LecturerBLL.GetMembersByClass(SelectedClassId, CurrentUserId, ddlMemberStatusFilter.SelectedValue);
            bool hasRows = dt.Rows.Count > 0;
            pnlNoMembers.Visible = !hasRows;
            gvMembers.Visible = hasRows;

            if (hasRows)
            {
                gvMembers.DataSource = dt;
                gvMembers.DataBind();
            }
        }

        protected void btnSaveClass_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            int semester;
            if (!int.TryParse(ddlHocKy.SelectedValue, out semester))
            {
                ShowMessage(pnlMessage, lblMessage, "Học kỳ không hợp lệ.", false);
                return;
            }

            string error;
            bool ok;
            if (string.IsNullOrEmpty(EditingClassId))
            {
                ok = LecturerBLL.CreateClass(txtMaLopMH.Text, txtTenMonHoc.Text, semester, txtNamHoc.Text, CurrentUserId, out error);
                if (ok)
                {
                    string createdId = txtMaLopMH.Text.Trim().ToUpperInvariant();
                    ResetClassForm();
                    BindClasses();
                    SelectClass(createdId);
                    ShowMessage(pnlMessage, lblMessage, "Đã tạo lớp môn học mới thành công.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
            else
            {
                ok = LecturerBLL.UpdateClass(EditingClassId, txtTenMonHoc.Text, semester, txtNamHoc.Text, CurrentUserId, out error);
                if (ok)
                {
                    string updatedId = EditingClassId;
                    ResetClassForm();
                    BindClasses();
                    if (SelectedClassId == updatedId)
                    {
                        SelectClass(updatedId);
                    }
                    ShowMessage(pnlMessage, lblMessage, "Đã cập nhật thông tin lớp môn học.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
        }

        protected void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ResetClassForm();
        }

        private void ResetClassForm()
        {
            EditingClassId = string.Empty;
            txtMaLopMH.Text = string.Empty;
            txtMaLopMH.ReadOnly = false;
            txtTenMonHoc.Text = string.Empty;
            ddlHocKy.SelectedValue = "1";
            txtNamHoc.Text = "2026-2027";
            lblFormTitle.Text = "Tạo lớp môn học mới";
            btnSaveClass.Text = "Tạo lớp môn học";
            btnCancelEdit.Visible = false;
        }

        protected void gvClasses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            pnlMessage.Visible = false;
            string classId = Convert.ToString(e.CommandArgument);

            if (e.CommandName == "SelectClass")
            {
                ddlMemberStatusFilter.SelectedValue = "";
                SelectClass(classId);
            }
            else if (e.CommandName == "EditClass")
            {
                DataRow row = LecturerBLL.GetClassById(classId, CurrentUserId);
                if (row != null)
                {
                    EditingClassId = classId;
                    txtMaLopMH.Text = classId;
                    txtMaLopMH.ReadOnly = true;
                    txtTenMonHoc.Text = Convert.ToString(row["TenMonHoc"]);
                    ddlHocKy.SelectedValue = Convert.ToString(row["HocKy"]);
                    txtNamHoc.Text = Convert.ToString(row["NamHoc"]);
                    lblFormTitle.Text = "Cập nhật lớp " + classId;
                    btnSaveClass.Text = "Lưu thay đổi";
                    btnCancelEdit.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteClass")
            {
                string error;
                if (LecturerBLL.DeleteClassSafe(classId, CurrentUserId, out error))
                {
                    if (SelectedClassId == classId)
                    {
                        SelectedClassId = string.Empty;
                        pnlNoSelectedClass.Visible = true;
                        pnlMemberSection.Visible = false;
                    }
                    if (EditingClassId == classId)
                    {
                        ResetClassForm();
                    }
                    BindClasses();
                    ShowMessage(pnlMessage, lblMessage, "Đã xóa lớp môn học thành công.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
        }

        protected void btnInviteStudent_Click(object sender, EventArgs e)
        {
            pnlMessage.Visible = false;
            if (string.IsNullOrEmpty(SelectedClassId))
            {
                ShowMessage(pnlMessage, lblMessage, "Vui lòng chọn lớp môn học trước khi mời sinh viên.", false);
                return;
            }

            string target = !string.IsNullOrWhiteSpace(txtInviteKeyword.Text)
                ? txtInviteKeyword.Text.Trim()
                : ddlAvailableStudents.SelectedValue;

            string error;
            if (LecturerBLL.InviteStudent(SelectedClassId, CurrentUserId, target, out error))
            {
                txtInviteKeyword.Text = string.Empty;
                BindClasses();
                BindAvailableStudents();
                BindMembers();
                ShowMessage(pnlMessage, lblMessage, "Đã mời sinh viên vào lớp thành công.", true);
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, error, false);
            }
        }

        protected void ddlMemberStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindMembers();
        }

        protected void gvMembers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            pnlMessage.Visible = false;
            string studentId = Convert.ToString(e.CommandArgument);
            string error;

            if (e.CommandName == "ApproveMember")
            {
                if (LecturerBLL.UpdateJoinRequestStatus(SelectedClassId, CurrentUserId, studentId, "DaThamGia", out error))
                {
                    BindClasses();
                    BindAvailableStudents();
                    BindMembers();
                    ShowMessage(pnlMessage, lblMessage, "Đã duyệt sinh viên tham gia lớp.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
            else if (e.CommandName == "RejectMember")
            {
                if (LecturerBLL.UpdateJoinRequestStatus(SelectedClassId, CurrentUserId, studentId, "TuChoi", out error))
                {
                    BindClasses();
                    BindAvailableStudents();
                    BindMembers();
                    ShowMessage(pnlMessage, lblMessage, "Đã từ chối yêu cầu tham gia lớp.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
            else if (e.CommandName == "RemoveMember")
            {
                if (LecturerBLL.RemoveStudentFromClass(SelectedClassId, CurrentUserId, studentId, out error))
                {
                    BindClasses();
                    BindAvailableStudents();
                    BindMembers();
                    ShowMessage(pnlMessage, lblMessage, "Đã gỡ sinh viên khỏi lớp môn học.", true);
                }
                else
                {
                    ShowMessage(pnlMessage, lblMessage, error, false);
                }
            }
        }
    }
}

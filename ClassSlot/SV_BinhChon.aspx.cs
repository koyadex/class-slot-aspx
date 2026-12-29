using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using ClassSlot.BLL;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class SV_BinhChon : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new string[] { "SinhVien" }; }
        }

        private readonly StudentBLL _studentBll = new StudentBLL();

        private int CurrentRequestId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPollPage();
            }
        }

        private void LoadPollPage()
        {
            // Reset toàn bộ panel
            pnlThongBaoLoi.Visible = false;
            pnlThongTinDot.Visible = false;
            pnlChuaVaoLop.Visible = false;
            pnlDaChotHoacHuy.Visible = false;
            pnlKhuVucBinhChon.Visible = false;

            // TRƯỜNG HỢP 1: Kiểm tra id hợp lệ
            if (CurrentRequestId <= 0)
            {
                pnlThongBaoLoi.Visible = true;
                lblThongBaoLoi.Text = "Đường dẫn bình chọn không hợp lệ (thiếu mã yêu cầu).";
                return;
            }

            DataRow req = _studentBll.GetMakeupRequestDetail(CurrentRequestId);
            if (req == null)
            {
                pnlThongBaoLoi.Visible = true;
                lblThongBaoLoi.Text = "Không tìm thấy đợt yêu cầu dạy bù này trong hệ thống.";
                return;
            }

            string trangThaiDot = req["TrangThai"].ToString();
            if (trangThaiDot == "ChoDuyet" || trangThaiDot == "TuChoi")
            {
                pnlThongBaoLoi.Visible = true;
                lblThongBaoLoi.Text = trangThaiDot == "ChoDuyet"
                    ? "Đợt yêu cầu dạy bù này đang chờ Admin kiểm duyệt và cấp phòng, chưa mở bình chọn."
                    : "Đợt yêu cầu dạy bù này đã bị từ chối.";
                return;
            }

            // Hiển thị thông tin đợt yêu cầu
            string maLop = req["MaLopMH"].ToString();
            ViewState["MaLopMH"] = maLop;

            pnlThongTinDot.Visible = true;
            lblTenLop.Text = Server.HtmlEncode(Convert.ToString(req["TenLopMH"]));
            lblMaLop.Text = Server.HtmlEncode(maLop);
            lblTieuDeDot.Text = Server.HtmlEncode(Convert.ToString(req["TieuDe"]));
            lblGiangVien.Text = Server.HtmlEncode(Convert.ToString(req["TenGiangVien"]));
            string phongDuKien = req["PhongHoc"] != DBNull.Value ? Convert.ToString(req["PhongHoc"]).Trim() : string.Empty;
            lblPhongDuKien.Text = Server.HtmlEncode(string.IsNullOrEmpty(phongDuKien) ? "Đang cập nhật" : phongDuKien);
            string lyDo = req["LyDo"] != DBNull.Value ? Convert.ToString(req["LyDo"]).Trim() : string.Empty;
            lblLyDo.Text = Server.HtmlEncode(string.IsNullOrEmpty(lyDo) ? "Không ghi chú" : lyDo);
            litTrangThaiDot.Text = GetStatusBadgeHtml(trangThaiDot);

            // TRƯỜNG HỢP 2: Kiểm tra SV đã vào lớp chưa
            string memberStatus = _studentBll.GetStudentClassStatus(maLop, CurrentUserId);
            if (memberStatus != "DaThamGia")
            {
                pnlChuaVaoLop.Visible = true;
                if (memberStatus == "ChoDuyet")
                {
                    lblTrangThaiChoDuyet.Visible = true;
                    btnXinVaoLopTuBinhChon.Visible = false;
                }
                else
                {
                    lblTrangThaiChoDuyet.Visible = false;
                    btnXinVaoLopTuBinhChon.Visible = true;
                }
                return;
            }

            // TRƯỜNG HỢP 3 & 4: SV đã tham gia lớp
            DataTable dtSlots = _studentBll.GetProposedSlotsForStudent(CurrentRequestId, CurrentUserId);

            if (trangThaiDot == "DangMo")
            {
                // TRƯỜNG HỢP 3: Đang mở bình chọn
                pnlKhuVucBinhChon.Visible = true;
                pnlFormChon.Visible = true;
                colThongKe.Attributes["class"] = "col-lg-6";

                cblKhungGio.Items.Clear();
                foreach (DataRow slot in dtSlots.Rows)
                {
                    DateTime ngayHoc = Convert.ToDateTime(slot["NgayHoc"]);
                    int tietBD = Convert.ToInt32(slot["TietBatDau"]);
                    int tietKT = Convert.ToInt32(slot["TietKetThuc"]);
                    string textHienThi = string.Format("{0:dd/MM/yyyy} — {1}", ngayHoc, PeriodHelper.FormatPeriodRange(tietBD, tietKT));

                    ListItem item = new ListItem(textHienThi, slot["MaKhungGio"].ToString());
                    item.Selected = Convert.ToInt32(slot["DaChon"]) == 1;
                    cblKhungGio.Items.Add(item);
                }

                ucThongKe.BindStatistics(CurrentRequestId, false);
            }
            else if (trangThaiDot == "DaChot" || trangThaiDot == "DaHuy")
            {
                // TRƯỜNG HỢP 4: Đã chốt hoặc đã hủy -> khóa bình chọn
                pnlDaChotHoacHuy.Visible = true;

                if (trangThaiDot == "DaChot")
                {
                    pnlKetQuaChot.Visible = true;
                    pnlKetQuaHuy.Visible = false;
                    lblPhongHocChot.Text = Server.HtmlEncode(string.IsNullOrEmpty(phongDuKien) ? "Đang cập nhật" : phongDuKien);

                    foreach (DataRow slot in dtSlots.Rows)
                    {
                        if (slot["LaKhungGioChot"] != DBNull.Value && Convert.ToBoolean(slot["LaKhungGioChot"]))
                        {
                            DateTime ngayHoc = Convert.ToDateTime(slot["NgayHoc"]);
                            int tietBD = Convert.ToInt32(slot["TietBatDau"]);
                            int tietKT = Convert.ToInt32(slot["TietKetThuc"]);
                            lblKhungGioChot.Text = Server.HtmlEncode(string.Format("{0:dd/MM/yyyy} ({1})", ngayHoc, PeriodHelper.FormatPeriodRange(tietBD, tietKT)));
                            break;
                        }
                    }
                }
                else
                {
                    pnlKetQuaChot.Visible = false;
                    pnlKetQuaHuy.Visible = true;
                }

                // Hiển thị bảng thống kê ở chế độ chỉ xem
                pnlKhuVucBinhChon.Visible = true;
                pnlFormChon.Visible = false;
                colThongKe.Attributes["class"] = "col-12";
                ucThongKe.BindStatistics(CurrentRequestId, false);
            }
        }

        protected void btnXinVaoLopTuBinhChon_Click(object sender, EventArgs e)
        {
            string maLop = ViewState["MaLopMH"] != null ? ViewState["MaLopMH"].ToString() : string.Empty;
            if (string.IsNullOrEmpty(maLop)) return;

            string res = _studentBll.RequestJoinClass(maLop, CurrentUserId);
            if (res == "OK")
            {
                ShowMessage(pnlMessage, lblMessage, "Đã gửi yêu cầu tham gia lớp thành công. Vui lòng chờ giảng viên duyệt.", true);
                LoadPollPage();
            }
            else
            {
                ShowMessage(pnlMessage, lblMessage, res, false);
            }
        }

        protected void btnLuuBinhChon_Click(object sender, EventArgs e)
        {
            // Kiểm tra lại cả trạng thái đợt và tư cách thành viên lớp phòng trường hợp dữ liệu thay đổi trong lúc mở trang
            DataRow req = _studentBll.GetMakeupRequestDetail(CurrentRequestId);
            if (req == null || req["TrangThai"].ToString() != "DangMo")
            {
                ShowMessage(pnlMessage, lblMessage, "Đợt bình chọn này đã đóng hoặc bị hủy, không thể lưu thay đổi.", false);
                LoadPollPage();
                return;
            }

            string maLop = Convert.ToString(req["MaLopMH"]);
            if (_studentBll.GetStudentClassStatus(maLop, CurrentUserId) != "DaThamGia")
            {
                ShowMessage(pnlMessage, lblMessage, "Bạn hiện không phải thành viên chính thức của lớp môn học này.", false);
                LoadPollPage();
                return;
            }

            List<int> selectedIds = new List<int>();
            foreach (ListItem item in cblKhungGio.Items)
            {
                int slotId;
                if (item.Selected && int.TryParse(item.Value, out slotId))
                {
                    selectedIds.Add(slotId);
                }
            }

            string saveError;
            if (!_studentBll.SaveStudentVotes(CurrentRequestId, CurrentUserId, selectedIds, out saveError))
            {
                ShowMessage(pnlMessage, lblMessage, saveError, false);
                LoadPollPage();
                return;
            }

            ShowMessage(pnlMessage, lblMessage, "Đã lưu lựa chọn bình chọn của bạn!", true);

            // Cập nhật lại bảng thống kê ngay lập tức
            ucThongKe.BindStatistics(CurrentRequestId, false);
        }
    }
}

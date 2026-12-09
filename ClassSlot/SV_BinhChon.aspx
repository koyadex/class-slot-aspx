<%@ Page Title="Bình chọn lịch học bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SV_BinhChon.aspx.cs" Inherits="ClassSlot.SV_BinhChon" %>
<%@ Register Src="~/Controls/ucBangThongKe.ascx" TagPrefix="uc" TagName="ucBangThongKe" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Bình chọn lịch học bù - ClassSlot</asp:Content>

<asp:Content ID="HeadC" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .poll-checkbox-list td {
            padding: 0.7rem 0.9rem !important;
        }
        .poll-checkbox-list input[type="checkbox"] {
            margin-right: 0.55rem;
            cursor: pointer;
        }
        .poll-checkbox-list label {
            cursor: pointer;
            margin-bottom: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid py-3">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h4 class="mb-0 fw-bold text-primary">Bình chọn lịch học bù</h4>
            <a href="SV_LopCuaToi.aspx" class="btn btn-outline-secondary btn-sm">Quay lại lớp của tôi</a>
        </div>

        <!-- Khung hiển thị thông báo -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </asp:Panel>

        <!-- TRƯỜNG HỢP 1: ID sai hoặc yêu cầu chưa mở (ChoDuyet / TuChoi) -->
        <asp:Panel ID="pnlThongBaoLoi" runat="server" Visible="false" CssClass="alert alert-warning shadow-sm">
            <h6 class="fw-bold mb-1">Không thể truy cập bảng bình chọn</h6>
            <asp:Label ID="lblThongBaoLoi" runat="server"></asp:Label>
        </asp:Panel>

        <!-- Thông tin chung của lớp & đợt dạy bù (hiện cho TH2, TH3, TH4) -->
        <asp:Panel ID="pnlThongTinDot" runat="server" Visible="false" CssClass="card shadow-sm mb-4">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-start flex-wrap gap-2">
                    <div>
                        <h5 class="fw-bold text-dark mb-1">
                            <asp:Label ID="lblTenLop" runat="server"></asp:Label> 
                            (<asp:Label ID="lblMaLop" runat="server" CssClass="text-primary"></asp:Label>)
                        </h5>
                        <p class="mb-1 fw-semibold text-primary">
                            <asp:Label ID="lblTieuDeDot" runat="server"></asp:Label>
                        </p>
                        <p class="mb-1 text-muted small">
                            Giảng viên: <asp:Label ID="lblGiangVien" runat="server" CssClass="fw-semibold text-dark"></asp:Label>
                            &nbsp;&bull;&nbsp;
                            Phòng học dự kiến: <asp:Label ID="lblPhongDuKien" runat="server" CssClass="badge bg-info text-dark"></asp:Label>
                        </p>
                        <p class="mb-0 text-muted small">
                            Lý do dạy bù: <asp:Label ID="lblLyDo" runat="server" CssClass="text-dark"></asp:Label>
                        </p>
                    </div>
                    <div>
                        <asp:Literal ID="litTrangThaiDot" runat="server"></asp:Literal>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- TRƯỜNG HỢP 2: Sinh viên chưa vào lớp -->
        <asp:Panel ID="pnlChuaVaoLop" runat="server" Visible="false" CssClass="card border-warning shadow-sm">
            <div class="card-body text-center py-4">
                <h5 class="fw-bold text-warning mb-2">Bạn chưa là thành viên chính thức của lớp môn học này</h5>
                <p class="text-muted mb-3">
                    Chỉ những sinh viên đã được giảng viên duyệt vào lớp mới có thể tham gia bình chọn khung giờ học bù.
                </p>
                <asp:Label ID="lblTrangThaiChoDuyet" runat="server" Visible="false" 
                    CssClass="alert alert-info d-inline-block fw-semibold mb-0"
                    Text="Đang chờ giảng viên duyệt vào lớp. Vui lòng quay lại sau khi được chấp nhận."></asp:Label>
                <asp:Button ID="btnXinVaoLopTuBinhChon" runat="server" 
                    Text="Gửi yêu cầu tham gia lớp đến giảng viên" 
                    CssClass="btn btn-primary" OnClick="btnXinVaoLopTuBinhChon_Click" />
            </div>
        </asp:Panel>

        <!-- TRƯỜNG HỢP 4: Đợt đã chốt lịch (DaChot) hoặc đã hủy (DaHuy) -->
        <asp:Panel ID="pnlDaChotHoacHuy" runat="server" Visible="false" CssClass="mb-4">
            <asp:Panel ID="pnlKetQuaChot" runat="server" Visible="false" CssClass="alert alert-success border-success shadow-sm">
                <h5 class="fw-bold mb-2">Lịch học bù chính thức đã được chốt</h5>
                <p class="mb-1 fs-6">
                    <strong>Thời gian học bù:</strong> <asp:Label ID="lblKhungGioChot" runat="server" CssClass="fw-bold text-dark"></asp:Label>
                </p>
                <p class="mb-0 fs-6">
                    <strong>Phòng học:</strong> <asp:Label ID="lblPhongHocChot" runat="server" CssClass="badge bg-success fs-6"></asp:Label>
                </p>
            </asp:Panel>

            <asp:Panel ID="pnlKetQuaHuy" runat="server" Visible="false" CssClass="alert alert-danger shadow-sm">
                <h5 class="fw-bold mb-1">Đợt đề xuất lịch học bù này đã bị hủy</h5>
                <p class="mb-0">Giảng viên đã hủy đợt bình chọn này. Hệ thống đã khóa chức năng bình chọn.</p>
            </asp:Panel>
        </asp:Panel>

        <!-- TRƯỜNG HỢP 3 & 4: Bảng bình chọn (chỉ mở khi DangMo) và Bảng thống kê trực tiếp -->
        <asp:Panel ID="pnlKhuVucBinhChon" runat="server" Visible="false">
            <div class="row g-4">
                <!-- Cột trái: Form chọn khung giờ (ẩn khi đã chốt/hủy) -->
                <asp:Panel ID="pnlFormChon" runat="server" CssClass="col-lg-6">
                    <div class="card shadow-sm h-100">
                        <div class="card-header bg-white fw-semibold">
                            Chọn các khung giờ bạn có thể tham gia
                        </div>
                        <div class="card-body">
                            <p class="text-muted small mb-3">
                                Bạn có thể chọn một hoặc nhiều khung giờ phù hợp nhất với lịch cá nhân.
                            </p>
                            <asp:CheckBoxList ID="cblKhungGio" runat="server" CssClass="table table-bordered poll-checkbox-list mb-3">
                            </asp:CheckBoxList>
                            <asp:Button ID="btnLuuBinhChon" runat="server" Text="Lưu lựa chọn bình chọn" 
                                CssClass="btn btn-primary w-100" OnClick="btnLuuBinhChon_Click" />
                        </div>
                    </div>
                </asp:Panel>

                <!-- Cột phải: Thống kê xếp hạng trực tiếp (ucBangThongKe đã có sẵn khung card bên trong) -->
                <div id="colThongKe" runat="server" class="col-lg-6">
                    <uc:ucBangThongKe ID="ucThongKe" runat="server" />
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>

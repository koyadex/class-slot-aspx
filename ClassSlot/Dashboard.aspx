<%@ Page Title="Tổng quan" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ClassSlot.Dashboard" %>
<%@ Register Src="~/Controls/ucThongBao.ascx" TagPrefix="uc" TagName="ThongBao" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Tổng quan - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
            <h3 class="fw-bold mb-1">Xin chào, <asp:Label ID="lblWelcomeName" runat="server" /></h3>
            <p class="text-muted mb-0">Bảng điều khiển tổng quan lịch học bù theo vai trò của bạn.</p>
        </div>
        <div class="d-flex gap-2">
            <asp:HyperLink ID="lnkQuickAction" runat="server" CssClass="btn btn-primary" Visible="false" />
        </div>
    </div>

    <asp:Panel ID="pnlAccessDenied" runat="server" CssClass="alert alert-warning" Visible="false">
        <i class="bi bi-shield-exclamation me-2"></i>Bạn không có quyền truy cập trang vừa yêu cầu.
    </asp:Panel>

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <div class="card metric-card h-100">
                <div class="card-body d-flex align-items-center justify-content-between gap-3">
                    <div>
                        <div class="text-muted small fw-semibold mb-1"><asp:Label ID="lblCard1Title" runat="server" /></div>
                        <div class="metric-value text-primary"><asp:Label ID="lblCard1Count" runat="server" Text="0" /></div>
                    </div>
                    <span class="metric-icon-box bg-primary bg-opacity-10 text-primary">
                        <i class="bi bi-journal-bookmark-fill"></i>
                    </span>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card metric-card h-100">
                <div class="card-body d-flex align-items-center justify-content-between gap-3">
                    <div>
                        <div class="text-muted small fw-semibold mb-1"><asp:Label ID="lblCard2Title" runat="server" /></div>
                        <div class="metric-value text-warning"><asp:Label ID="lblCard2Count" runat="server" Text="0" /></div>
                    </div>
                    <span class="metric-icon-box bg-warning bg-opacity-10 text-warning">
                        <i class="bi bi-hourglass-split"></i>
                    </span>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card metric-card h-100">
                <div class="card-body d-flex align-items-center justify-content-between gap-3">
                    <div>
                        <div class="text-muted small fw-semibold mb-1"><asp:Label ID="lblCard3Title" runat="server" /></div>
                        <div class="metric-value text-success"><asp:Label ID="lblCard3Count" runat="server" Text="0" /></div>
                    </div>
                    <span class="metric-icon-box bg-success bg-opacity-10 text-success">
                        <i class="bi bi-calendar2-check-fill"></i>
                    </span>
                </div>
            </div>
        </div>
    </div>

    <div class="row g-4">
        <div class="col-lg-7">
            <div class="card">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <span><i class="bi bi-calendar-event text-primary me-2"></i>Các đợt dạy bù gần đây</span>
                </div>
                <div class="card-body p-0">
                    <asp:Panel ID="pnlNoRecent" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                        Chưa có đợt dạy bù nào để hiển thị.
                    </asp:Panel>
                    <div class="table-responsive">
                        <asp:GridView ID="gvRecent" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-hover align-middle mb-0"
                            GridLines="None">
                            <Columns>
                                <asp:TemplateField HeaderText="Lớp môn học">
                                    <ItemTemplate>
                                        <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("TenMonHoc"))) %></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("MaLopMH"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TieuDe" HeaderText="Tiêu đề" />
                                <asp:TemplateField HeaderText="Phòng">
                                    <ItemTemplate>
                                        <%# string.IsNullOrEmpty(Convert.ToString(Eval("PhongHoc"))) ? "<span class='text-muted'>—</span>" : Server.HtmlEncode(Convert.ToString(Eval("PhongHoc"))) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <%# ClassSlot.Core.BasePage.GetStatusBadgeHtml(Convert.ToString(Eval("TrangThai"))) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <a class="btn btn-sm btn-outline-primary" href='<%# GetDetailUrl(Eval("MaYeuCau")) %>'>Mở</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-lg-5" id="thongbao">
            <uc:ThongBao ID="ucThongBao" runat="server" MaxItems="10" />
        </div>
    </div>
</asp:Content>

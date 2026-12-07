<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucThongBao.ascx.cs" Inherits="ClassSlot.Controls.ucThongBao" %>
<div class="card">
    <div class="card-header d-flex justify-content-between align-items-center">
        <span><i class="bi bi-bell-fill text-primary me-2"></i>Thông báo của bạn</span>
        <asp:LinkButton ID="btnMarkAllRead" runat="server" CssClass="btn btn-sm btn-outline-secondary"
            OnClick="btnMarkAllRead_Click" CausesValidation="false">
            Đánh dấu tất cả đã đọc
        </asp:LinkButton>
    </div>
    <div class="card-body p-0">
        <asp:Panel ID="pnlEmpty" runat="server" CssClass="p-5 text-center text-muted" Visible="false">
            <div class="d-inline-flex align-items-center justify-content-center rounded-circle bg-light text-secondary mb-2" style="width: 48px; height: 48px;">
                <i class="bi bi-bell-slash fs-5"></i>
            </div>
            <div class="fw-semibold text-dark small">Chưa có thông báo mới</div>
            <div class="small">Các cập nhật về duyệt yêu cầu, mở bảng chọn và chốt lịch sẽ xuất hiện tại đây.</div>
        </asp:Panel>
        <asp:Repeater ID="rptThongBao" runat="server" OnItemCommand="rptThongBao_ItemCommand">
            <HeaderTemplate>
                <div class="list-group list-group-flush">
            </HeaderTemplate>
            <ItemTemplate>
                <div class='<%# Convert.ToBoolean(Eval("DaDoc")) ? "list-group-item notif-read" : "list-group-item notif-unread" %>'>
                    <div class="d-flex justify-content-between align-items-start gap-2">
                        <div class="flex-grow-1">
                            <div class='<%# Convert.ToBoolean(Eval("DaDoc")) ? "text-body" : "fw-semibold text-dark" %>'>
                                <%# Server.HtmlEncode(Convert.ToString(Eval("NoiDung"))) %>
                            </div>
                            <div class="small text-muted mt-1">
                                <i class="bi bi-clock me-1"></i><%# Convert.ToDateTime(Eval("NgayTao")).ToString("dd/MM/yyyy HH:mm") %>
                                <asp:HyperLink ID="lnkDetail" runat="server"
                                    Visible='<%# Eval("MaYeuCau") != DBNull.Value %>'
                                    NavigateUrl='<%# GetTargetUrl(Eval("MaYeuCau")) %>'
                                    CssClass="ms-3 text-decoration-none fw-semibold">
                                    Xem chi tiết <i class="bi bi-arrow-right-short"></i>
                                </asp:HyperLink>
                            </div>
                        </div>
                        <asp:LinkButton ID="btnMarkRead" runat="server"
                            Visible='<%# !Convert.ToBoolean(Eval("DaDoc")) %>'
                            CommandName="MarkRead"
                            CommandArgument='<%# Eval("MaThongBao") %>'
                            CssClass="btn btn-sm btn-link text-decoration-none p-0 text-nowrap"
                            CausesValidation="false">
                            Đã đọc
                        </asp:LinkButton>
                    </div>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </div>
</div>

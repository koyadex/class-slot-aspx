<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucBangThongKe.ascx.cs" Inherits="ClassSlot.Controls.ucBangThongKe" %>
<div class="card">
    <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
        <span><i class="bi bi-bar-chart-fill text-success me-2"></i>Thống kê bình chọn theo khung giờ</span>
        <span class="small text-muted">
            <asp:Label ID="lblSummary" runat="server" />
        </span>
    </div>
    <div class="card-body p-0">
        <asp:Panel ID="pnlEmpty" runat="server" CssClass="p-3 text-center text-muted" Visible="false">
            Chưa có khung giờ đề xuất nào cho đợt dạy bù này.
        </asp:Panel>
        <div class="table-responsive">
            <asp:GridView ID="gvThongKe" runat="server"
                AutoGenerateColumns="false"
                CssClass="table table-hover align-middle mb-0"
                GridLines="None"
                OnRowCommand="gvThongKe_RowCommand"
                OnRowDataBound="gvThongKe_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Ngày học">
                        <ItemTemplate>
                            <strong><%# Convert.ToDateTime(Eval("NgayHoc")).ToString("dd/MM/yyyy") %></strong>
                            <div class="small text-muted"><%# GetVietnameseDayOfWeek(Convert.ToDateTime(Eval("NgayHoc"))) %></div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Khung giờ (16 tiết)">
                        <ItemTemplate>
                            <span><%# FormatRange(Eval("TietBatDau"), Eval("TietKetThuc")) %></span>
                            <asp:Literal ID="litFinalBadge" runat="server"
                                Visible='<%# Convert.ToBoolean(Eval("LaKhungGioChot")) %>'
                                Text="&lt;span class='badge bg-success ms-2'&gt;Lịch chính thức&lt;/span&gt;" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Lượt bình chọn">
                        <ItemTemplate>
                            <div class="d-flex align-items-center gap-2">
                                <span class="fw-bold text-primary"><%# Eval("SoLuotChon") %></span>
                                <span class="text-muted small">/ <%# EnrolledCount %> SV</span>
                            </div>
                            <div class="progress mt-1" style="height: 6px; min-width: 120px;">
                                <div class="progress-bar bg-primary" role="progressbar"
                                     style='<%# "width:" + GetVotePercent(Eval("SoLuotChon")) + "%;" %>'></div>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Thao tác">
                        <ItemTemplate>
                            <asp:Button ID="btnChot" runat="server"
                                Text="Chốt lịch này"
                                CommandName="FinalizeSlot"
                                CommandArgument='<%# Eval("MaKhungGio") %>'
                                CssClass="btn btn-sm btn-success"
                                OnClientClick="return confirm('Xác nhận chốt khung giờ này làm lịch học bù chính thức? Hệ thống sẽ khóa bình chọn và gửi thông báo cho cả lớp.');"
                                CausesValidation="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>

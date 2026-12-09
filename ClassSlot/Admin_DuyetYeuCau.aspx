<%@ Page Title="Duyệt yêu cầu dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_DuyetYeuCau.aspx.cs" Inherits="ClassSlot.Admin_DuyetYeuCau" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Duyệt yêu cầu dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Xét duyệt yêu cầu dạy bù &amp; cấp phòng học</h3>
            <p class="text-muted mb-0">Kiểm tra khung giờ giảng viên đề xuất, cấp phòng học để mở bình chọn hoặc từ chối kèm lý do.</p>
        </div>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="card mb-4">
        <div class="card-body py-3">
            <div class="row g-2 align-items-end">
                <div class="col-md-4">
                    <label class="form-label small fw-semibold mb-1">Lọc theo trạng thái</label>
                    <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                        <asp:ListItem Text="Tất cả trạng thái" Value="" />
                        <asp:ListItem Text="Chờ duyệt" Value="ChoDuyet" />
                        <asp:ListItem Text="Đang mở bình chọn" Value="DangMo" />
                        <asp:ListItem Text="Bị từ chối" Value="TuChoi" />
                        <asp:ListItem Text="Đã chốt lịch" Value="DaChot" />
                        <asp:ListItem Text="Đã hủy" Value="DaHuy" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Button ID="btnRefresh" runat="server" Text="Làm mới danh sách" CssClass="btn btn-outline-secondary" OnClick="btnRefresh_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-4">
        <div class="card-header fw-semibold">Danh sách yêu cầu dạy bù</div>
        <div class="card-body p-0">
            <asp:Panel ID="pnlNoRequests" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                Không có yêu cầu dạy bù nào phù hợp điều kiện lọc.
            </asp:Panel>
            <div class="table-responsive">
                <asp:GridView ID="gvRequests" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle mb-0"
                    GridLines="None"
                    OnRowCommand="gvRequests_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="MaYeuCau" HeaderText="#" ItemStyle-CssClass="text-muted fw-semibold" />
                        <asp:TemplateField HeaderText="Lớp môn học">
                            <ItemTemplate>
                                <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("TenMonHoc"))) %></div>
                                <div class="small text-muted">
                                    <code><%# Server.HtmlEncode(Convert.ToString(Eval("MaLopMH"))) %></code>
                                    &bull; HK<%# Eval("HocKy") %> (<%# Server.HtmlEncode(Convert.ToString(Eval("NamHoc"))) %>)
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Giảng viên">
                            <ItemTemplate>
                                <div><%# Server.HtmlEncode(Convert.ToString(Eval("TenGiangVien"))) %></div>
                                <div class="small text-muted"><code><%# Server.HtmlEncode(Convert.ToString(Eval("MaGiangVien"))) %></code></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tiêu đề">
                            <ItemTemplate>
                                <div><%# Server.HtmlEncode(Convert.ToString(Eval("TieuDe"))) %></div>
                                <div class="small text-muted"><%# Eval("SoKhungGio") %> khung giờ đề xuất</div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Phòng học">
                            <ItemTemplate>
                                <%# string.IsNullOrEmpty(Convert.ToString(Eval("PhongHoc")))
                                    ? "<span class=\"text-muted\">Chưa cấp</span>"
                                    : "<span class=\"fw-semibold\">" + Server.HtmlEncode(Convert.ToString(Eval("PhongHoc"))) + "</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <%# ClassSlot.Core.BasePage.GetStatusBadgeHtml(Convert.ToString(Eval("TrangThai"))) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSelectRequest" runat="server"
                                    CommandName="SelectRequest"
                                    CommandArgument='<%# Eval("MaYeuCau") %>'
                                    CssClass="btn btn-sm btn-outline-primary"
                                    CausesValidation="false">Xem &amp; Xử lý</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <asp:Panel ID="pnlDetail" runat="server" Visible="false">
        <div class="card border-primary">
            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                <div>
                    <span class="fw-bold text-primary">Chi tiết yêu cầu #<asp:Label ID="lblDetailId" runat="server" />:</span>
                    <asp:Label ID="lblDetailTitle" runat="server" CssClass="fw-semibold ms-1" />
                </div>
                <asp:Literal ID="litDetailStatus" runat="server" />
            </div>
            <div class="card-body">
                <div class="row g-3 mb-4">
                    <div class="col-md-6">
                        <div class="small text-muted">Lớp môn học</div>
                        <div class="fw-semibold"><asp:Label ID="lblDetailClass" runat="server" /></div>
                    </div>
                    <div class="col-md-6">
                        <div class="small text-muted">Giảng viên</div>
                        <div class="fw-semibold"><asp:Label ID="lblDetailLecturer" runat="server" /></div>
                    </div>
                    <div class="col-md-6">
                        <div class="small text-muted">Lý do nghỉ</div>
                        <div><asp:Label ID="lblDetailReason" runat="server" /></div>
                    </div>
                    <div class="col-md-6">
                        <div class="small text-muted">Thông tin xét duyệt</div>
                        <div><asp:Label ID="lblDetailApprovalInfo" runat="server" /></div>
                    </div>
                    <asp:Panel ID="pnlRejectReasonView" runat="server" Visible="false" CssClass="col-12">
                        <div class="alert alert-danger mb-0">
                            <strong>Lý do từ chối:</strong> <asp:Label ID="lblDetailRejectReason" runat="server" />
                        </div>
                    </asp:Panel>
                </div>

                <h6 class="fw-bold mb-2">Các khung giờ giảng viên đề xuất</h6>
                <div class="table-responsive mb-4">
                    <asp:GridView ID="gvSlots" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered align-middle mb-0"
                        GridLines="None">
                        <Columns>
                            <asp:TemplateField HeaderText="Ngày học">
                                <ItemTemplate>
                                    <%# Convert.ToDateTime(Eval("NgayHoc")).ToString("dd/MM/yyyy") %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Khung tiết &amp; Giờ học">
                                <ItemTemplate>
                                    <%# Server.HtmlEncode(ClassSlot.BLL.PeriodHelper.FormatPeriodRange(Convert.ToInt32(Eval("TietBatDau")), Convert.ToInt32(Eval("TietKetThuc")))) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Ghi chú">
                                <ItemTemplate>
                                    <%# Convert.ToBoolean(Eval("LaKhungGioChot"))
                                        ? "<span class=\"badge bg-success\">Khung giờ chốt</span>"
                                        : "<span class=\"text-muted\">Đề xuất</span>" %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <asp:Panel ID="pnlActionForms" runat="server" Visible="false">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <div class="card h-100 border-success">
                                <div class="card-header fw-semibold text-success">Duyệt yêu cầu &amp; Cấp phòng học</div>
                                <div class="card-body">
                                    <div class="mb-3">
                                        <label class="form-label fw-semibold">Phòng học <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtPhongHoc" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ví dụ: B1.204" />
                                    </div>
                                    <asp:Button ID="btnApprove" runat="server" Text="Duyệt &amp; Mở bình chọn" CssClass="btn btn-success fw-semibold" OnClick="btnApprove_Click" />
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="card h-100 border-danger">
                                <div class="card-header fw-semibold text-danger">Từ chối yêu cầu</div>
                                <div class="card-body">
                                    <div class="mb-3">
                                        <label class="form-label fw-semibold">Lý do từ chối <span class="text-danger">*</span></label>
                                        <asp:TextBox ID="txtLyDoTuChoi" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Nhập lý do từ chối gửi giảng viên..." />
                                    </div>
                                    <asp:Button ID="btnReject" runat="server" Text="Từ chối yêu cầu" CssClass="btn btn-danger fw-semibold" OnClick="btnReject_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

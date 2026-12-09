<%@ Page Title="Thống kê dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_ThongKe.aspx.cs" Inherits="ClassSlot.Admin_ThongKe" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Thống kê dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Thống kê tổng hợp các đợt dạy bù</h3>
            <p class="text-muted mb-0">Theo dõi số lượng đợt dạy bù theo giảng viên, học kỳ/năm học và đủ 5 trạng thái.</p>
        </div>
    </div>

    <div class="card mb-4">
        <div class="card-body py-3">
            <div class="row g-2 align-items-end">
                <div class="col-md-4">
                    <label class="form-label small fw-semibold mb-1">Năm học</label>
                    <asp:DropDownList ID="ddlFilterYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                </div>
                <div class="col-md-4">
                    <label class="form-label small fw-semibold mb-1">Học kỳ</label>
                    <asp:DropDownList ID="ddlFilterSemester" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                        <asp:ListItem Text="Tất cả học kỳ" Value="" />
                        <asp:ListItem Text="Học kỳ 1" Value="1" />
                        <asp:ListItem Text="Học kỳ 2" Value="2" />
                        <asp:ListItem Text="Học kỳ 3 (Hè)" Value="3" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-4">
                    <asp:Button ID="btnRefresh" runat="server" Text="Làm mới thống kê" CssClass="btn btn-outline-secondary" OnClick="btnRefresh_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <div class="row g-3 mb-4">
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Tổng đợt</div>
                    <div class="fs-4 fw-bold"><asp:Label ID="lblTongDot" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100 border-warning">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Chờ duyệt</div>
                    <div class="fs-4 fw-bold text-warning"><asp:Label ID="lblChoDuyet" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100 border-primary">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Đang mở</div>
                    <div class="fs-4 fw-bold text-primary"><asp:Label ID="lblDangMo" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100 border-success">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Đã chốt</div>
                    <div class="fs-4 fw-bold text-success"><asp:Label ID="lblDaChot" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100 border-danger">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Từ chối</div>
                    <div class="fs-4 fw-bold text-danger"><asp:Label ID="lblTuChoi" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
        <div class="col-6 col-md-4 col-xl-2">
            <div class="card h-100 border-secondary">
                <div class="card-body text-center">
                    <div class="small text-muted mb-1">Đã hủy</div>
                    <div class="fs-4 fw-bold text-secondary"><asp:Label ID="lblDaHuy" runat="server" Text="0" /></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card mb-4">
        <div class="card-header fw-semibold">Thống kê theo giảng viên</div>
        <div class="card-body p-0">
            <asp:Panel ID="pnlNoLecturerStats" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                Chưa có dữ liệu thống kê theo giảng viên.
            </asp:Panel>
            <div class="table-responsive">
                <asp:GridView ID="gvByLecturer" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle mb-0"
                    GridLines="None">
                    <Columns>
                        <asp:TemplateField HeaderText="Giảng viên">
                            <ItemTemplate>
                                <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("TenGiangVien"))) %></div>
                                <div class="small text-muted"><code><%# Server.HtmlEncode(Convert.ToString(Eval("MaGiangVien"))) %></code></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SoLopPhuTrach" HeaderText="Số lớp" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TongDot" HeaderText="Tổng đợt" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoChoDuyet" HeaderText="Chờ duyệt" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDangMo" HeaderText="Đang mở" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDaChot" HeaderText="Đã chốt" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoTuChoi" HeaderText="Từ chối" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDaHuy" HeaderText="Đã hủy" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header fw-semibold">Thống kê theo học kỳ &amp; năm học</div>
        <div class="card-body p-0">
            <asp:Panel ID="pnlNoSemesterStats" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                Chưa có dữ liệu thống kê theo học kỳ.
            </asp:Panel>
            <div class="table-responsive">
                <asp:GridView ID="gvBySemester" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle mb-0"
                    GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="NamHoc" HeaderText="Năm học" ItemStyle-CssClass="fw-semibold" />
                        <asp:TemplateField HeaderText="Học kỳ">
                            <ItemTemplate>Học kỳ <%# Eval("HocKy") %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SoLopMonHoc" HeaderText="Số lớp" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TongDot" HeaderText="Tổng đợt" ItemStyle-CssClass="text-center fw-bold" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoChoDuyet" HeaderText="Chờ duyệt" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDangMo" HeaderText="Đang mở" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDaChot" HeaderText="Đã chốt" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoTuChoi" HeaderText="Từ chối" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                        <asp:BoundField DataField="SoDaHuy" HeaderText="Đã hủy" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>

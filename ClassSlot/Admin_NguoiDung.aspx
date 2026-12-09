<%@ Page Title="Quản lý người dùng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_NguoiDung.aspx.cs" Inherits="ClassSlot.Admin_NguoiDung" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Quản lý người dùng - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Quản lý tài khoản người dùng</h3>
            <p class="text-muted mb-0">Thêm, cập nhật thông tin, khóa/mở tài khoản, đặt lại mật khẩu và xóa an toàn.</p>
        </div>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="card mb-4">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <span class="fw-semibold"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm tài khoản mới" /></span>
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Hủy sửa" CssClass="btn btn-sm btn-outline-secondary"
                        Visible="false" OnClick="btnCancelEdit_Click" CausesValidation="false" />
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Mã người dùng <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMaND" runat="server" CssClass="form-control" MaxLength="20" placeholder="VD: AD002, GV003, 0024410007" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Tên đăng nhập <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" MaxLength="50" />
                    </div>
                    <asp:Panel ID="pnlPasswordCreate" runat="server" CssClass="mb-3">
                        <label class="form-label fw-semibold">Mật khẩu khởi tạo <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" MaxLength="50" placeholder="Tối thiểu 6 ký tự" />
                    </asp:Panel>
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Họ và tên <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Vai trò <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlVaiTro" runat="server" CssClass="form-select">
                            <asp:ListItem Text="Sinh viên" Value="SinhVien" />
                            <asp:ListItem Text="Giảng viên" Value="GiangVien" />
                            <asp:ListItem Text="Admin" Value="Admin" />
                        </asp:DropDownList>
                    </div>
                    <div class="d-grid">
                        <asp:Button ID="btnSaveUser" runat="server" Text="Tạo tài khoản" CssClass="btn btn-primary fw-semibold" OnClick="btnSaveUser_Click" />
                    </div>
                </div>
            </div>

            <asp:Panel ID="pnlResetPassword" runat="server" Visible="false" CssClass="card border-warning">
                <div class="card-header fw-semibold">
                    Đặt lại mật khẩu: <asp:Label ID="lblResetTarget" runat="server" CssClass="text-primary" />
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Mật khẩu mới <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" MaxLength="50" placeholder="Tối thiểu 6 ký tự" />
                    </div>
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnConfirmReset" runat="server" Text="Lưu mật khẩu" CssClass="btn btn-warning fw-semibold flex-grow-1" OnClick="btnConfirmReset_Click" />
                        <asp:Button ID="btnCancelReset" runat="server" Text="Đóng" CssClass="btn btn-outline-secondary" OnClick="btnCancelReset_Click" CausesValidation="false" />
                    </div>
                </div>
            </asp:Panel>
        </div>

        <div class="col-lg-8">
            <div class="card mb-3">
                <div class="card-body py-3">
                    <div class="row g-2 align-items-end">
                        <div class="col-md-4">
                            <label class="form-label small fw-semibold mb-1">Lọc theo vai trò</label>
                            <asp:DropDownList ID="ddlFilterRole" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                                <asp:ListItem Text="Tất cả vai trò" Value="" />
                                <asp:ListItem Text="Admin" Value="Admin" />
                                <asp:ListItem Text="Giảng viên" Value="GiangVien" />
                                <asp:ListItem Text="Sinh viên" Value="SinhVien" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-5">
                            <label class="form-label small fw-semibold mb-1">Tìm kiếm</label>
                            <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" placeholder="Mã, tên đăng nhập, họ tên, email..." />
                        </div>
                        <div class="col-md-3 d-flex gap-2">
                            <asp:Button ID="btnSearch" runat="server" Text="Lọc" CssClass="btn btn-primary flex-grow-1" OnClick="btnSearch_Click" />
                            <asp:Button ID="btnResetFilter" runat="server" Text="Xóa lọc" CssClass="btn btn-outline-secondary" OnClick="btnResetFilter_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header fw-semibold">Danh sách tài khoản</div>
                <div class="card-body p-0">
                    <asp:Panel ID="pnlNoUsers" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                        Không có tài khoản nào phù hợp điều kiện lọc.
                    </asp:Panel>
                    <div class="table-responsive">
                        <asp:GridView ID="gvUsers" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-hover align-middle mb-0"
                            GridLines="None"
                            OnRowCommand="gvUsers_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Mã / Tài khoản">
                                    <ItemTemplate>
                                        <div class="fw-semibold"><code><%# Server.HtmlEncode(Convert.ToString(Eval("MaND"))) %></code></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("TenDangNhap"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Họ tên &amp; Email">
                                    <ItemTemplate>
                                        <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("HoTen"))) %></div>
                                        <div class="small text-muted"><%# Server.HtmlEncode(Convert.ToString(Eval("Email"))) %></div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vai trò">
                                    <ItemTemplate>
                                        <%# GetRoleBadgeHtml(Convert.ToString(Eval("VaiTro"))) %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <%# Convert.ToBoolean(Eval("TrangThai"))
                                            ? "<span class=\"badge bg-success\">Hoạt động</span>"
                                            : "<span class=\"badge bg-secondary\">Đã khóa</span>" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEditUser" runat="server"
                                            CommandName="EditUser"
                                            CommandArgument='<%# Eval("MaND") %>'
                                            CssClass="btn btn-sm btn-outline-primary me-1"
                                            CausesValidation="false">Sửa</asp:LinkButton>
                                        <asp:LinkButton ID="btnToggleStatus" runat="server"
                                            CommandName="ToggleStatus"
                                            CommandArgument='<%# Eval("MaND") %>'
                                            CssClass='<%# Convert.ToBoolean(Eval("TrangThai")) ? "btn btn-sm btn-outline-warning me-1" : "btn btn-sm btn-outline-success me-1" %>'
                                            CausesValidation="false">
                                            <%# Convert.ToBoolean(Eval("TrangThai")) ? "Khóa" : "Mở" %>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnResetPass" runat="server"
                                            CommandName="ResetPass"
                                            CommandArgument='<%# Eval("MaND") %>'
                                            CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CausesValidation="false">Đổi MK</asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteUser" runat="server"
                                            CommandName="DeleteUser"
                                            CommandArgument='<%# Eval("MaND") %>'
                                            CssClass="btn btn-sm btn-outline-danger"
                                            OnClientClick="return confirm('Xác nhận xóa tài khoản này?');"
                                            CausesValidation="false">Xóa</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

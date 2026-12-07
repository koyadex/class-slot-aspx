<%@ Page Title="Lớp môn học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_LopMonHoc.aspx.cs" Inherits="ClassSlot.GV_LopMonHoc" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Lớp môn học - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Quản lý lớp môn học &amp; thành viên</h3>
            <p class="text-muted mb-0">Tạo lớp môn học, mời sinh viên vào lớp và duyệt các yêu cầu xin tham gia.</p>
        </div>
        <a href="GV_TaoYeuCau.aspx" class="btn btn-primary">
            <i class="bi bi-calendar-plus me-1"></i>Tạo yêu cầu dạy bù
        </a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <%-- Cột trái: Form tạo/sửa lớp và danh sách lớp phụ trách --%>
        <div class="col-lg-5">
            <div class="card mb-4">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <span><i class="bi bi-journal-plus text-primary me-2"></i><asp:Label ID="lblFormTitle" runat="server" Text="Tạo lớp môn học mới" /></span>
                    <asp:Button ID="btnCancelEdit" runat="server" Text="Hủy sửa" CssClass="btn btn-sm btn-outline-secondary"
                        Visible="false" OnClick="btnCancelEdit_Click" CausesValidation="false" />
                </div>
                <div class="card-body">
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Mã lớp môn học <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMaLopMH" runat="server" CssClass="form-control" MaxLength="30" placeholder="Ví dụ: LTWEB_HK1_26" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Tên môn học <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTenMonHoc" runat="server" CssClass="form-control" MaxLength="150" placeholder="Ví dụ: Lập trình Web ASPX" />
                    </div>
                    <div class="row g-2 mb-3">
                        <div class="col-5">
                            <label class="form-label fw-semibold">Học kỳ</label>
                            <asp:DropDownList ID="ddlHocKy" runat="server" CssClass="form-select">
                                <asp:ListItem Text="Học kỳ 1" Value="1" />
                                <asp:ListItem Text="Học kỳ 2" Value="2" />
                                <asp:ListItem Text="Học kỳ 3 (Hè)" Value="3" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-7">
                            <label class="form-label fw-semibold">Năm học <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNamHoc" runat="server" CssClass="form-control" MaxLength="20" Text="2026-2027" placeholder="2026-2027" />
                        </div>
                    </div>
                    <div class="d-grid">
                        <asp:Button ID="btnSaveClass" runat="server" Text="Tạo lớp môn học" CssClass="btn btn-primary fw-semibold" OnClick="btnSaveClass_Click" />
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-header">
                    <i class="bi bi-journal-bookmark-fill text-primary me-2"></i>Danh sách lớp môn học của tôi
                </div>
                <div class="card-body p-0">
                    <asp:Panel ID="pnlNoClass" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                        Bạn chưa phụ trách lớp môn học nào. Hãy tạo lớp mới ở khung trên.
                    </asp:Panel>
                    <div class="table-responsive">
                        <asp:GridView ID="gvClasses" runat="server"
                            AutoGenerateColumns="false"
                            CssClass="table table-hover align-middle mb-0"
                            GridLines="None"
                            OnRowCommand="gvClasses_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Lớp môn học">
                                    <ItemTemplate>
                                        <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("TenMonHoc"))) %></div>
                                        <div class="small text-muted">
                                            <code><%# Server.HtmlEncode(Convert.ToString(Eval("MaLopMH"))) %></code>
                                            &bull; HK<%# Eval("HocKy") %> (<%# Server.HtmlEncode(Convert.ToString(Eval("NamHoc"))) %>)
                                        </div>
                                        <div class="mt-1 d-flex gap-1 flex-wrap">
                                            <span class="badge bg-success bg-opacity-75"><%# Eval("SoSVThamGia") %> SV</span>
                                            <asp:PlaceHolder ID="phPending" runat="server" Visible='<%# Convert.ToInt32(Eval("SoSVChoDuyet")) > 0 %>'>
                                                <span class="badge bg-warning text-dark"><%# Eval("SoSVChoDuyet") %> chờ duyệt</span>
                                            </asp:PlaceHolder>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnManageMembers" runat="server"
                                            CommandName="SelectClass"
                                            CommandArgument='<%# Eval("MaLopMH") %>'
                                            CssClass="btn btn-sm btn-outline-primary me-1"
                                            CausesValidation="false">
                                            Thành viên
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnEditClass" runat="server"
                                            CommandName="EditClass"
                                            CommandArgument='<%# Eval("MaLopMH") %>'
                                            CssClass="btn btn-sm btn-outline-secondary me-1"
                                            CausesValidation="false">
                                            Sửa
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="btnDeleteClass" runat="server"
                                            CommandName="DeleteClass"
                                            CommandArgument='<%# Eval("MaLopMH") %>'
                                            CssClass="btn btn-sm btn-outline-danger"
                                            OnClientClick="return confirm('Xác nhận xóa lớp môn học này?');"
                                            CausesValidation="false">
                                            Xóa
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>

        <%-- Cột phải: Quản lý thành viên lớp đang chọn --%>
        <div class="col-lg-7">
            <asp:Panel ID="pnlNoSelectedClass" runat="server" CssClass="card p-5 text-center text-muted">
                <i class="bi bi-people fs-1 mb-2 d-block"></i>
                Chọn nút <strong>Thành viên</strong> ở một lớp môn học bên trái để mời sinh viên hoặc duyệt yêu cầu xin vào lớp.
            </asp:Panel>

            <asp:Panel ID="pnlMemberSection" runat="server" Visible="false">
                <div class="card mb-4">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <span>
                            <i class="bi bi-person-plus-fill text-success me-2"></i>
                            Mời sinh viên vào lớp: <strong class="text-primary"><asp:Label ID="lblSelectedClassTitle" runat="server" /></strong>
                        </span>
                    </div>
                    <div class="card-body">
                        <div class="row g-2 align-items-end">
                            <div class="col-md-5">
                                <label class="form-label small fw-semibold">Chọn từ danh sách SV chưa vào lớp</label>
                                <asp:DropDownList ID="ddlAvailableStudents" runat="server" CssClass="form-select" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label small fw-semibold">Hoặc nhập Mã SV / Username</label>
                                <asp:TextBox ID="txtInviteKeyword" runat="server" CssClass="form-control" placeholder="Ví dụ: SV06 hoặc sv06" />
                            </div>
                            <div class="col-md-3 d-grid">
                                <asp:Button ID="btnInviteStudent" runat="server" Text="+ Mời vào lớp" CssClass="btn btn-success fw-semibold" OnClick="btnInviteStudent_Click" />
                            </div>
                        </div>
                        <div class="form-text mt-2">
                            Sinh viên được giảng viên mời sẽ vào lớp ngay (<code>GV_Moi</code> &rarr; <code>DaThamGia</code>).
                        </div>
                    </div>
                </div>

                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <span><i class="bi bi-people-fill text-primary me-2"></i>Danh sách sinh viên &amp; yêu cầu xin vào lớp</span>
                        <div class="d-flex align-items-center gap-2">
                            <span class="small text-muted">Lọc:</span>
                            <asp:DropDownList ID="ddlMemberStatusFilter" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlMemberStatusFilter_SelectedIndexChanged" Style="width: auto;">
                                <asp:ListItem Text="Tất cả trạng thái" Value="" />
                                <asp:ListItem Text="Chờ duyệt" Value="ChoDuyet" />
                                <asp:ListItem Text="Đã tham gia" Value="DaThamGia" />
                                <asp:ListItem Text="Đã từ chối" Value="TuChoi" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="card-body p-0">
                        <asp:Panel ID="pnlNoMembers" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                            Chưa có sinh viên nào phù hợp bộ lọc trong lớp môn học này.
                        </asp:Panel>
                        <div class="table-responsive">
                            <asp:GridView ID="gvMembers" runat="server"
                                AutoGenerateColumns="false"
                                CssClass="table table-hover align-middle mb-0"
                                GridLines="None"
                                OnRowCommand="gvMembers_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sinh viên">
                                        <ItemTemplate>
                                            <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("HoTen"))) %></div>
                                            <div class="small text-muted">
                                                <code><%# Server.HtmlEncode(Convert.ToString(Eval("MaSinhVien"))) %></code>
                                                &bull; <%# Server.HtmlEncode(Convert.ToString(Eval("LopHanhChinh"))) %>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Nguồn">
                                        <ItemTemplate>
                                            <%# Convert.ToString(Eval("NguonThamGia")) == "GV_Moi"
                                                ? "<span class='badge bg-info text-dark'>GV mời</span>"
                                                : "<span class='badge bg-secondary'>SV xin vào</span>" %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Trạng thái">
                                        <ItemTemplate>
                                            <%# ClassSlot.Core.BasePage.GetStatusBadgeHtml(Convert.ToString(Eval("TrangThai"))) %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Xử lý" ItemStyle-CssClass="text-end text-nowrap">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnApprove" runat="server"
                                                Visible='<%# Convert.ToString(Eval("TrangThai")) != "DaThamGia" %>'
                                                CommandName="ApproveMember"
                                                CommandArgument='<%# Eval("MaSinhVien") %>'
                                                CssClass="btn btn-sm btn-success me-1"
                                                CausesValidation="false">
                                                Duyệt
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnReject" runat="server"
                                                Visible='<%# Convert.ToString(Eval("TrangThai")) == "ChoDuyet" %>'
                                                CommandName="RejectMember"
                                                CommandArgument='<%# Eval("MaSinhVien") %>'
                                                CssClass="btn btn-sm btn-outline-danger me-1"
                                                CausesValidation="false">
                                                Từ chối
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnRemove" runat="server"
                                                Visible='<%# Convert.ToString(Eval("TrangThai")) == "DaThamGia" %>'
                                                CommandName="RemoveMember"
                                                CommandArgument='<%# Eval("MaSinhVien") %>'
                                                CssClass="btn btn-sm btn-outline-secondary"
                                                OnClientClick="return confirm('Xóa sinh viên này khỏi lớp môn học?');"
                                                CausesValidation="false">
                                                Gỡ khỏi lớp
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </div>
</asp:Content>

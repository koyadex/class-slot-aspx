<%@ Page Title="Lớp của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SV_LopCuaToi.aspx.cs" Inherits="ClassSlot.SV_LopCuaToi" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Lớp của tôi - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid py-3">
        <h4 class="mb-3 fw-bold text-primary">Lớp môn học của tôi</h4>

        <!-- Khung hiển thị thông báo -->
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" role="alert">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </asp:Panel>

        <!-- Khu vực tìm kiếm & xin vào lớp -->
        <div class="card shadow-sm mb-4">
            <div class="card-header bg-white fw-semibold">
                Tìm kiếm và tham gia lớp môn học mới
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-center mb-3">
                    <div class="col-md-4">
                        <asp:TextBox ID="txtMaLopSearch" runat="server" CssClass="form-control" placeholder="Nhập mã lớp (VD: LTW26101)..."></asp:TextBox>
                    </div>
                    <div class="col-auto">
                        <asp:Button ID="btnTimKiem" runat="server" Text="Tìm lớp" CssClass="btn btn-primary" OnClick="btnTimKiem_Click" />
                    </div>
                </div>

                <asp:Panel ID="pnlKetQuaTimKiem" runat="server" Visible="false" CssClass="border rounded p-3 bg-light">
                    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2">
                        <div>
                            <h6 class="mb-1 fw-bold">
                                <asp:Label ID="lblSearchMaLop" runat="server"></asp:Label> - 
                                <asp:Label ID="lblSearchTenLop" runat="server"></asp:Label>
                            </h6>
                            <div class="text-muted small">
                                Giảng viên: <asp:Label ID="lblSearchGV" runat="server" CssClass="fw-semibold"></asp:Label> | 
                                Học kỳ <asp:Label ID="lblSearchHK" runat="server"></asp:Label> (<asp:Label ID="lblSearchNH" runat="server"></asp:Label>)
                            </div>
                        </div>
                        <div>
                            <asp:HiddenField ID="hfFoundMaLop" runat="server" />
                            <asp:Label ID="lblSearchStatus" runat="server" CssClass="badge bg-secondary me-2"></asp:Label>
                            <asp:Button ID="btnXinVaoLop" runat="server" Text="Gửi yêu cầu tham gia lớp" CssClass="btn btn-success btn-sm" OnClick="btnXinVaoLop_Click" />
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>

        <!-- Danh sách lớp đã tham gia & chờ duyệt -->
        <div class="card shadow-sm">
            <div class="card-header bg-white fw-semibold">
                Danh sách lớp đã tham gia và đang chờ duyệt
            </div>
            <div class="card-body p-0">
                <div class="table-responsive">
                    <asp:GridView ID="gvLopCuaToi" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-hover align-middle mb-0" GridLines="None"
                        EmptyDataText="Bạn chưa tham gia hoặc gửi yêu cầu vào lớp môn học nào.">
                        <Columns>
                            <asp:BoundField DataField="MaLopMH" HeaderText="Mã lớp" ItemStyle-CssClass="fw-bold text-primary" />
                            <asp:BoundField DataField="TenLopMH" HeaderText="Tên lớp môn học" />
                            <asp:BoundField DataField="TenGiangVien" HeaderText="Giảng viên" />
                            <asp:TemplateField HeaderText="Học kỳ / Năm học">
                                <ItemTemplate>
                                    HK <%# Eval("HocKy") %> (<%# Eval("NamHoc") %>)
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <%# GetStatusBadgeHtml(Eval("TrangThai").ToString()) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

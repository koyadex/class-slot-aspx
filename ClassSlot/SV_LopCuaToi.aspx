<%@ Page Title="Lớp của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SV_LopCuaToi.aspx.cs" Inherits="ClassSlot.SV_LopCuaToi" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Lớp của tôi - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Lớp môn học của tôi</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 3 (Sinh viên)</strong> &mdash; nhánh <code>feat/student-module</code>.
        Triển khai: Hiển thị các lớp đang tham gia (<code>DaThamGia</code>) và đang chờ duyệt (<code>ChoDuyet</code>), tìm lớp theo <code>MaLopMH</code> và gửi yêu cầu xin vào lớp (<code>SV_XinVao</code>).
    </div>
</asp:Content>

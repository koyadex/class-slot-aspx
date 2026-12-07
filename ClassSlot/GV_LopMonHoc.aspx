<%@ Page Title="Lớp môn học" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_LopMonHoc.aspx.cs" Inherits="ClassSlot.GV_LopMonHoc" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Lớp môn học - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Quản lý lớp môn học &amp; thành viên</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 1 (Giảng viên)</strong>. Sẽ triển khai tạo/quản lý lớp môn học, mời sinh viên (<code>GV_Moi</code>) và duyệt/từ chối yêu cầu xin vào lớp (<code>SV_XinVao</code>).
    </div>
</asp:Content>

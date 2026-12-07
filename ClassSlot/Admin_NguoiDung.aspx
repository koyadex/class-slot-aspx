<%@ Page Title="Quản lý người dùng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_NguoiDung.aspx.cs" Inherits="ClassSlot.Admin_NguoiDung" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Quản lý người dùng - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Quản lý tài khoản người dùng</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 2 (Admin)</strong> &mdash; nhánh <code>feat/admin-module</code>.
        Triển khai: Thêm / Sửa / Khóa-Mở tài khoản (<code>TrangThai</code>) / Xóa an toàn / Đặt lại mật khẩu (<code>PasswordHelper</code>) / Lọc theo vai trò.
    </div>
</asp:Content>

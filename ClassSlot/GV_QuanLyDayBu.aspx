<%@ Page Title="Quản lý dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_QuanLyDayBu.aspx.cs" Inherits="ClassSlot.GV_QuanLyDayBu" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Quản lý dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Quản lý các đợt dạy bù &amp; Chốt lịch</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 1 (Giảng viên)</strong>. Sẽ triển khai danh sách đợt dạy bù, copy URL chia sẻ <code>SV_BinhChon.aspx?id=...</code>, nhúng <code>ucBangThongKe</code>, nút Chốt lịch và Hủy đợt.
    </div>
</asp:Content>

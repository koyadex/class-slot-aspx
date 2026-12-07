<%@ Page Title="Thống kê dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_ThongKe.aspx.cs" Inherits="ClassSlot.Admin_ThongKe" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Thống kê dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Thống kê tổng hợp các đợt dạy bù</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 2 (Admin)</strong> &mdash; nhánh <code>feat/admin-module</code>.
        Triển khai: Thống kê số đợt dạy bù theo giảng viên, học kỳ và đủ 5 trạng thái (<code>ChoDuyet</code>, <code>DangMo</code>, <code>DaChot</code>, <code>TuChoi</code>, <code>DaHuy</code>).
    </div>
</asp:Content>

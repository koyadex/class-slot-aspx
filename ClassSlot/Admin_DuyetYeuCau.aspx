<%@ Page Title="Duyệt yêu cầu dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Admin_DuyetYeuCau.aspx.cs" Inherits="ClassSlot.Admin_DuyetYeuCau" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Duyệt yêu cầu dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Xét duyệt yêu cầu dạy bù &amp; cấp phòng học</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 2 (Admin)</strong> &mdash; nhánh <code>feat/admin-module</code>.
        Triển khai: Lọc đủ 5 trạng thái, xem chi tiết khung giờ đề xuất, nhập <code>PhongHoc</code> rồi Duyệt (gửi thông báo cho GV &amp; SV), hoặc nhập <code>LyDoTuChoi</code> rồi Từ chối.
    </div>
</asp:Content>

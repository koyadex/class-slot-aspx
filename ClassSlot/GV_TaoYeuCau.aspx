<%@ Page Title="Tạo yêu cầu dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_TaoYeuCau.aspx.cs" Inherits="ClassSlot.GV_TaoYeuCau" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Tạo yêu cầu dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Đề xuất yêu cầu dạy bù (Lưới 16 tiết/ngày)</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 1 (Giảng viên)</strong>. Sẽ triển khai chọn lớp môn học, bảng lưới tuần Ngày &times; 16 tiết (Sáng 1-6, Chiều 7-11, Tối 12-16) tô xám khung giờ bận và kiểm tra chồng lấn qua <code>OverlapChecker</code>.
    </div>
</asp:Content>

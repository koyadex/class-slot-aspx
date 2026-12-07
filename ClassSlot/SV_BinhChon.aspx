<%@ Page Title="Bình chọn lịch học bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SV_BinhChon.aspx.cs" Inherits="ClassSlot.SV_BinhChon" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Bình chọn lịch học bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <h3 class="fw-bold mb-3">Bình chọn khung giờ học bù</h3>
    <div class="alert alert-info">
        Trang thuộc gói <strong>Thành viên 3 (Sinh viên)</strong> &mdash; nhánh <code>feat/student-module</code>.
        Nhận <code>?id=&lt;MaYeuCau&gt;</code> và xử lý đủ 4 trường hợp: (1) Yêu cầu không tồn tại / <code>ChoDuyet</code> / <code>TuChoi</code>; (2) SV chưa vào lớp hoặc đang <code>ChoDuyet</code>; (3) SV <code>DaThamGia</code> &amp; bảng <code>DangMo</code>; (4) Bảng <code>DaChot</code> hoặc <code>DaHuy</code>.
    </div>
</asp:Content>

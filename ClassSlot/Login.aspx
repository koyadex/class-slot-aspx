<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ClassSlot.Login" %>
<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng nhập - ClassSlot DThU</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="~/Content/site.css?v=20261209b" rel="stylesheet" runat="server" />
</head>
<body class="login-wrapper d-flex align-items-center justify-content-center p-3">
    <form id="form1" runat="server" class="w-100" style="max-width: 440px;">
        <div class="card login-card bg-white p-4 p-sm-4">
            <div class="text-center mb-4">
                <div class="d-inline-flex align-items-center justify-content-center rounded-4 text-white mb-3"
                     style="width: 58px; height: 58px; background: linear-gradient(135deg, #2563eb, #06b6d4); box-shadow: 0 10px 24px rgba(37, 99, 235, 0.35);">
                    <i class="bi bi-calendar2-check-fill fs-3"></i>
                </div>
                <h4 class="fw-bold mb-1">ClassSlot DThU</h4>
                <p class="text-muted small mb-0">Hệ thống quản lý chọn lịch học bù, Trường Đại học Đồng Tháp</p>
            </div>

            <asp:Panel ID="pnlError" runat="server" CssClass="alert alert-danger py-2 small" Visible="false">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label for="txtUsername" class="form-label small fw-semibold">Tên đăng nhập</label>
                <div class="input-group">
                    <span class="input-group-text bg-light text-muted"><i class="bi bi-person"></i></span>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Ví dụ: admin, gv_khoa, sv01" autofocus="autofocus" />
                </div>
            </div>

            <div class="mb-4">
                <label for="txtPassword" class="form-label small fw-semibold">Mật khẩu</label>
                <div class="input-group">
                    <span class="input-group-text bg-light text-muted"><i class="bi bi-lock"></i></span>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu" />
                </div>
            </div>

            <div class="d-grid mb-3">
                <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-primary btn-lg fw-semibold py-2" OnClick="btnLogin_Click" />
            </div>

            <div class="bg-light border rounded-3 p-3 text-muted small">
                <div class="fw-semibold text-dark mb-1"><i class="bi bi-info-circle text-primary me-1"></i>Tài khoản demo (mật khẩu: <code>123456</code>)</div>
                <div>Admin: <code>admin</code> &bull; Giảng viên: <code>gv_khoa</code> &bull; Sinh viên: <code>sv01</code></div>
            </div>
        </div>
    </form>
</body>
</html>

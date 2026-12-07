<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ClassSlot.Login" %>
<!DOCTYPE html>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Đăng nhập - ClassSlot DThU</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="~/Content/site.css" rel="stylesheet" runat="server" />
</head>
<body class="login-wrapper d-flex align-items-center justify-content-center p-3">
    <form id="form1" runat="server" class="w-100" style="max-width: 430px;">
        <div class="card border-0 shadow-lg p-4">
            <div class="text-center mb-4">
                <div class="d-inline-flex align-items-center justify-content-center rounded-circle bg-primary bg-opacity-10 text-primary mb-2" style="width: 56px; height: 56px;">
                    <i class="bi bi-calendar2-check-fill fs-3"></i>
                </div>
                <h4 class="fw-bold mb-1">ClassSlot DThU</h4>
                <p class="text-muted small mb-0">Hệ thống đề xuất &amp; quản lý lịch học bù</p>
            </div>

            <asp:Panel ID="pnlError" runat="server" CssClass="alert alert-danger py-2 small" Visible="false">
                <asp:Label ID="lblError" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label for="txtUsername" class="form-label fw-semibold">Tên đăng nhập</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Ví dụ: admin, gv_khoa, sv01" autofocus="autofocus" />
                </div>
            </div>

            <div class="mb-4">
                <label for="txtPassword" class="form-label fw-semibold">Mật khẩu</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-lock"></i></span>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu" />
                </div>
            </div>

            <div class="d-grid mb-3">
                <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="btn btn-primary btn-lg fw-semibold" OnClick="btnLogin_Click" />
            </div>

            <div class="border-top pt-3 text-muted small">
                <div class="fw-semibold mb-1">Tài khoản thử nghiệm (mật khẩu: <code>123456</code>):</div>
                <div>Admin: <code>admin</code> &bull; GV: <code>gv_khoa</code>, <code>gv_tuan</code> &bull; SV: <code>sv01</code>..<code>sv06</code></div>
            </div>
        </div>
    </form>
</body>
</html>

<%@ Page Title="Quản lý dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_QuanLyDayBu.aspx.cs" Inherits="ClassSlot.GV_QuanLyDayBu" %>
<%@ Register Src="~/Controls/ucBangThongKe.ascx" TagPrefix="uc" TagName="BangThongKe" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Quản lý dạy bù - ClassSlot</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Quản lý các đợt dạy bù &amp; Chốt lịch</h3>
            <p class="text-muted mb-0">Theo dõi trạng thái xét duyệt, chia sẻ đường dẫn bình chọn cho sinh viên, xem thống kê và chốt lịch chính thức.</p>
        </div>
        <a href="GV_TaoYeuCau.aspx" class="btn btn-primary">
            <i class="bi bi-calendar-plus me-1"></i>Tạo yêu cầu dạy bù mới
        </a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <%-- Bộ lọc danh sách đợt dạy bù --%>
    <div class="card mb-4">
        <div class="card-body py-3">
            <div class="row g-2 align-items-end">
                <div class="col-md-5">
                    <label class="form-label small fw-semibold mb-1">Lọc theo lớp môn học</label>
                    <asp:DropDownList ID="ddlFilterClass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
                </div>
                <div class="col-md-4">
                    <label class="form-label small fw-semibold mb-1">Lọc theo trạng thái</label>
                    <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                        <asp:ListItem Text="Tất cả trạng thái" Value="" />
                        <asp:ListItem Text="Đang mở bình chọn" Value="DangMo" />
                        <asp:ListItem Text="Chờ Admin duyệt" Value="ChoDuyet" />
                        <asp:ListItem Text="Đã chốt lịch" Value="DaChot" />
                        <asp:ListItem Text="Bị từ chối" Value="TuChoi" />
                        <asp:ListItem Text="Đã hủy" Value="DaHuy" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3 text-md-end">
                    <asp:Button ID="btnRefresh" runat="server" Text="Làm mới thống kê" CssClass="btn btn-outline-secondary w-100" OnClick="btnRefresh_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <%-- Danh sách các đợt dạy bù --%>
    <div class="card mb-4">
        <div class="card-header">
            <i class="bi bi-list-ul text-primary me-2"></i>Danh sách đợt dạy bù đã tạo
        </div>
        <div class="card-body p-0">
            <asp:Panel ID="pnlNoRequests" runat="server" CssClass="p-4 text-center text-muted" Visible="false">
                Không có đợt dạy bù nào phù hợp điều kiện lọc.
            </asp:Panel>
            <div class="table-responsive">
                <asp:GridView ID="gvRequests" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="table table-hover align-middle mb-0"
                    GridLines="None"
                    OnRowCommand="gvRequests_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="MaYeuCau" HeaderText="#" ItemStyle-CssClass="text-muted fw-semibold" />
                        <asp:TemplateField HeaderText="Lớp môn học">
                            <ItemTemplate>
                                <div class="fw-semibold"><%# Server.HtmlEncode(Convert.ToString(Eval("TenMonHoc"))) %></div>
                                <div class="small text-muted"><code><%# Server.HtmlEncode(Convert.ToString(Eval("MaLopMH"))) %></code></div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tiêu đề">
                            <ItemTemplate>
                                <div><%# Server.HtmlEncode(Convert.ToString(Eval("TieuDe"))) %></div>
                                <div class="small text-muted">
                                    <%# Eval("SoKhungGio") %> khung giờ &bull; <%# Eval("SoSVDaChon") %> SV đã vote
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Phòng học">
                            <ItemTemplate>
                                <%# string.IsNullOrEmpty(Convert.ToString(Eval("PhongHoc")))
                                    ? "<span class='text-muted'>Chưa cấp</span>"
                                    : "<span class='fw-semibold'>" + Server.HtmlEncode(Convert.ToString(Eval("PhongHoc"))) + "</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <%# ClassSlot.Core.BasePage.GetStatusBadgeHtml(Convert.ToString(Eval("TrangThai"))) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Thao tác" ItemStyle-CssClass="text-end text-nowrap">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnViewDetail" runat="server"
                                    CommandName="SelectRequest"
                                    CommandArgument='<%# Eval("MaYeuCau") %>'
                                    CssClass="btn btn-sm btn-outline-primary"
                                    CausesValidation="false">
                                    Chi tiết &amp; Thống kê
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>

    <%-- Khu vực chi tiết đợt dạy bù đang chọn & bảng thống kê chốt lịch --%>
    <asp:Panel ID="pnlDetail" runat="server" Visible="false">
        <div class="card mb-4 border-primary">
            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                <div>
                    <span class="fw-bold text-primary">Đợt dạy bù #<asp:Label ID="lblDetailId" runat="server" />:</span>
                    <asp:Label ID="lblDetailTitle" runat="server" CssClass="fw-semibold ms-1" />
                </div>
                <div class="d-flex align-items-center gap-2">
                    <asp:Literal ID="litDetailStatus" runat="server" />
                    <asp:Button ID="btnCancelRequest" runat="server"
                        Text="Hủy đợt dạy bù"
                        CssClass="btn btn-sm btn-outline-danger"
                        Visible="false"
                        OnClick="btnCancelRequest_Click"
                        OnClientClick="return confirm('Xác nhận hủy đợt dạy bù này? Các khung giờ sẽ được giải phóng và sinh viên (nếu bảng đang mở) sẽ nhận thông báo hủy.');"
                        CausesValidation="false" />
                </div>
            </div>
            <div class="card-body">
                <div class="row g-3 mb-3 small">
                    <div class="col-md-4">
                        <div class="text-muted">Lớp môn học</div>
                        <div class="fw-semibold"><asp:Label ID="lblDetailClass" runat="server" /></div>
                    </div>
                    <div class="col-md-3">
                        <div class="text-muted">Phòng học / Địa điểm</div>
                        <div class="fw-semibold"><asp:Label ID="lblDetailRoom" runat="server" /></div>
                    </div>
                    <div class="col-md-5">
                        <div class="text-muted">Mốc thời gian</div>
                        <div><asp:Label ID="lblDetailDates" runat="server" /></div>
                    </div>
                    <div class="col-12">
                        <div class="text-muted">Lý do nghỉ buổi gốc</div>
                        <div><asp:Label ID="lblDetailReason" runat="server" /></div>
                    </div>
                </div>

                <asp:Panel ID="pnlRejectReason" runat="server" CssClass="alert alert-danger py-2 mb-3 small" Visible="false">
                    <strong>Lý do Admin từ chối:</strong> <asp:Label ID="lblRejectReason" runat="server" />
                </asp:Panel>

                <%-- Hộp chia sẻ URL bình chọn cho sinh viên --%>
                <asp:Panel ID="pnlShareUrl" runat="server" CssClass="bg-light border rounded p-3 mb-3" Visible="false">
                    <label class="form-label small fw-semibold mb-1">
                        <i class="bi bi-share-fill text-primary me-1"></i>Đường dẫn chia sẻ trực tiếp cho sinh viên lớp này:
                    </label>
                    <div class="input-group input-group-sm">
                        <asp:TextBox ID="txtShareUrl" runat="server" CssClass="form-control bg-white" ReadOnly="true" />
                        <button type="button" id="btnCopyShareUrl" class="btn btn-outline-primary" onclick="copyShareUrl()">
                            <i class="bi bi-clipboard me-1"></i>Sao chép link
                        </button>
                    </div>
                    <div class="form-text">
                        Sinh viên đã vào lớp mở link sẽ bình chọn ngay; sinh viên chưa vào lớp sẽ thấy nút gửi yêu cầu tham gia lớp đến bạn.
                    </div>
                </asp:Panel>

                <%-- User Control bảng thống kê bình chọn xếp hạng giảm dần (tích hợp nút Chốt lịch khi DangMo) --%>
                <uc:BangThongKe ID="ucBangThongKe" runat="server" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        function copyShareUrl() {
            var input = document.getElementById('<%= txtShareUrl.ClientID %>');
            var btn = document.getElementById('btnCopyShareUrl');
            if (!input) return;

            var text = input.value;
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(text).then(function () {
                    showCopiedState(btn);
                }).catch(function () {
                    fallbackCopy(input, btn);
                });
            } else {
                fallbackCopy(input, btn);
            }
        }

        function fallbackCopy(input, btn) {
            input.select();
            input.setSelectionRange(0, 99999);
            document.execCommand('copy');
            showCopiedState(btn);
        }

        function showCopiedState(btn) {
            if (!btn) return;
            var oldHtml = btn.innerHTML;
            btn.classList.remove('btn-outline-primary');
            btn.classList.add('btn-success');
            btn.innerHTML = '<i class="bi bi-check2 me-1"></i>Đã sao chép!';
            setTimeout(function () {
                btn.classList.remove('btn-success');
                btn.classList.add('btn-outline-primary');
                btn.innerHTML = oldHtml;
            }, 1800);
        }
    </script>
</asp:Content>

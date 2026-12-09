<%@ Page Title="Tạo yêu cầu dạy bù" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GV_TaoYeuCau.aspx.cs" Inherits="ClassSlot.GV_TaoYeuCau" %>

<asp:Content ID="TitleC" ContentPlaceHolderID="TitleContent" runat="server">Tạo yêu cầu dạy bù - ClassSlot</asp:Content>

<asp:Content ID="HeadC" ContentPlaceHolderID="HeadContent" runat="server">
    <style>
        .schedule-grid th, .schedule-grid td {
            vertical-align: middle;
            text-align: center;
            padding: 0.35rem 0.25rem;
            user-select: none;
        }
        .schedule-grid .period-col {
            position: sticky;
            left: 0;
            z-index: 2;
            text-align: left;
            min-width: 138px;
            background-color: #f8fafc;
            font-size: 0.8rem;
            padding-left: 0.6rem;
            box-shadow: 2px 0 4px rgba(15, 23, 42, 0.06);
        }
        .schedule-grid thead .period-col {
            z-index: 3;
            background-color: #f1f5f9;
        }
        @media (max-width: 575.98px) {
            .schedule-grid .period-col {
                min-width: 112px;
                font-size: 0.74rem;
                padding-left: 0.45rem;
            }
            .schedule-grid .slot-cell {
                min-width: 64px;
                height: 38px;
            }
        }
        .schedule-grid .session-row td {
            background-color: #e2e8f0;
            color: #1e293b;
            font-weight: 700;
            font-size: 0.78rem;
            text-align: left;
            letter-spacing: 0.4px;
            padding: 0.35rem 0.75rem;
        }
        .slot-cell {
            height: 36px;
            border-radius: 6px;
            font-size: 0.75rem;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background-color 0.12s ease, border-color 0.12s ease;
        }
        .slot-free {
            background-color: #ffffff;
            border: 1px dashed #cbd5e1;
            color: #64748b;
            cursor: pointer;
        }
        .slot-free:hover {
            background-color: #dbeafe;
            border-color: #3b82f6;
            color: #1d4ed8;
        }
        .slot-selected {
            background-color: #2563eb !important;
            border: 1px solid #1d4ed8 !important;
            color: #ffffff !important;
            font-weight: 600;
        }
        .slot-busy {
            background: repeating-linear-gradient(45deg, #e5e7eb, #e5e7eb 6px, #f3f4f6 6px, #f3f4f6 12px);
            border: 1px solid #cbd5e1;
            color: #6b7280;
            cursor: not-allowed;
            font-weight: 600;
            font-size: 0.7rem;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            padding: 0 4px;
        }
        .slot-past {
            background-color: #f1f5f9;
            border: 1px solid #e2e8f0;
            color: #94a3b8;
            cursor: not-allowed;
        }
        .legend-box {
            display: inline-block;
            width: 16px;
            height: 16px;
            border-radius: 4px;
            vertical-align: text-bottom;
            margin-right: 4px;
        }
    </style>
</asp:Content>

<asp:Content ID="MainC" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div>
            <h3 class="fw-bold mb-1">Tạo yêu cầu dạy bù mới</h3>
            <p class="text-muted mb-0">Chọn lớp môn học và đánh dấu các khung giờ rảnh trên bảng lưới tuần 16 tiết/ngày (tự động tô xám lịch bận).</p>
        </div>
        <a href="GV_QuanLyDayBu.aspx" class="btn btn-outline-primary">
            <i class="bi bi-list-check me-1"></i>Danh sách đợt dạy bù
        </a>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
        <asp:Label ID="lblMessage" runat="server" />
        <asp:HyperLink ID="lnkCreatedRequest" runat="server" CssClass="alert-link ms-2 fw-bold" Visible="false" Text="Xem đợt dạy bù vừa tạo &rarr;" />
    </asp:Panel>

    <asp:Panel ID="pnlNoClassWarning" runat="server" CssClass="alert alert-warning" Visible="false">
        Bạn chưa có lớp môn học nào. Hãy <a href="GV_LopMonHoc.aspx" class="alert-link">tạo lớp môn học</a> trước khi đề xuất lịch dạy bù.
    </asp:Panel>

    <asp:Panel ID="pnlFormContent" runat="server">
        <%-- Thông tin chung của đợt dạy bù --%>
        <div class="card mb-4">
            <div class="card-header">
                <i class="bi bi-file-earmark-text text-primary me-2"></i>1. Thông tin đợt dạy bù
            </div>
            <div class="card-body">
                <div class="row g-3">
                    <div class="col-md-5">
                        <label class="form-label fw-semibold">Lớp môn học <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlLopMonHoc" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-md-7">
                        <label class="form-label fw-semibold">Tiêu đề đợt học bù <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTieuDe" runat="server" CssClass="form-control" MaxLength="200" placeholder="Ví dụ: Học bù buổi thực hành tuần 11" />
                    </div>
                    <div class="col-12">
                        <label class="form-label fw-semibold">Lý do nghỉ buổi học gốc</label>
                        <asp:TextBox ID="txtLyDoNghi" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Ví dụ: Giảng viên đi công tác hội nghị khoa học..." />
                    </div>
                </div>
            </div>
        </div>

        <%-- Bảng lưới tuần 16 tiết --%>
        <div class="card mb-4">
            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                <span><i class="bi bi-grid-3x3-gap-fill text-primary me-2"></i>2. Chọn khung giờ rảnh trên lưới tuần (16 tiết/ngày)</span>
                <div class="btn-group btn-group-sm" role="group">
                    <asp:Button ID="btnPrevWeek" runat="server" Text="&laquo; Tuần trước" CssClass="btn btn-outline-secondary" OnClick="btnPrevWeek_Click" CausesValidation="false" />
                    <asp:Button ID="btnCurrentWeek" runat="server" Text="Tuần này" CssClass="btn btn-outline-primary" OnClick="btnCurrentWeek_Click" CausesValidation="false" />
                    <asp:Button ID="btnNextWeek" runat="server" Text="Tuần sau &raquo;" CssClass="btn btn-outline-secondary" OnClick="btnNextWeek_Click" CausesValidation="false" />
                </div>
            </div>
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
                    <div class="fw-semibold text-primary">
                        <i class="bi bi-calendar-week me-1"></i>Tuần đang xem: <asp:Label ID="lblWeekRange" runat="server" />
                    </div>
                    <div class="small d-flex flex-wrap gap-3">
                        <span><span class="legend-box slot-free"></span>Trống (click/kéo để chọn)</span>
                        <span><span class="legend-box slot-selected"></span>Đang chọn</span>
                        <span><span class="legend-box slot-busy"></span>Đã bận (không thể chọn)</span>
                        <span><span class="legend-box slot-past"></span>Ngày đã qua</span>
                    </div>
                </div>

                <asp:Panel ID="pnlBusyHint" runat="server" CssClass="alert alert-light border small py-2 mb-3" Visible="false">
                    <i class="bi bi-info-circle text-primary me-1"></i>
                    <strong>Lịch bận hiện tại của bạn:</strong>
                    <asp:Label ID="lblBusyHint" runat="server" />
                </asp:Panel>

                <div class="table-responsive">
                    <asp:Literal ID="litScheduleGrid" runat="server" />
                </div>

                <div class="form-text mt-2">
                    <strong>Lưu ý nghiệp vụ:</strong> Mỗi cụm tiết liền kề bạn tô trong cùng một buổi sẽ trở thành <strong>1 phương án buổi dạy bù liên tiếp</strong> (ví dụ: Tiết 1–4 buổi Sáng) để sinh viên bình chọn tham gia trọn buổi. Hệ thống tự động <strong>tách riêng theo buổi</strong> (Sáng 1-6 | Chiều 7-11 | Tối 12-16). Click hoặc nhấn giữ chuột kéo chọn nhiều tiết; các tiết có dấu <code>*</code> (tiết 6, 15, 16) là tiết phát sinh khi cần thiết.
                </div>
            </div>
        </div>

        <%-- Xem trước danh sách khung giờ đã chọn & nút gửi duyệt --%>
        <div class="card">
            <div class="card-header d-flex justify-content-between align-items-center flex-wrap gap-2">
                <span><i class="bi bi-check2-circle text-success me-2"></i>3. Danh sách khung giờ sẽ gửi duyệt (<span id="selectedRangeCount">0</span> khung)</span>
                <button type="button" id="btnClearSelection" class="btn btn-sm btn-outline-danger">Xóa toàn bộ ô đã chọn</button>
            </div>
            <div class="card-body">
                <asp:HiddenField ID="hfSelectedCells" runat="server" />
                <div id="previewContainer" class="mb-3">
                    <span class="text-muted small">Chưa có khung giờ nào được chọn. Hãy click vào các ô trống trên bảng lưới phía trên.</span>
                </div>
                <div class="d-flex justify-content-end gap-2">
                    <asp:Button ID="btnSubmitRequest" runat="server" Text="Gửi yêu cầu lên Admin duyệt" CssClass="btn btn-primary btn-lg fw-semibold" OnClick="btnSubmitRequest_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

<asp:Content ID="ScriptsC" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        (function () {
            var hf = document.getElementById('<%= hfSelectedCells.ClientID %>');
            var previewEl = document.getElementById('previewContainer');
            var countEl = document.getElementById('selectedRangeCount');
            var clearBtn = document.getElementById('btnClearSelection');
            if (!hf || !previewEl) return;

            var periodMeta = {
                1:  { s: 'Sang',  sl: 'Sáng',  st: '07:00', et: '07:50' },
                2:  { s: 'Sang',  sl: 'Sáng',  st: '07:50', et: '08:40' },
                3:  { s: 'Sang',  sl: 'Sáng',  st: '08:45', et: '09:35' },
                4:  { s: 'Sang',  sl: 'Sáng',  st: '09:40', et: '10:30' },
                5:  { s: 'Sang',  sl: 'Sáng',  st: '10:30', et: '11:20' },
                6:  { s: 'Sang',  sl: 'Sáng',  st: '11:20', et: '12:10' },
                7:  { s: 'Chieu', sl: 'Chiều', st: '13:00', et: '13:50' },
                8:  { s: 'Chieu', sl: 'Chiều', st: '13:50', et: '14:40' },
                9:  { s: 'Chieu', sl: 'Chiều', st: '14:45', et: '15:35' },
                10: { s: 'Chieu', sl: 'Chiều', st: '15:40', et: '16:30' },
                11: { s: 'Chieu', sl: 'Chiều', st: '16:30', et: '17:20' },
                12: { s: 'Toi',   sl: 'Tối',   st: '17:30', et: '18:20' },
                13: { s: 'Toi',   sl: 'Tối',   st: '18:20', et: '19:10' },
                14: { s: 'Toi',   sl: 'Tối',   st: '19:10', et: '20:00' },
                15: { s: 'Toi',   sl: 'Tối',   st: '20:00', et: '20:50' },
                16: { s: 'Toi',   sl: 'Tối',   st: '20:50', et: '21:40' }
            };

            var selectedSet = new Set();
            if (hf.value) {
                hf.value.split(',').forEach(function (k) {
                    if (k) selectedSet.add(k);
                });
            }

            var isDragging = false;
            var dragModeAdd = true;

            function syncHiddenField() {
                hf.value = Array.from(selectedSet).sort().join(',');
            }

            function formatDateVN(isoDate) {
                var p = isoDate.split('-');
                return p.length === 3 ? (p[2] + '/' + p[1] + '/' + p[0]) : isoDate;
            }

            function buildGroupedRanges() {
                var byDate = {};
                selectedSet.forEach(function (key) {
                    var parts = key.split('|');
                    if (parts.length !== 2) return;
                    var d = parts[0];
                    var period = parseInt(parts[1], 10);
                    if (!byDate[d]) byDate[d] = [];
                    byDate[d].push(period);
                });

                var ranges = [];
                Object.keys(byDate).sort().forEach(function (d) {
                    var arr = byDate[d].sort(function (a, b) { return a - b; });
                    var start = arr[0], prev = arr[0];
                    for (var i = 1; i < arr.length; i++) {
                        var cur = arr[i];
                        // Tách riêng theo buổi (Sáng/Chiều/Tối) khớp PeriodHelper ở Backend
                        if (cur !== prev + 1 || periodMeta[cur].s !== periodMeta[prev].s) {
                            ranges.push({ date: d, start: start, end: prev });
                            start = cur;
                        }
                        prev = cur;
                    }
                    ranges.push({ date: d, start: start, end: prev });
                });
                return ranges;
            }

            function syncGridClasses() {
                document.querySelectorAll('.slot-free[data-cell]').forEach(function (el) {
                    var key = el.getAttribute('data-cell');
                    if (selectedSet.has(key)) {
                        el.classList.add('slot-selected');
                        el.textContent = '✓ Chọn';
                    } else {
                        el.classList.remove('slot-selected');
                        el.textContent = '';
                    }
                });
            }

            function renderPreview() {
                syncHiddenField();
                syncGridClasses();

                var ranges = buildGroupedRanges();
                countEl.textContent = ranges.length;

                if (ranges.length === 0) {
                    previewEl.innerHTML = '<span class="text-muted small">Chưa có khung giờ nào được chọn. Hãy click vào các ô trống trên bảng lưới phía trên.</span>';
                    return;
                }

                var html = '<div class="d-flex flex-wrap gap-2">';
                ranges.forEach(function (r) {
                    var mStart = periodMeta[r.start];
                    var mEnd = periodMeta[r.end];
                    html += '<span class="badge bg-primary bg-opacity-10 text-primary border border-primary-subtle px-3 py-2 fs-6 fw-normal d-inline-flex align-items-center gap-2">'
                        + '<span><strong>' + formatDateVN(r.date) + '</strong>: Tiết ' + r.start + '-' + r.end
                        + ' (' + mStart.st + '-' + mEnd.et + ', ' + mStart.sl + ')</span>'
                        + '<button type="button" class="btn-close btn-close-sm remove-range-btn" style="font-size:0.65rem;" '
                        + 'data-date="' + r.date + '" data-start="' + r.start + '" data-end="' + r.end + '" aria-label="Xóa"></button>'
                        + '</span>';
                });
                html += '</div>';
                previewEl.innerHTML = html;

                previewEl.querySelectorAll('.remove-range-btn').forEach(function (btn) {
                    btn.addEventListener('click', function () {
                        var d = this.getAttribute('data-date');
                        var s = parseInt(this.getAttribute('data-start'), 10);
                        var e = parseInt(this.getAttribute('data-end'), 10);
                        for (var p = s; p <= e; p++) {
                            selectedSet.delete(d + '|' + p);
                        }
                        renderPreview();
                    });
                });
            }

            function applyCell(el, add) {
                var key = el.getAttribute('data-cell');
                if (!key) return;
                if (add) selectedSet.add(key);
                else selectedSet.delete(key);
            }

            var skipNextClick = false;
            document.querySelectorAll('.slot-free[data-cell]').forEach(function (el) {
                // Hỗ trợ kéo chọn mượt bằng chuột trên desktop mà vẫn giữ chạm/cuộn tự nhiên trên cảm ứng di động
                el.addEventListener('pointerdown', function (ev) {
                    if (ev.pointerType !== 'mouse' || ev.button !== 0) return;
                    ev.preventDefault();
                    var key = this.getAttribute('data-cell');
                    isDragging = true;
                    skipNextClick = true;
                    dragModeAdd = !selectedSet.has(key);
                    applyCell(this, dragModeAdd);
                    renderPreview();
                });
                el.addEventListener('pointerenter', function (ev) {
                    if (!isDragging || ev.pointerType !== 'mouse') return;
                    applyCell(this, dragModeAdd);
                    renderPreview();
                });
                el.addEventListener('click', function () {
                    if (skipNextClick) {
                        skipNextClick = false;
                        return;
                    }
                    var key = this.getAttribute('data-cell');
                    applyCell(this, !selectedSet.has(key));
                    renderPreview();
                });
            });

            document.addEventListener('pointerup', function () {
                isDragging = false;
            });

            if (clearBtn) {
                clearBtn.addEventListener('click', function () {
                    selectedSet.clear();
                    renderPreview();
                });
            }

            renderPreview();
        })();
    </script>
</asp:Content>

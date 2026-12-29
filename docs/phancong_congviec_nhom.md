# KẾ HOẠCH PHÂN CÔNG CÔNG VIỆC NHÓM — BÀI TẬP LỚN LẬP TRÌNH WEB ASPX

**Đề tài:** Website hỗ trợ đề xuất và quản lý lịch học bù  
**Công nghệ:** ASP.NET WebForm (C#), Visual Studio 2019 trở lên, SQL Server 2016 trở lên  
**Deadline nội bộ (hoàn tất 100% sản phẩm):** Trước ngày **14/12/2026**  
**Ngày báo cáo & nộp bài trên lớp:** **16/12/2026**  

---

## 1. Hướng dẫn chọn vai trò (Dành cho 2 thành viên còn lại)

Nhóm chia việc theo **3 gói độc lập** tương ứng với 3 quyền trên website. Hai thành viên còn lại đọc kỹ mô tả **Gói Thành viên 2** và **Gói Thành viên 3** ở mục 3 bên dưới rồi tự chọn gói phù hợp với mình:

- **Chọn Thành viên 2** nếu bạn thích làm các trang **CRUD chuẩn (Thêm/Sửa/Xóa bằng GridView)**, luồng duyệt đơn của Admin và **vẽ sơ đồ UML** (Use Case, Activity, Diagram CSDL).
- **Chọn Thành viên 3** nếu bạn thích làm **giao diện phía người dùng (Sinh viên)**, xử lý trạng thái bình chọn trực quan và **làm Slide PowerPoint** thuyết trình 15 phút.

### Bảng đăng ký nhận việc (Điền sau khi chốt)

| Vai trò trong nhóm | Mã số sinh viên | Họ và tên | Nhánh Git phụ trách |
| :--- | :--- | :--- | :--- |
| **Thành viên 1 (Tech Lead)** | `[Điền MSSV]` | `[Điền Họ tên]` | `main`, `feat/gv-core` |
| **Thành viên 2 (Admin + UML)** | `[Điền MSSV]` | `[Điền Họ tên]` | `feat/admin-module` |
| **Thành viên 3 (Sinh viên + Slide)** | `[Điền MSSV]` | `[Điền Họ tên]` | `feat/student-module` |

---

## 2. Quy tắc làm việc trên GitHub (Bắt buộc để tránh lỗi vỡ Project)

ASP.NET WebForm lưu danh sách file trong tệp `.csproj`, rất dễ bị xung đột (merge conflict) nếu nhiều người cùng tạo file mới. Cả nhóm tuân thủ đúng 4 quy tắc sau:

1. **Không tự tạo file `.aspx` hay `.cs` mới:** Thành viên 1 sẽ tạo sẵn toàn bộ các tệp `.aspx` rỗng (đầy đủ bộ 3 file `.aspx`, `.aspx.cs`, `.aspx.designer.cs` sinh từ Visual Studio và đã gắn sẵn `Site.Master`) cùng các tệp BLL rỗng trên nhánh `main` ngay từ Ngày 1 (08/12). Thành viên 2 và 3 chỉ mở và viết code bên trong các tệp thuộc gói của mình.
2. **Không sửa tệp dùng chung:** Tuyệt đối không chỉnh sửa `*.csproj`, `Web.config`, `Site.Master`, `DbHelper.cs` *(ghi chú cập nhật: sau khi gộp nhánh, tầng `DbHelper.cs` đã được chuyển sang `ClassSlotDbContext.cs`, `DataTableHelper.cs` và `Models/` dùng EF6 + LINQ)*, `BasePage.cs` hay các User Control (`.ascx`). Nếu cần bổ sung hàm dùng chung hoặc cột CSDL, báo Thành viên 1 cập nhật trên `main` rồi pull về.
3. **Làm việc trên nhánh riêng & tạo Pull Request (PR):** Mỗi người code trên nhánh của mình (`feat/admin-module` hoặc `feat/student-module`), chạy thử không lỗi trên Visual Studio rồi mở Pull Request vào `main` để Thành viên 1 review và merge.
4. **Tận dụng User Control có sẵn:** Các phần hiển thị lặp lại (như hộp thông báo `ucThongBao.ascx` và bảng thống kê bình chọn `ucBangThongKe.ascx`) sẽ do Thành viên 1 dựng sẵn; các bạn chỉ việc kéo thả sử dụng.

---

## 3. Chi tiết công việc từng thành viên

### Thành viên 1 (Tech Lead — Kiến trúc, Cụm Giảng viên & Báo cáo LaTeX)
- **Khung nền & CSDL:**
  - Thiết kế và xuất file `script.sql` (7 bảng chuẩn hóa 3NF, đầy đủ khóa chính, khóa ngoại, ràng buộc `CHECK`/`UNIQUE` và dữ liệu mẫu để cả 3 máy chạy test ngay).
  - Dựng khung Solution ASP.NET WebForm, cấu hình GitHub Repo + Pull Request, tạo `DbHelper.cs` *(ghi chú cập nhật: sau khi gộp nhánh, đã chuyển sang `ClassSlotDbContext.cs`, `DataTableHelper.cs` và `Models/` dùng EF6 + LINQ)*, `PasswordHelper.cs` (băm SHA-256), `BasePage.cs`, `Site.Master`, `Login.aspx`, `Dashboard.aspx` và các User Control dùng chung (`ucThongBao.ascx`, `ucBangThongKe.ascx`).
  - Tạo sẵn toàn bộ các tệp `.aspx` (kèm `.aspx.cs`, `.aspx.designer.cs`) và tệp BLL rỗng cho Thành viên 2 và 3.
- **Cụm Giảng viên (B):**
  - `GV_LopMonHoc.aspx`: Tạo/quản lý lớp môn học; mời sinh viên vào lớp (`GV_Moi`); duyệt/từ chối yêu cầu xin vào lớp (`SV_XinVao`).
  - `GV_TaoYeuCau.aspx` & **`OverlapChecker.cs`**: Chọn lớp môn học, đề xuất các khung giờ rảnh trên **bảng lưới theo tuần (Ngày × 16 tiết: Sáng 1–6, Chiều 7–11, Tối 12–16)**; **tô xám (disable)** các ô tiết B đã bận (gồm tất cả khung của đợt `ChoDuyet`/`DangMo` và chỉ khung `LaKhungGioChot = 1` của đợt `DaChot`), đồng thời chặn trùng khoảng tiết & tự trùng nội bộ ở Backend.
  - `GV_QuanLyDayBu.aspx`: Xem danh sách đợt dạy bù, copy URL chia sẻ (`SV_BinhChon.aspx?id=...`), xem thống kê bình chọn xếp hạng giảm dần, bấm **Chốt lịch** (trong transaction: khóa bình chọn, giải phóng khung thừa + gửi thông báo chính thức) hoặc **Hủy đợt** (gửi thông báo hủy nếu đợt đang mở).
- **Tài liệu & Đóng gói:**
  - Review và merge PR của Thành viên 2 và 3; tích hợp toàn hệ thống.
  - Biên soạn toàn bộ **Quyển báo cáo bằng LaTeX** (nhúng ảnh UML từ Thành viên 2 và ảnh giao diện từ Thành viên 3), biên dịch PDF và in đóng quyển nộp lớp trưởng ngày 16/12.
  - Đóng gói đầy đủ thư mục `Nhom_x_TenDT` nộp lên link lớp.
- **Phần Demo cá nhân trên lớp:** Trình bày thiết kế CSDL, giải thuật chống chồng lấn lịch (`OverlapChecker`) và luồng Giảng viên tạo/chốt lịch.

### Thành viên 2 (Gói Admin + Sơ đồ UML)
- **Nhánh Git:** `feat/admin-module`
- **Các tệp code phụ trách:**
  - `Admin_NguoiDung.aspx` (+ `.cs`): Quản lý tài khoản người dùng (Thêm, Sửa, Khóa/Mở khóa tài khoản qua cột `TrangThai`, chỉ Xóa cứng khi chưa có dữ liệu liên quan tránh lỗi FK, đặt lại mật khẩu có băm SHA-256 bằng `PasswordHelper`, lọc theo vai trò Admin / Giảng viên / Sinh viên).
  - `Admin_DuyetYeuCau.aspx` (+ `.cs`): Hiển thị danh sách yêu cầu dạy bù từ Giảng viên (lọc theo đủ 5 trạng thái `ChoDuyet`, `DangMo`, `TuChoi`, `DaChot`, `DaHuy`); xem chi tiết các khung giờ B đề xuất; nhập ô **Phòng học** rồi bấm **Duyệt** (chuyển trạng thái sang `DangMo` và tự động chèn bản ghi vào bảng `ThongBao` cho B và tất cả SV đã thuộc lớp), hoặc nhập **Lý do từ chối** rồi bấm **Từ chối** (gửi thông báo cho B).
  - `Admin_ThongKe.aspx` (+ `.cs`): Trang thống kê tổng hợp số đợt dạy bù theo giảng viên, học kỳ và đủ 5 trạng thái (`ChoDuyet`, `DangMo`, `DaChot`, `TuChoi`, `DaHuy`).
  - `AdminBLL.cs`: Các hàm xử lý nghiệp vụ tương ứng cho 3 trang trên.
- **Tài liệu hỗ trợ (Không cần đụng LaTeX):**
  - Vẽ đầy đủ bộ **sơ đồ phân tích thiết kế** (xuất ảnh `.png` nền trắng, độ phân giải rõ nét gửi Thành viên 1 chèn vào LaTeX):
    1. Sơ đồ hệ thống tổng quát.
    2. Sơ đồ Use Case tổng quát và các Use Case thành phần (Đăng nhập, Quản lý lớp môn học, Tạo yêu cầu dạy bù, Duyệt yêu cầu, Bình chọn, Chốt lịch).
    3. Sơ đồ hoạt động (Activity Diagram) cho các luồng chính.
    4. Sơ đồ quan hệ CSDL (Database Diagram chụp từ SQL Server Management Studio).
- **Kiểm thử chéo:** Chạy thử và bắt lỗi toàn bộ cụm trang của **Thành viên 3 (Sinh viên)**.
- **Phần Demo cá nhân trên lớp:** Trình bày luồng Admin: tạo/lọc tài khoản → duyệt yêu cầu dạy bù kèm cấp phòng học (và demo thử 1 trường hợp từ chối) → xem trang thống kê.

### Thành viên 3 (Gói Sinh viên + Slide PowerPoint & Ảnh giao diện)
- **Nhánh Git:** `feat/student-module`
- **Các tệp code phụ trách:**
  - `SV_LopCuaToi.aspx` (+ `.cs`): Hiển thị danh sách các lớp môn học sinh viên đang tham gia (`DaThamGia`) và đang chờ duyệt (`ChoDuyet`); ô tìm kiếm theo mã lớp môn học và nút **Gửi yêu cầu tham gia lớp** (`SV_XinVao`).
  - `SV_BinhChon.aspx` (+ `.cs`): Trang nhận tham số URL `SV_BinhChon.aspx?id=<MaYeuCau>`, bắt buộc xử lý đúng đủ **4 trường hợp**:
    1. *Yêu cầu không tồn tại / sai `id` hoặc đang ở trạng thái `ChoDuyet` / `TuChoi`:* Ẩn bảng bình chọn và hiển thị thông báo phù hợp.
    2. *SV chưa tham gia lớp môn học này:* Ẩn bảng bình chọn, hiện thông tin lớp. Nếu chưa từng gửi hoặc từng bị `TuChoi`: hiện nút **"Gửi yêu cầu tham gia lớp đến giảng viên"** (`INSERT` mới hoặc `UPDATE` lại thành `ChoDuyet` để tránh trùng khóa chính). Nếu đang ở trạng thái `ChoDuyet`: hiện thông báo *"Đang chờ giảng viên duyệt vào lớp"* (disable nút gửi lại).
    3. *SV đã thuộc lớp (`DaThamGia`) và bảng đang mở (`DangMo`):* Hiển thị danh sách các khung giờ B đề xuất (kèm giờ tương ứng theo bảng 16 tiết), số lượng bạn cùng lớp đã bình chọn ở từng khung giờ (cập nhật ngay sau mỗi lần bấm lưu), cho phép tick chọn / bỏ chọn (tập con $\le$ số khung giờ B đưa ra, chống chọn trùng).
    4. *Bảng đã chốt (`DaChot`) hoặc đã hủy (`DaHuy`):* **Khóa cứng** toàn bộ checkbox bình chọn, hiển thị nổi bật khung giờ chính thức đã chốt kèm **Phòng học** (hoặc thông báo đợt dạy bù đã bị hủy).
  - `StudentBLL.cs`: Các hàm xử lý nghiệp vụ tương ứng cho 2 trang trên.
- **Tài liệu hỗ trợ (Không cần đụng LaTeX):**
  - Sau khi web hoàn thiện (11/12), chụp bộ **ảnh màn hình giao diện sạch sẽ** (đầy đủ dữ liệu mẫu đẹp mắt cho cả 3 vai trò Admin, Giảng viên, Sinh viên) gửi Thành viên 1 đưa vào Chương 2 LaTeX.
  - Thiết kế **Slide PowerPoint** báo cáo ngắn gọn cho thời lượng **15 phút** gồm: Giới thiệu bài toán, Chức năng chính theo 3 vai trò, Công cụ sử dụng (ASP.NET WebForm + SQL Server), Kỹ thuật/Giải thuật tiêu biểu (Chống chồng lấn lịch & Thống kê thời gian thực), và Kết luận.
- **Kiểm thử chéo:** Chạy thử và bắt lỗi toàn bộ cụm trang của **Thành viên 2 (Admin)**.
- **Phần Demo cá nhân trên lớp:** Trình bày luồng Sinh viên: mở trực tiếp URL bảng chọn khi chưa vào lớp → bấm xin vào lớp → sau khi được duyệt thì vào bình chọn và thấy số liệu thống kê nhảy trực tiếp → xem màn hình bị khóa bình chọn sau khi giảng viên chốt lịch.

---

## 4. Lộ trình tiến độ (07/12 – 16/12/2026)

| Mốc thời gian | Thành viên 1 (Tech Lead) | Thành viên 2 (Admin + UML) | Thành viên 3 (Sinh viên + Slide) |
| :--- | :--- | :--- | :--- |
| **07/12 – 08/12** | Hoàn thiện `script.sql` + dữ liệu mẫu; dựng khung Project, `Site.Master`, User Controls, `Login`, `Dashboard` và các file `.aspx` rỗng; push lên `main`. | Clone repo, cài SQL Server, chạy `script.sql`, đọc kỹ bản đặc tả. | Clone repo, cài SQL Server, chạy `script.sql`, đọc kỹ bản đặc tả. |
| **09/12 – 10/12** | Code xong Cụm Giảng viên + `OverlapChecker.cs`; bắt đầu review PR của TV2 và TV3. | Code xong 3 trang `Admin_*.aspx` + `AdminBLL.cs`, mở Pull Request cuối ngày 10/12. | Code xong 2 trang `SV_*.aspx` + `StudentBLL.cs`, mở Pull Request cuối ngày 10/12. |
| **11/12** | Merge toàn bộ PR vào `main`; kiểm tra tích hợp luồng đầu–cuối (`B tạo` → `A duyệt` → `C vote` → `B chốt`). | Sửa lỗi theo PR Review; vẽ xong bộ **ảnh sơ đồ UML (.png)** gửi TV1. | Sửa lỗi theo PR Review; chụp xong bộ **ảnh giao diện (.png)** gửi TV1. |
| **12/12 – 13/12 (Chốt deadline)** | Viết và biên dịch xong **Quyển báo cáo LaTeX**; chốt file `script.sql` cuối cùng. | Kiểm thử chéo cụm Sinh viên; rà soát lỗi chính tả/số liệu trên bản PDF báo cáo. | Hoàn thành **Slide PowerPoint** 15 phút; kiểm thử chéo cụm Admin. |
| **14/12 – 15/12 (Đệm an toàn)** | Đóng gói thư mục `Nhom_x_TenDT` nộp lên link lớp; in đóng quyển báo cáo. | Luyện chạy thử phần demo cá nhân (2–3 phút). | Luyện demo cá nhân & chạy thử trọn vẹn bài thuyết trình 15 phút cả nhóm. |
| **16/12** | **Nộp quyển báo cáo cho lớp trưởng & Báo cáo demo trên lớp.** | **Báo cáo & Demo cá nhân.** | **Báo cáo & Demo cá nhân.** |

---

## 5. Checklist nghiệm thu trước ngày 14/12

- [ ] Chạy thông suốt 100% luồng: B tạo lớp → C xin vào / B mời → B tạo yêu cầu (tô xám & chặn trùng tiết) → A duyệt + điền phòng học → C nhận thông báo & bình chọn (thống kê nhảy tức thì) → B chốt lịch → C bị khóa bình chọn & thấy lịch chính thức + phòng học.
- [ ] File `script.sql` chạy mới hoàn toàn (drop/create sạch sẽ) không lỗi trên SQL Server 2016+.
- [ ] Thư mục `Nhom_x_TenDT` chứa đủ: Source code nén `.zip`, File demo cá nhân nén (nếu có), `script.sql`, File báo cáo (Word/PDF), File PowerPoint.
- [ ] Quyển báo cáo in hoàn chỉnh sẵn sàng nộp lớp trưởng vào sáng 16/12.

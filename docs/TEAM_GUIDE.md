# TÀI LIỆU TỔNG HỢP DỰ ÁN & PHÂN CÔNG NHÓM — CLASSSLOT (LẬP TRÌNH WEB ASPX)

**Đề tài:** Website hỗ trợ đề xuất và quản lý lịch học bù (**ClassSlot**)  
**Môn học:** Lập trình Web ASPX — Khoa Sư phạm Toán - Tin, Trường Đại học Đồng Tháp  
**Giảng viên hướng dẫn:** ThS. Trần Kim Hương  
**Công nghệ:** ASP.NET WebForm (.NET Framework 4.8, C#), Entity Framework 6.5.2 (Code-First map DB có sẵn) + LINQ, Visual Studio 2019/2022/2026, SQL Server 2016+, Bootstrap 5  
**Repository GitHub:** `https://github.com/koyadex/class-slot-aspx`  
**Deadline nội bộ:** Trước ngày **14/12/2026** &nbsp;|&nbsp; **Ngày báo cáo & nộp bài:** **16/12/2026**

---

## 1. Tổng quan bài toán & 3 vai trò người dùng

Website giải quyết quy trình sắp xếp lịch học bù trên giảng đường đại học: **Giảng viên** đề xuất các khung giờ rảnh (có chống trùng lịch tự động giữa nhiều lớp), **Admin (Giáo vụ)** kiểm duyệt và cấp phòng học, **Sinh viên** nhận thông báo theo đúng lớp môn học, bình chọn khung giờ phù hợp và theo dõi kết quả minh bạch.

> **Lưu ý về khái niệm "Lớp" & Quy ước mã:** Đơn vị quản lý duy nhất của hệ thống là **Lớp môn học (`LopMonHoc`)**, không lưu lớp hành chính/lớp gốc. Quy ước mã chuẩn:
> - **Mã sinh viên (`MaND`, 10 chữ số):** `0024` + `41` *(mã ngành CNTT)* + `0001..0006` (vd: `0024410001`–`0024410006`).
> - **Mã lớp môn học (`MaLopMH`):** `<Viết tắt môn><2 số năm><1 số học kỳ><2 số thứ tự lớp>` (vd: `LTW26101`, `PTTK26101`, `CSDL26101`).

| Ký hiệu | Vai trò (`VaiTro`) | Trách nhiệm chính |
| :---: | :--- | :--- |
| **A** | **Admin (`Admin`)** | Quản lý tài khoản (Thêm/Sửa/Khóa-Mở/Đặt lại mật khẩu), **duyệt yêu cầu dạy bù + điền Phòng học** hoặc **từ chối + nhập lý do**, xem thống kê tổng theo giảng viên, học kỳ và 5 trạng thái. |
| **B** | **Giảng viên (`GiangVien`)** | Tạo & quản lý lớp môn học; **mời (`GV_Moi`)** hoặc **duyệt SV xin vào lớp (`SV_XinVao`)**; đề xuất khung giờ rảnh trên **lưới tuần 16 tiết** (tô xám lịch bận); theo dõi thống kê bình chọn; **chốt lịch chính thức** hoặc **hủy đợt**. |
| **C** | **Sinh viên (`SinhVien`)** | Xin tham gia lớp môn học; nhận thông báo tự động; **bình chọn / chỉnh sửa khung giờ rảnh** khi bảng đang mở; xem thống kê trực tiếp và lịch học bù đã chốt kèm phòng học. |

### Luồng nghiệp vụ chuẩn (6 bước)

```mermaid
flowchart TD
    S1["1. B tạo Yêu cầu dạy bù cho 1 Lớp môn học + chọn khung giờ rảnh (Lưới 16 tiết)"] --> S2["2. TrangThai: ChoDuyet"]
    S2 --> D1{"A xét duyệt?"}
    D1 -- "Từ chối + lý do" --> S3["TrangThai: TuChoi (Giải phóng giờ bận + báo B)"]
    D1 -- "Duyệt + điền Phòng học" --> S4["3. TrangThai: DangMo (Mở bảng chọn + gửi ThongBao cho B và SV trong lớp)"]
    S4 --> S5["4. C bình chọn khung giờ rảnh (C chưa vào lớp phải bấm Xin vào lớp chờ B duyệt)"]
    S5 --> S6["5. Thống kê xếp hạng giảm dần cập nhật ngay sau mỗi lượt bình chọn"]
    S6 --> S7["6. B bấm Chốt lịch (1 khung giờ) hoặc Hủy đợt (DaHuy)"]
    S7 --> S8["TrangThai: DaChot (Khóa cứng bình chọn + giải phóng khung thừa + gửi ThongBao lịch chính thức)"]
```

---

## 2. Quy chuẩn 16 tiết/ngày (Trường ĐH Đồng Tháp) & Ràng buộc cứng

### 2.1. Bảng khung giờ 16 tiết (`PeriodHelper.cs` đã cài sẵn)
| Buổi | Tiết | Khung giờ | Ghi chú |
| :--- | :---: | :--- | :--- |
| **Sáng** | 1 – 2 | `07:00 – 08:40` | Nghỉ giải lao 5 phút sau tiết 2 |
| | 3 | `08:45 – 09:35` | Nghỉ giải lao 5 phút sau tiết 3 |
| | 4 – 5 | `09:40 – 11:20` | |
| | 6 | `11:20 – 12:10` | Phát sinh khi cần thiết |
| **Chiều** | 7 – 8 | `13:00 – 14:40` | Nghỉ giải lao 5 phút sau tiết 8 |
| | 9 | `14:45 – 15:35` | Nghỉ giải lao 5 phút sau tiết 9 |
| | 10 – 11 | `15:40 – 17:20` | |
| **Tối** | 12 – 14 | `17:30 – 20:00` | Mỗi tiết 50 phút (`17:30`, `18:20`, `19:10`) |
| | 15 – 16 | `20:00 – 21:40` | Phát sinh khi cần thiết (`20:00`, `20:50`) |

### 2.2. Các ràng buộc nghiệp vụ cả 3 thành viên bắt buộc tuân thủ
1. **7 bảng CSDL chuẩn 3NF (`database/script.sql`):** `NguoiDung`, `LopMonHoc`, `ThanhVienLop`, `YeuCauDayBu`, `KhungGioDeXuat`, `BinhChon`, `ThongBao`.
2. **Mật khẩu băm SHA-256:** Mọi thao tác đăng nhập, tạo tài khoản, đặt lại mật khẩu đều dùng `PasswordHelper.HashPassword(...)` / `VerifyPassword(...)`.
3. **Khóa tài khoản an toàn (tránh lỗi khóa ngoại FK):** Dùng cột `NguoiDung.TrangThai` (`1` = Hoạt động, `0` = Đã khóa). Chỉ xóa cứng bản ghi `NguoiDung` khi chưa có dữ liệu liên quan ở các bảng khác.
4. **Cơ chế vào lớp (`ThanhVienLop` PK kép `(MaLopMH, MaSinhVien)`):** SV không tự gán mình thành `DaThamGia`. Khi SV từng bị `TuChoi` mà xin vào lại (hoặc GV mời lại SV đang `ChoDuyet`/`TuChoi`), phải dùng `UPDATE` bản ghi cũ thay vì `INSERT` mới để không lỗi trùng khóa chính.
5. **Chống chồng lấn lịch của GV (`OverlapChecker.cs`):**
   - Khung giờ bận của GV = **toàn bộ** khung giờ của các đợt `ChoDuyet`, `DangMo` **VÀ** **chỉ khung giờ `LaKhungGioChot = 1`** của đợt `DaChot` (các khung không được chốt, cùng đợt `TuChoi` và `DaHuy` được giải phóng).
   - Khi GV chọn trên lưới 16 tiết, các tiết liên tiếp tự gom nhưng **tự tách theo buổi** (`Sáng` | `Chiều` | `Tối`).
6. **Khóa bình chọn & Toàn vẹn chốt lịch:** Khi bảng ở `DangMo`, SV được chọn/bỏ chọn tập con các khung giờ B đề xuất (PK kép `(MaKhungGio, MaSinhVien)` chống vote trùng). Khi `DaChot` hoặc `DaHuy`, khóa cứng bình chọn. CSDL đã có Filtered Unique Index `UX_KhungGio_OneChot` đảm bảo mỗi yêu cầu chỉ có tối đa 1 khung giờ chốt.

---

## 3. Phân công công việc nhóm (3 gói độc lập)

### Hướng dẫn chọn gói cho 2 thành viên còn lại
- **Chọn Thành viên 2** nếu bạn thích làm trang **CRUD chuẩn bằng GridView**, luồng duyệt đơn của Admin và **vẽ sơ đồ UML**.
- **Chọn Thành viên 3** nếu bạn thích làm **giao diện người dùng (Sinh viên)**, xử lý các trạng thái bình chọn trực quan và **làm Slide PowerPoint** 15 phút.

### Bảng phân công tổng hợp

| Vai trò | Nhánh Git | Các file code phụ trách (ĐƯỢC PHÉP SỬA) | Tài liệu, Kiểm thử & Demo cá nhân |
| :--- | :--- | :--- | :--- |
| **Thành viên 1**<br>*(Tech Lead)* | `main`,<br>`feat/gv-core` | • Khung nền & CSDL (đã dựng xong trên `main`)<br>• `GV_LopMonHoc.aspx` (+ `.cs`, `.designer.cs`)<br>• `GV_TaoYeuCau.aspx` (+ `.cs`, `.designer.cs`)<br>• `GV_QuanLyDayBu.aspx` (+ `.cs`, `.designer.cs`)<br>• `BLL/LecturerBLL.cs`, `BLL/OverlapChecker.cs` | • Review & merge PR của TV2, TV3.<br>• **Deploy website lên Internet (Azure + Domain).**<br>• Viết **Quyển báo cáo LaTeX** (ghép ảnh UML của TV2 + ảnh UI của TV3) và đóng gói nộp bài.<br>• Demo: CSDL, chống trùng lịch 16 tiết, luồng GV. |
| **Thành viên 2**<br>*(Admin + UML)* | `feat/admin-module` | • `Admin_NguoiDung.aspx` (+ `.cs`, `.designer.cs`)<br>• `Admin_DuyetYeuCau.aspx` (+ `.cs`, `.designer.cs`)<br>• `Admin_ThongKe.aspx` (+ `.cs`, `.designer.cs`)<br>• `BLL/AdminBLL.cs` | • Vẽ bộ **ảnh sơ đồ UML (.png nền trắng)**: Sơ đồ hệ thống, Use Case tổng quát & thành phần, Activity Diagram, Database Diagram (SSMS).<br>• Kiểm thử chéo cụm trang **Sinh viên (TV3)**.<br>• Demo: CRUD tài khoản, duyệt + cấp phòng, từ chối, thống kê. |
| **Thành viên 3**<br>*(Sinh viên + Slide)* | `feat/student-module` | • `SV_LopCuaToi.aspx` (+ `.cs`, `.designer.cs`)<br>• `SV_BinhChon.aspx` (+ `.cs`, `.designer.cs`)<br>• `BLL/StudentBLL.cs` | • Chụp bộ **ảnh màn hình giao diện sạch (.png)** cho cả 3 vai trò gửi TV1 đưa vào báo cáo.<br>• Thiết kế **Slide PowerPoint** thuyết trình 15 phút.<br>• Kiểm thử chéo cụm trang **Admin (TV2)**.<br>• Demo: Mở URL chưa vào lớp → xin vào lớp → bình chọn → bị khóa khi chốt. |

### Chi tiết yêu cầu từng trang cho Thành viên 2 và Thành viên 3

**Gói Thành viên 2 (`feat/admin-module`):**
1. `Admin_NguoiDung.aspx`: Thêm/Sửa người dùng; Khóa/Mở tài khoản (`TrangThai`); Xóa an toàn (kiểm tra ràng buộc FK trước khi xóa cứng); Đặt lại mật khẩu (dùng `PasswordHelper.HashPassword`); lọc theo vai trò (`Admin`, `GiangVien`, `SinhVien`).
2. `Admin_DuyetYeuCau.aspx`: Danh sách yêu cầu dạy bù lọc theo **đủ 5 trạng thái** (`ChoDuyet`, `DangMo`, `TuChoi`, `DaChot`, `DaHuy`); xem chi tiết các khung giờ đề xuất (hiển thị đẹp bằng `PeriodHelper.FormatPeriodRange`); nhập `PhongHoc` rồi bấm **Duyệt** (transaction: cập nhật `DangMo`, `MaNguoiDuyet`, `NgayDuyet` + gọi `NotificationBLL` gửi thông báo cho GV và toàn bộ SV `DaThamGia` trong lớp), hoặc nhập `LyDoTuChoi` rồi bấm **Từ chối** (gửi thông báo cho GV).
3. `Admin_ThongKe.aspx`: Thống kê số đợt dạy bù theo giảng viên, học kỳ/năm học và đủ 5 trạng thái.

**Gói Thành viên 3 (`feat/student-module`):**
1. `SV_LopCuaToi.aspx`: Hiển thị các lớp môn học SV đang `DaThamGia` và `ChoDuyet`; tìm kiếm theo `MaLopMH` và bấm **Gửi yêu cầu tham gia lớp** (`SV_XinVao` — nhớ xử lý `UPDATE` nếu trước đó từng bị `TuChoi`).
2. `SV_BinhChon.aspx?id=<MaYeuCau>`: Bắt buộc xử lý đủ **4 trường hợp**:
   - **(1) `id` sai/không tồn tại hoặc yêu cầu đang `ChoDuyet` / `TuChoi`:** Ẩn bảng chọn, hiện thông báo phù hợp.
   - **(2) SV chưa vào lớp:** Ẩn bảng chọn, hiện thông tin lớp. Nếu chưa gửi hoặc từng bị `TuChoi` → hiện nút **"Gửi yêu cầu tham gia lớp đến giảng viên"**; nếu đang `ChoDuyet` → hiện thông báo *"Đang chờ giảng viên duyệt vào lớp"* (khóa nút gửi lại).
   - **(3) SV `DaThamGia` & bảng `DangMo`:** Hiển thị các khung giờ B đề xuất (dùng `PeriodHelper.FormatPeriodRange`), số lượt chọn cập nhật tức thì (có thể nhúng `ucBangThongKe`), cho phép tick chọn / bỏ chọn và lưu vào `BinhChon` trong transaction.
   - **(4) Bảng `DaChot` hoặc `DaHuy`:** Khóa cứng toàn bộ thao tác bình chọn, hiển thị nổi bật khung giờ chính thức + `PhongHoc` (hoặc thông báo đợt đã bị hủy).

---

## 4. Các thành phần dùng chung TV1 đã dựng sẵn (Chỉ việc gọi dùng)

Toàn bộ khung nền đã có sẵn trên nhánh `main`, TV2 và TV3 **không cần viết lại**:

| Tệp đã dựng sẵn | Công dụng chính |
| :--- | :--- |
| `Site.Master` | Bố cục App Shell chuẩn (Left Sidebar thu gọn được + Sticky Topbar + Breadcrumb + Avatar Dropdown tích hợp **Đổi ảnh đại diện**, **Đổi mật khẩu** và **Đăng xuất**). |
| `DAL/ClassSlotDbContext.cs` | `DbContext` của **Entity Framework 6.5.2** (Code-First map 7 bảng SQL Server có sẵn, tắt initializer); dùng qua `using (var db = new ClassSlotDbContext())`, truy vấn LINQ và giao dịch `db.Database.BeginTransaction()`. |
| `DAL/DataTableHelper.cs` | Tiện ích chuyển kết quả truy vấn LINQ (`IEnumerable<T>` / object) sang `DataTable` hoặc `DataRow` để bind vào control WebForm. |
| `Models/*.cs` | 7 lớp entity ánh xạ trực tiếp 7 bảng CSDL (`NguoiDung`, `LopMonHoc`, `ThanhVienLop`, `YeuCauDayBu`, `KhungGioDeXuat`, `BinhChon`, `ThongBao`). |
| `BLL/PasswordHelper.cs` | `HashPassword(plainText)`, `VerifyPassword(plainText, hash)` (SHA-256). |
| `BLL/PeriodHelper.cs` | `GetAllPeriods()`, `FormatPeriodRange(tietBD, tietKT)` (format chuẩn 16 tiết ĐH Đồng Tháp). |
| `BLL/NotificationBLL.cs` | `CreateNotification(db, ...)`, `NotifyEnrolledStudents(db, ...)` (gửi thông báo qua cùng `ClassSlotDbContext` / transaction). |
| `BLL/PollStatBLL.cs` | `GetSlotRanking(maYeuCau)`, `GetEnrolledStudentCountByRequest`, `GetVotedStudentCount`. |
| `Core/BasePage.cs` | Các trang đã kế thừa sẵn `BasePage` + `AllowedRoles`; có sẵn `CurrentUserId`, `CurrentRole`, `GetStatusBadgeHtml(...)`, `ShowMessage(...)`. |
| `Controls/ucThongBao.ascx` | Hộp thông báo (đã nhúng sẵn trên `Dashboard.aspx`). |
| `Controls/ucBangThongKe.ascx` | Bảng xếp hạng bình chọn kèm thanh tiến độ (`BindStatistics(maYeuCau, showFinalizeButton)`). |

---

## 5. Hướng dẫn cài đặt Local & Quy trình Git (Dành cho TV2 & TV3)

### Bước 1: Chạy CSDL SQL Server
1. Clone repo về máy:
   ```bash
   git clone https://github.com/koyadex/class-slot-aspx.git
   ```
2. Mở SQL Server Management Studio (SSMS), mở file `database/script.sql` và bấm **Execute** (tự tạo DB `QL_LichHocBu` + 7 bảng + dữ liệu mẫu).
3. Mở file **`class-slot-aspx.sln`** bằng Visual Studio (2019/2022/2026), bấm **F5** để chạy thử.
   - *Tài khoản demo & dữ liệu mẫu:* Được khởi tạo sẵn từ `database/script.sql` (đã ẩn thông tin đăng nhập demo trên giao diện và không liệt kê trực tiếp mật khẩu trong tài liệu public).
   - *Nếu máy dùng SQL instance khác `.\SQLEXPRESS`:* sửa tạm chuỗi kết nối trong `ClassSlot/Web.config` để chạy local, **KHÔNG commit `Web.config` lên Git**.

### Bước 2: Quy tắc Git bắt buộc (tránh xung đột `.csproj`)
1. **TUYỆT ĐỐI KHÔNG** tạo thêm file `.aspx`/`.cs` mới và **KHÔNG** sửa các file dùng chung: `ClassSlot.csproj`, `Web.config`, `Site.Master`, `Models/`, `DAL/`, `Core/`, `Controls/`. Cần bổ sung gì hãy nhắn TV1 cập nhật trên `main` rồi pull về.
2. **Làm việc trên nhánh riêng** (nhánh `main` đã bật khóa không cho push trực tiếp):
   ```bash
   # Cập nhật main mới nhất và tạo nhánh riêng (TV2: feat/admin-module | TV3: feat/student-module)
   git checkout main
   git pull origin main
   git checkout -b feat/admin-module

   # Sau khi code xong và chạy thử F5 không lỗi:
   git status
   git add ClassSlot/Admin_*.aspx* ClassSlot/BLL/AdminBLL.cs
   git commit -m "feat(admin): implement user management and request approval"
   git push -u origin feat/admin-module
   ```
3. Lên GitHub mở **Pull Request** từ nhánh của bạn vào `main` để TV1 review và merge.

---

## 6. Lộ trình tiến độ (07/12 – 16/12/2026) & Checklist nghiệm thu

| Mốc thời gian | Thành viên 1 (Tech Lead) | Thành viên 2 (Admin + UML) | Thành viên 3 (Sinh viên + Slide) |
| :--- | :--- | :--- | :--- |
| **07/12 – 08/12** | ✅ Hoàn thiện `script.sql`, khung App Shell (Sidebar + Topbar + Avatar + Đổi mật khẩu), `DAL/BLL/Core`, và toàn bộ Cụm Giảng viên trên `main`. | Clone repo, chạy `script.sql`, đọc kỹ tài liệu này, tách nhánh `feat/admin-module`. | Clone repo, chạy `script.sql`, đọc kỹ tài liệu này, tách nhánh `feat/student-module`. |
| **09/12 – 10/12** | Code xong Cụm Giảng viên (`GV_*` + lưới 16 tiết); review PR của TV2 & TV3. | Code xong 3 trang `Admin_*.aspx` + `AdminBLL.cs`, mở PR cuối ngày 10/12. | Code xong 2 trang `SV_*.aspx` + `StudentBLL.cs`, mở PR cuối ngày 10/12. |
| **11/12** | Merge toàn bộ PR vào `main`; test tích hợp đầu–cuối; **Deploy lên Azure + Domain**. | Sửa theo PR Review; vẽ xong bộ **ảnh UML (.png)** gửi TV1. | Sửa theo PR Review; chụp xong bộ **ảnh UI (.png)** gửi TV1. |
| **12/12 – 13/12** | Hoàn thiện & biên dịch **Quyển báo cáo LaTeX**; chốt `script.sql`. | Test chéo cụm Sinh viên; rà soát chính tả/số liệu báo cáo PDF. | Hoàn thành **Slide PowerPoint 15 phút**; test chéo cụm Admin. |
| **14/12 – 15/12** | Đóng gói `Nhom_x_TenDT` nộp link lớp; in đóng quyển báo cáo. | Luyện chạy thử phần demo cá nhân (2–3 phút). | Luyện demo cá nhân & chạy thử thuyết trình 15 phút cả nhóm. |
| **16/12** | **Nộp quyển báo cáo cho lớp trưởng & Demo trên lớp.** | **Báo cáo & Demo cá nhân.** | **Báo cáo & Demo cá nhân.** |

### Checklist nghiệm thu trước ngày 14/12
- [ ] Chạy thông suốt 100% luồng: B tạo lớp → C xin vào / B mời → B tạo yêu cầu trên lưới 16 tiết (tô xám & chặn trùng) → A duyệt + cấp phòng học → C nhận thông báo & bình chọn (thống kê nhảy tức thì) → B chốt lịch → C bị khóa bình chọn & thấy lịch chính thức + phòng học.
- [ ] `database/script.sql` chạy mới hoàn toàn không lỗi trên SQL Server 2016+ và Azure SQL.
- [ ] Website deploy chạy ổn định trên Internet (Azure + Domain có HTTPS).
- [ ] Thư mục nộp `Nhom_x_TenDT` đủ: Source code `.zip`, `script.sql`, Báo cáo (PDF/Word + bản in đóng quyển), Slide PowerPoint.

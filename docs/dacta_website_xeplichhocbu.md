# ĐẶC TẢ Ý TƯỞNG & YÊU CẦU HỆ THỐNG: WEBSITE HỖ TRỢ ĐỀ XUẤT VÀ QUẢN LÝ LỊCH HỌC BÙ

**Môn học:** Lập trình Web ASPX (Khoa Sư phạm Toán - Tin, Trường Đại học Đồng Tháp)  
**Giảng viên hướng dẫn:** ThS. Trần Kim Hương  
**Công nghệ bắt buộc:** ASP.NET WebForm (C#), Visual Studio 2019 trở lên, SQL Server 2016 trở lên  
**Quy mô thực hiện:** Nhóm 3 sinh viên  

---

## 1. Mục tiêu và Bài toán thực tế

Trong quá trình giảng dạy đại học, khi giảng viên cho lớp nghỉ một số buổi trên lịch học gốc, việc sắp xếp buổi học bù thường gặp nhiều khó khăn: phải nhắn tin thăm dò rời rạc trên nhóm chat, khó tổng hợp khung giờ rảnh chung của sinh viên, dễ xếp chồng lịch dạy bù giữa các lớp khác nhau do cùng một giảng viên phụ trách, và thiếu quy trình duyệt phòng học tập trung từ phía giáo vụ.

Website này được xây dựng như một nền tảng chuyên biệt cho giảng đường (tương tự mô hình khảo sát lịch hẹn nhưng tích hợp quản lý lớp môn học và xét duyệt phòng học) nhằm giải quyết trọn vẹn 3 nhu cầu:
1. **Giảng viên** chủ động đề xuất các khung giờ rảnh của bản thân (có chống trùng lịch tự động), xem thống kê bình chọn cập nhật liên tục và tự ra quyết định chốt lịch.
2. **Admin (Giáo vụ)** kiểm soát yêu cầu dạy bù ngay từ đầu và cấp phòng học tập trung.
3. **Sinh viên** nhận thông báo tự động theo đúng lớp môn học mình tham gia, dễ dàng bình chọn khung giờ phù hợp và theo dõi kết quả minh bạch.

---

## 2. Phân quyền tài khoản (3 vai trò)

Hệ thống chỉ có đúng **3 loại tài khoản** với quyền hạn tách biệt, đăng nhập chung qua một cổng và tự động điều hướng theo vai trò (`Session["VaiTro"]`):

| Ký hiệu | Vai trò | Phạm vi trách nhiệm chính | Quyền hạn đặc trưng |
| :--- | :--- | :--- | :--- |
| **A** | **Admin (Giáo vụ)** | Quản trị hệ thống và kiểm duyệt | Quản lý tài khoản (thêm/sửa/khóa-mở/đặt lại mật khẩu), **xét duyệt hoặc từ chối** yêu cầu dạy bù của B, **điền phòng học / địa điểm** khi duyệt mở bảng chọn, xem thống kê tổng theo giảng viên/học kỳ/trạng thái. |
| **B** | **Giảng viên** | Tổ chức lớp môn học và chốt lịch bù | Tạo/quản lý các lớp môn học mình dạy; **mời (Invite)** hoặc **duyệt yêu cầu xin vào lớp (Join Request)** của C; tạo yêu cầu dạy bù kèm các khung giờ rảnh; theo dõi thống kê trực tiếp; **chốt lịch chính thức** hoặc hủy đợt bù. |
| **C** | **Sinh viên** | Tham gia lớp môn học và bình chọn | Xin vào lớp môn học (hoặc nhận lời mời từ B); nhận thông báo khi lớp có bảng chọn mở; **bình chọn khung giờ rảnh**; xem số lượng bình chọn của các bạn cùng lớp và lịch học bù đã chốt. |

**Quy ước khái niệm "Lớp" & Mã số định danh:**
- **Lớp môn học (`LopMonHoc`):** Đơn vị quản lý duy nhất của hệ thống (không quản lý lớp hành chính/lớp gốc của sinh viên), gắn với môn học, học kỳ và 1 giảng viên phụ trách. Mã lớp môn học đặt theo quy tắc `<Viết tắt môn><2 số năm học><1 số học kỳ><2 số thứ tự lớp>` (ví dụ: `LTW26101`, `PTTK26101`, `CSDL26101`).
- **Mã sinh viên (`MaND`):** 10 chữ số bắt đầu bằng `0024` (ví dụ: `0024410001`–`0024410006`). Một sinh viên có thể tham gia nhiều lớp môn học trong cùng một học kỳ; một giảng viên có thể dạy nhiều lớp môn học khác nhau trong cùng một học kỳ.

---

## 3. Luồng nghiệp vụ chuẩn (End-to-End Workflow)

Toàn bộ hoạt động của website xoay quanh một quy trình khép kín gồm 6 bước:

```mermaid
flowchart TD
    S1["1. B tạo Yêu cầu dạy bù cho 1 Lớp môn học + chọn các khung giờ rảnh"] --> S2["2. Trạng thái: ChoDuyet (Chờ A xét duyệt)"]
    S2 --> D1{"A xét duyệt?"}
    D1 -- "Từ chối + nhập lý do" --> S3["Trạng thái: TuChoi (Kết thúc)"]
    D1 -- "Duyệt + điền Phòng học" --> S4["3. Trạng thái: DangMo (Mở bảng chọn + gửi Thông báo cho C đã vào lớp)"]
    S4 --> S5["4. C bình chọn khung giờ rảnh (C chưa vào lớp phải bấm Xin vào lớp chờ B duyệt)"]
    S5 --> S6["5. Hệ thống cập nhật thống kê liên tục sau mỗi lượt bình chọn"]
    S6 --> S7["6. B xem bảng xếp hạng và bấm Chốt lịch (hoặc Hủy)"]
    S7 --> S8["Trạng thái: DaChot (Khóa bình chọn + gửi Thông báo lịch chính thức)"]
```

### Bảng chuyển trạng thái của Yêu cầu dạy bù (`YeuCauDayBu`)

| Trạng thái | Ai chuyển sang | Ý nghĩa & Hành vi hệ thống |
| :--- | :--- | :--- |
| `ChoDuyet` | B (khi tạo mới) | Yêu cầu đã gửi lên A. C chưa nhìn thấy bảng chọn và chưa thể bình chọn. |
| `TuChoi` | A | A không duyệt (bắt buộc nhập lý do từ chối). Các khung giờ đề xuất được giải phóng khỏi danh sách bận của B; hệ thống gửi `ThongBao` cho B biết lý do từ chối. |
| `DangMo` | A | A duyệt và điền `PhongHoc`. Bảng chọn chính thức mở; hệ thống tự động tạo `ThongBao` gửi B và tất cả C đang có trạng thái `DaThamGia` trong lớp môn học đó. |
| `DaChot` | B | B chọn 1 khung giờ chính thức từ bảng thống kê (trong transaction). Hệ thống **khóa cứng bình chọn**, giải phóng các khung giờ không được chốt của đợt này và gửi thông báo lịch học bù chính thức cho cả lớp. |
| `DaHuy` | B | B quyết định không dạy bù đợt này nữa (ví dụ quá ít sinh viên đi được hoặc hủy trước khi mở). Bảng chọn đóng, các khung giờ được giải phóng; nếu đợt đang `DangMo` thì gửi `ThongBao` hủy lịch cho cả lớp. |

---

## 4. Hệ thống ràng buộc nghiệp vụ và Điểm biên

Đây là phần quy định cứng mà cả 3 thành viên phải tuân thủ thống nhất khi viết code và đưa vào Chương 2 báo cáo:

### 4.1. Ràng buộc về Lớp môn học & Cơ chế gia nhập (Gatekeeping)
1. **Không tự gán lớp:** Sinh viên C không thể tự ý thêm mình vào bất kỳ lớp môn học nào. C chỉ đạt trạng thái `DaThamGia` thông qua 1 trong 2 cách:
   - **Cách 1 (GV mời):** B chủ động thêm/mời C vào lớp môn học (`NguonThamGia = 'GV_Moi'`, `TrangThai = 'DaThamGia'`). Nếu trước đó C từng có bản ghi `ChoDuyet` hoặc `TuChoi`, hệ thống cập nhật (`UPDATE`) lại thành `DaThamGia` để không trùng khóa chính.
   - **Cách 2 (SV xin vào):** C gửi yêu cầu tham gia (`NguonThamGia = 'SV_XinVao'`, `TrangThai = 'ChoDuyet'`), sau đó B duyệt thành `DaThamGia`. Nếu C từng bị `TuChoi` trước đó và gửi xin vào lại, hệ thống `UPDATE` bản ghi cũ về `ChoDuyet` (cập nhật `NgayCapNhat`).
2. **Truy cập trực tiếp qua URL bảng chọn (`SV_BinhChon.aspx?id=<MaYeuCau>`):**
   - Nếu `MaYeuCau` không hợp lệ/không tồn tại, hoặc yêu cầu đang ở trạng thái `ChoDuyet` / `TuChoi`: Hệ thống **ẩn bảng chọn** và hiển thị thông báo không có quyền xem hoặc bảng chọn chưa được mở.
   - Nếu C **đã thuộc lớp** (`DaThamGia`) và bảng đang `DangMo`: C tự động nhận thông báo và vào bình chọn ngay.
   - Nếu C **chưa thuộc lớp** (chưa có bản ghi hoặc đang ở trạng thái `TuChoi`): Hệ thống **chặn quyền bình chọn**, hiển thị thông tin cơ bản của lớp môn học và nút **"Gửi yêu cầu tham gia lớp đến giảng viên"**. Sau khi gửi, trạng thái chuyển sang `ChoDuyet` và hiển thị thông báo *"Đang chờ giảng viên duyệt vào lớp"* (ẩn/vô hiệu hóa nút gửi lại cho đến khi B xử lý). Sau khi B duyệt, C quay lại link là bình chọn được.

### 4.2. Ràng buộc về Yêu cầu dạy bù & Chống chồng lấn lịch của Giảng viên (B)
1. **Liên kết 1-1 với lớp môn học:** Mỗi bảng chọn học bù (`YeuCauDayBu`) chỉ gắn với **duy nhất 1 mã lớp môn học (`MaLopMH`)**.
2. **Quyền điền phòng học thuộc về A:** Khi A duyệt yêu cầu (`ChoDuyet` chuyển sang `DangMo`), A điền luôn phòng học (hoặc địa điểm/link học nếu B đã trao đổi ngoài website với A).
3. **Quy chuẩn 16 tiết học/ngày (Trường ĐH Đồng Tháp) & Chống chồng lấn khoảng tiết (Interval Overlap Detection):**
   - Mỗi ngày học có **16 tiết** chia thành 3 buổi theo khung giờ của Trường Đại học Đồng Tháp:
     | Buổi | Tiết | Khung giờ | Ghi chú |
     | :--- | :---: | :--- | :--- |
     | **Sáng** | 1 | `07:00 – 07:50` | |
     | | 2 | `07:50 – 08:40` | Nghỉ giải lao 5 phút sau tiết 2 |
     | | 3 | `08:45 – 09:35` | Nghỉ giải lao 5 phút sau tiết 3 |
     | | 4 | `09:40 – 10:30` | |
     | | 5 | `10:30 – 11:20` | |
     | | 6 | `11:20 – 12:10` | Phát sinh khi cần thiết |
     | **Chiều** | 7 | `13:00 – 13:50` | |
     | | 8 | `13:50 – 14:40` | Nghỉ giải lao 5 phút sau tiết 8 |
     | | 9 | `14:45 – 15:35` | Nghỉ giải lao 5 phút sau tiết 9 |
     | | 10 | `15:40 – 16:30` | |
     | | 11 | `16:30 – 17:20` | |
     | **Tối** | 12 – 14 | `17:30 – 20:00` | Mỗi tiết 50 phút (`17:30`, `18:20`, `19:10`) |
     | | 15 – 16 | `20:00 – 21:40` | Phát sinh khi cần thiết (`20:00`, `20:50`) |
   - Trong mỗi khung giờ đề xuất: `1 <= TietBatDau <= TietKetThuc <= 16` và `NgayHoc >= Ngày hiện tại`.
   - **Tập khung giờ bận của Giảng viên B** trên mọi lớp B dạy được xác định chính xác gồm:
     - **Tất cả** khung giờ của các đợt đang ở trạng thái `ChoDuyet` hoặc `DangMo`; **VÀ**
     - **Chỉ khung giờ đã chốt (`LaKhungGioChot = 1`)** của các đợt đã ở trạng thái `DaChot` (các khung giờ không được chốt của đợt `DaChot`, cùng toàn bộ khung giờ của đợt `TuChoi` và `DaHuy` đều được giải phóng).
   - Hai khung giờ trong cùng một `NgayHoc` của cùng giảng viên B bị coi là **dẫm chân lên nhau** nếu thỏa điều kiện:
     ```text
     TietBatDau_moi <= TietKetThuc_cu  AND  TietKetThuc_moi >= TietBatDau_cu
     ```
     *Ví dụ:* B đã đặt tiết `1 -> 5` Thứ 3 cho Lớp 1, thì khi tạo đợt mới cho Lớp 2 mà chọn tiết `3 -> 7` Thứ 3 sẽ bị từ chối vì `3 <= 5` và `7 >= 1`.
   - Hệ thống đồng thời kiểm tra **chống tự chồng lấn nội bộ** giữa các khung giờ mới mà B chọn trong cùng một yêu cầu.
   - **Hỗ trợ trên giao diện (UX):** Trang `GV_TaoYeuCau.aspx` hiển thị **bảng lưới lịch theo tuần (Ngày × 16 tiết, nhóm theo 3 buổi Sáng/Chiều/Tối)**. Các ô tiết mà B đã bận ở các đợt hiệu lực khác được **tô xám (disable)** trực tiếp trên lưới để B quan sát và tránh chọn trùng; Backend (`OverlapChecker.cs`) vẫn chạy kiểm tra chồng lấn lần cuối trước khi lưu vào SQL Server.

### 4.3. Ràng buộc về Bình chọn & Thống kê trực tiếp
1. **Tập con hợp lệ:** C chỉ được chọn trong danh sách các khung giờ mà B đã đề xuất trong bảng chọn đó. Số lượng khung giờ C bình chọn luôn nhỏ hơn hoặc bằng ($\le$) tổng số khung giờ B đưa ra.
2. **Chống bình chọn trùng:** Khóa chính kép `(MaKhungGio, MaSinhVien)` đảm bảo mỗi sinh viên chỉ bình chọn tối đa 1 lần cho mỗi khung giờ.
3. **Sửa đổi & Khóa bình chọn:**
   - Khi bảng ở trạng thái `DangMo`: C được phép chọn thêm hoặc bỏ chọn nếu lịch cá nhân thay đổi.
   - Khi B bấm **Chốt lịch** (`DaChot`): Hệ thống **khóa cứng** toàn bộ thao tác bình chọn của C.
4. **Thống kê liên tục (Không chờ đủ sĩ số):** Mỗi khi có sinh viên cập nhật bình chọn, bảng thống kê tự động tính lại số lượt chọn cho từng khung giờ (`COUNT`) và sắp xếp giảm dần theo số lượng sinh viên tham gia được. Cả B và mọi C trong lớp đều nhìn thấy con số cập nhật này ngay lập tức.
5. **Quyền quyết định cuối cùng:** Hệ thống chỉ cung cấp bảng thống kê xếp hạng; việc chốt buổi nào (chấp nhận bỏ qua vài sinh viên bị kẹt) hay hủy đợt dạy bù hoàn toàn do B quyết định.

---

## 5. Danh sách màn hình / Trang ASPX (Frontend)

Toàn bộ website sử dụng **1 MasterPage dùng chung (`Site.Master`)** có thanh điều hướng tự động ẩn/hiện menu theo `Session["VaiTro"]`, kèm Bootstrap để giao diện gọn gàng và đồng nhất.

| Nhóm quyền | Tên trang dự kiến | Chức năng & Thành phần giao diện chính |
| :--- | :--- | :--- |
| **Dùng chung** | `Login.aspx` | Form đăng nhập (Tên đăng nhập, Mật khẩu), kiểm tra quyền và chuyển hướng tới `Dashboard.aspx`. |
| **Dùng chung** | `Dashboard.aspx` | Trang tổng quan sau đăng nhập: hộp **Thông báo** (đánh dấu đã đọc) và bảng tóm tắt nhanh theo từng vai trò (đơn chờ duyệt / bảng chọn đang mở / lịch đã chốt). |
| **Admin (A)** | `Admin_NguoiDung.aspx` | Quản lý tài khoản (Thêm, Sửa, Khóa/Mở khóa tài khoản, Xóa nếu chưa phát sinh dữ liệu ràng buộc, đặt lại mật khẩu có băm SHA-256, lọc theo vai trò Admin/GV/SV). |
| **Admin (A)** | `Admin_DuyetYeuCau.aspx` | Danh sách yêu cầu dạy bù từ B (lọc theo đủ 5 trạng thái `ChoDuyet`, `DangMo`, `TuChoi`, `DaChot`, `DaHuy`); xem chi tiết khung giờ B đề xuất; nhập ô **Phòng học** rồi bấm **Duyệt**, hoặc nhập **Lý do từ chối** rồi bấm **Từ chối**. |
| **Admin (A)** | `Admin_ThongKe.aspx` | Thống kê tổng quan số đợt dạy bù theo giảng viên, học kỳ và đủ 5 trạng thái (`ChoDuyet`, `DangMo`, `DaChot`, `TuChoi`, `DaHuy`). |
| **Giảng viên (B)** | `GV_LopMonHoc.aspx` | Tạo & quản lý các lớp môn học mình dạy; **mời sinh viên** vào lớp; xem danh sách **sinh viên xin vào lớp** và bấm Duyệt / Từ chối. |
| **Giảng viên (B)** | `GV_TaoYeuCau.aspx` | Chọn lớp môn học, nhập tiêu đề & lý do nghỉ; chọn nhiều khung giờ rảnh trên **bảng lưới tuần (Ngày × 16 tiết)** có tô xám/disable sẵn các ô tiết đã bận của B và gửi lên A duyệt. |
| **Giảng viên (B)** | `GV_QuanLyDayBu.aspx` | Danh sách các đợt dạy bù đã tạo; nút copy URL chia sẻ cho lớp (`SV_BinhChon.aspx?id=...`); xem **bảng thống kê bình chọn xếp hạng giảm dần**; bấm **Chốt lịch** cho 1 khung giờ hoặc **Hủy đợt**. |
| **Sinh viên (C)** | `SV_LopCuaToi.aspx` | Xem danh sách các lớp môn học đã tham gia và gửi yêu cầu xin tham gia lớp môn học mới theo mã lớp. |
| **Sinh viên (C)** | `SV_BinhChon.aspx` | Truy cập qua danh sách thông báo hoặc URL (`?id=MaYeuCau`). Nếu yêu cầu chưa mở/bị từ chối/không tồn tại: ẩn bảng chọn. Nếu chưa vào lớp: hiện nút **Xin vào lớp** (hoặc báo *Đang chờ duyệt* nếu đã gửi). Nếu đã vào lớp & bảng `DangMo`: hiển thị danh sách khung giờ rảnh của B (kèm giờ quy đổi theo 16 tiết), số lượt bạn cùng lớp đã chọn và checkbox bình chọn. Nếu `DaChot`/`DaHuy`: khóa cứng bình chọn, hiển thị lịch chính thức kèm phòng học (hoặc thông báo đã hủy). |

---

## 6. Kiến trúc Backend (3 lớp) & Thiết kế CSDL SQL Server

### 6.1. Kiến trúc 3 lớp trong Visual Studio (ASP.NET WebForm)
- **Tầng Giao diện (`Presentation`):** Các tệp `.aspx`, `.aspx.cs` và `Site.Master`. Có lớp nền `BasePage.cs` kiểm tra đăng nhập và phân quyền trước khi tải trang (ngăn chặn truy cập trái phép qua URL).
- **Tầng Nghiệp vụ (`BLL`):** Xử lý quy tắc kiểm tra trạng thái, cấp quyền gia nhập lớp, phát thông báo tự động, **tiện ích băm mật khẩu `PasswordHelper.cs` (SHA-256)** và **module giải thuật tiêu biểu `OverlapChecker.cs`** (kiểm tra chồng lấn khoảng tiết trong khung 16 tiết/ngày của giảng viên B).
- **Tầng Truy cập Dữ liệu (`DAL` & `Models`):** Sử dụng **Entity Framework 6.5.2 (Code-First map CSDL có sẵn) + LINQ**. Tệp `ClassSlotDbContext.cs` ánh xạ 7 entity trong `ClassSlot/Models/` tới 7 bảng SQL Server (đọc chuỗi kết nối từ `Web.config`, tắt initializer), kết hợp `DataTableHelper.cs` chuyển đổi dữ liệu sang `DataTable`/`DataRow` khi bind giao diện; các thao tác ghi nhiều bảng dùng `db.Database.BeginTransaction()` và truy vấn tham số hóa tự động bởi EF6 để chống SQL Injection.

### 6.2. Sơ đồ 7 bảng SQL Server (Chuẩn hóa 3NF)

| STT | Tên bảng | Các cột chính | Khóa & Ràng buộc toàn vẹn |
| :--- | :--- | :--- | :--- |
| 1 | `NguoiDung` | `MaND`, `TenDangNhap`, `MatKhau`, `HoTen`, `Email`, `VaiTro`, `Avatar`, `TrangThai`, `NgayTao` | PK: `MaND` (SV: 10 số `0024xxxxxx`). UNIQUE: `TenDangNhap`. CHECK: `VaiTro IN ('Admin','GiangVien','SinhVien')`. `MatKhau` lưu mã băm SHA-256; `Avatar NVARCHAR(MAX)` lưu ảnh/preset đại diện; `TrangThai BIT DEFAULT 1` (Khóa/Mở tài khoản). |
| 2 | `LopMonHoc` | `MaLopMH`, `TenMonHoc`, `HocKy`, `NamHoc`, `MaGiangVien`, `NgayTao` | PK: `MaLopMH`. FK: `MaGiangVien` tham chiếu `NguoiDung(MaND)`. |
| 3 | `ThanhVienLop` | `MaLopMH`, `MaSinhVien`, `NguonThamGia`, `TrangThai`, `NgayCapNhat` | PK kép: `(MaLopMH, MaSinhVien)`. CHECK: `NguonThamGia IN ('GV_Moi','SV_XinVao')`, `TrangThai IN ('ChoDuyet','DaThamGia','TuChoi')`. |
| 4 | `YeuCauDayBu` | `MaYeuCau`, `MaLopMH`, `TieuDe`, `LyDoNghi`, `PhongHoc`, `TrangThai`, `LyDoTuChoi`, `MaNguoiDuyet`, `NgayTao`, `NgayDuyet`, `NgayChot` | PK: `MaYeuCau` (IDENTITY). FK: `MaLopMH` tham chiếu `LopMonHoc`, `MaNguoiDuyet` tham chiếu `NguoiDung`. CHECK: `TrangThai IN ('ChoDuyet','DangMo','TuChoi','DaChot','DaHuy')`. |
| 5 | `KhungGioDeXuat` | `MaKhungGio`, `MaYeuCau`, `NgayHoc`, `TietBatDau`, `TietKetThuc`, `LaKhungGioChot` | PK: `MaKhungGio` (IDENTITY). FK: `MaYeuCau` tham chiếu `YeuCauDayBu`. CHECK: `TietBatDau >= 1 AND TietKetThuc <= 16 AND TietBatDau <= TietKetThuc`. UNIQUE: `(MaYeuCau, NgayHoc, TietBatDau, TietKetThuc)`. Filtered Unique Index: tối đa 1 `LaKhungGioChot = 1` mỗi `MaYeuCau`. |
| 6 | `BinhChon` | `MaKhungGio`, `MaSinhVien`, `ThoiGianChon` | PK kép: `(MaKhungGio, MaSinhVien)` chống vote trùng. FK: `MaKhungGio` tham chiếu `KhungGioDeXuat`, `MaSinhVien` tham chiếu `NguoiDung`. |
| 7 | `ThongBao` | `MaThongBao`, `MaNguoiNhan`, `MaYeuCau`, `NoiDung`, `DaDoc`, `NgayTao` | PK: `MaThongBao` (IDENTITY). FK: `MaNguoiNhan` tham chiếu `NguoiDung`, `MaYeuCau` tham chiếu `YeuCauDayBu`. |

---

## 7. Phạm vi không làm (Out of Scope) & Định hướng nộp bài

Để nhóm giữ đúng trọng tâm, tránh phát sinh lỗi phức tạp không cần thiết cho bài tập lớn:
- **Không làm:** Gửi email/SMS thật qua SMTP bên thứ 3 (chỉ dùng hệ thống `ThongBao` nội bộ trong web); không xây dựng hệ thống quản lý thời khóa biểu chính khóa và kiểm tra trùng phòng học toàn trường (phòng học do Admin cấp trực tiếp dạng trường văn bản dự kiến); không làm tính năng nhắn tin/chat trực tiếp trên web.
- **Đóng gói sản phẩm cuối kỳ (thư mục `Nhom_x_TenDT`):**
  1. Source code ASP.NET WebForm (nén `.zip`).
  2. File demo cá nhân nén lại (nếu có).
  3. File cơ sở dữ liệu `script.sql` (chứa đầy đủ lệnh tạo bảng, ràng buộc và dữ liệu mẫu).
  4. File quyển báo cáo theo mẫu (PDF biên dịch từ LaTeX / hoặc Word theo yêu cầu lớp, kèm bản in đóng quyển nộp lớp trưởng ngày báo cáo).
  5. File PowerPoint trình bày 15 phút trên lớp.

using System;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tầng nghiệp vụ cho cụm Sinh viên (Thành viên 3 triển khai chi tiết trong nhánh feat/student-module)
    // Sử dụng sẵn DbHelper, PeriodHelper và PollStatBLL từ khung nền dùng chung.
    public static class StudentBLL
    {
        // TODO (TV3): Danh sách lớp đang tham gia/chờ duyệt, tìm lớp theo MaLopMH, gửi yêu cầu xin vào lớp (INSERT/UPDATE)
        // TODO (TV3): Lấy thông tin yêu cầu theo MaYeuCau, kiểm tra quyền thành viên (Chưa có / ChoDuyet / TuChoi / DaThamGia)
        // TODO (TV3): Lưu bình chọn khung giờ (chỉ cho phép khi TrangThai = 'DangMo', đồng bộ chọn/bỏ chọn trong Transaction)
    }
}

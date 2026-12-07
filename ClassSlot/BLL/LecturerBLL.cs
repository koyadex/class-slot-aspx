using System;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tầng nghiệp vụ cho cụm Giảng viên (Thành viên 1 triển khai ở giai đoạn tiếp theo)
    public static class LecturerBLL
    {
        // TODO (TV1): Quản lý lớp môn học, mời SV (GV_Moi), duyệt/từ chối SV xin vào lớp (SV_XinVao)
        // TODO (TV1): Tạo yêu cầu dạy bù kèm danh sách khung giờ từ lưới tuần 16 tiết (qua OverlapChecker)
        // TODO (TV1): Chốt lịch (Transaction + LaKhungGioChot = 1 + thông báo) và Hủy đợt dạy bù (DaHuy)
    }
}

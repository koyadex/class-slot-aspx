using System;
using System.Data;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tầng nghiệp vụ cho cụm Admin (Thành viên 2 triển khai chi tiết trong nhánh feat/admin-module)
    // Sử dụng sẵn DbHelper, PasswordHelper và NotificationBLL từ khung nền dùng chung.
    public static class AdminBLL
    {
        // TODO (TV2): Quản lý tài khoản (GetUsers, CreateUser, UpdateUser, ToggleUserStatus, DeleteUserSafe, ResetPassword)
        // TODO (TV2): Duyệt yêu cầu dạy bù (GetRequestsByStatus, GetRequestSlots, ApproveRequestWithRoom, RejectRequest)
        // TODO (TV2): Thống kê tổng hợp theo giảng viên, học kỳ và đủ 5 trạng thái (ChoDuyet, DangMo, DaChot, TuChoi, DaHuy)
    }
}

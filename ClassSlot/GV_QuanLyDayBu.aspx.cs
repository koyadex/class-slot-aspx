using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_QuanLyDayBu : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV1): Triển khai theo dõi thống kê, chốt lịch và hủy đợt qua LecturerBLL
        }
    }
}

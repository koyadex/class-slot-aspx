using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_TaoYeuCau : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV1): Triển khai bảng lưới tuần 16 tiết và tạo yêu cầu dạy bù qua OverlapChecker & LecturerBLL
        }
    }
}

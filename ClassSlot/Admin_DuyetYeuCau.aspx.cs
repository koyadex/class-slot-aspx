using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_DuyetYeuCau : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV2): Nạp danh sách yêu cầu dạy bù và xử lý Duyệt / Từ chối qua AdminBLL
        }
    }
}

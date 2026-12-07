using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_ThongKe : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV2): Nạp báo cáo thống kê tổng hợp qua AdminBLL
        }
    }
}

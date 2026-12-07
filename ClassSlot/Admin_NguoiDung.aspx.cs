using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class Admin_NguoiDung : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "Admin" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV2): Nạp danh sách người dùng và xử lý CRUD qua AdminBLL
        }
    }
}

using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class SV_LopCuaToi : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "SinhVien" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV3): Nạp danh sách lớp của sinh viên và xử lý tìm kiếm / xin vào lớp qua StudentBLL
        }
    }
}

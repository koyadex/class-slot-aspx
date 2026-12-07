using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class GV_LopMonHoc : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "GiangVien" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV1): Triển khai quản lý lớp môn học và duyệt sinh viên vào lớp
        }
    }
}

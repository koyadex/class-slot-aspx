using System;
using ClassSlot.Core;

namespace ClassSlot
{
    public partial class SV_BinhChon : BasePage
    {
        protected override string[] AllowedRoles
        {
            get { return new[] { "SinhVien" }; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // TODO (TV3): Xử lý tham số ?id=<MaYeuCau> và toàn bộ 4 trạng thái bình chọn qua StudentBLL
        }
    }
}

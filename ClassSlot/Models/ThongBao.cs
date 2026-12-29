using System;

namespace ClassSlot.Models
{
    public class ThongBao
    {
        public int MaThongBao { get; set; }
        public string MaNguoiNhan { get; set; }
        public int? MaYeuCau { get; set; }
        public string NoiDung { get; set; }
        public bool DaDoc { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual NguoiDung NguoiNhan { get; set; }
        public virtual YeuCauDayBu YeuCauDayBu { get; set; }
    }
}

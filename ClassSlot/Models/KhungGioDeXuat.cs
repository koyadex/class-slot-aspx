using System;
using System.Collections.Generic;

namespace ClassSlot.Models
{
    public class KhungGioDeXuat
    {
        public int MaKhungGio { get; set; }
        public int MaYeuCau { get; set; }
        public DateTime NgayHoc { get; set; }
        public int TietBatDau { get; set; }
        public int TietKetThuc { get; set; }
        public bool LaKhungGioChot { get; set; }

        public virtual YeuCauDayBu YeuCauDayBu { get; set; }
        public virtual ICollection<BinhChon> BinhChons { get; set; }
    }
}

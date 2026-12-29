using System;
using System.Collections.Generic;

namespace ClassSlot.Models
{
    public class LopMonHoc
    {
        public string MaLopMH { get; set; }
        public string TenMonHoc { get; set; }
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public string MaGiangVien { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual NguoiDung GiangVien { get; set; }
        public virtual ICollection<ThanhVienLop> ThanhVienLops { get; set; }
        public virtual ICollection<YeuCauDayBu> YeuCauDayBus { get; set; }
    }
}

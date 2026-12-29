using System;
using System.Collections.Generic;

namespace ClassSlot.Models
{
    public class YeuCauDayBu
    {
        public int MaYeuCau { get; set; }
        public string MaLopMH { get; set; }
        public string TieuDe { get; set; }
        public string LyDoNghi { get; set; }
        public string PhongHoc { get; set; }
        public string TrangThai { get; set; }
        public string LyDoTuChoi { get; set; }
        public string MaNguoiDuyet { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public DateTime? NgayChot { get; set; }

        public virtual LopMonHoc LopMonHoc { get; set; }
        public virtual NguoiDung NguoiDuyet { get; set; }
        public virtual ICollection<KhungGioDeXuat> KhungGios { get; set; }
        public virtual ICollection<ThongBao> ThongBaos { get; set; }
    }
}

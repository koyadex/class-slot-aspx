using System;

namespace ClassSlot.Models
{
    public class BinhChon
    {
        public int MaKhungGio { get; set; }
        public string MaSinhVien { get; set; }
        public DateTime ThoiGianChon { get; set; }

        public virtual KhungGioDeXuat KhungGioDeXuat { get; set; }
        public virtual NguoiDung SinhVien { get; set; }
    }
}

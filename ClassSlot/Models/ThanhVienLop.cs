using System;

namespace ClassSlot.Models
{
    public class ThanhVienLop
    {
        public string MaLopMH { get; set; }
        public string MaSinhVien { get; set; }
        public string NguonThamGia { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayCapNhat { get; set; }

        public virtual LopMonHoc LopMonHoc { get; set; }
        public virtual NguoiDung SinhVien { get; set; }
    }
}

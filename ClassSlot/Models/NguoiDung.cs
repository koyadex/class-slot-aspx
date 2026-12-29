using System;
using System.Collections.Generic;

namespace ClassSlot.Models
{
    public class NguoiDung
    {
        public string MaND { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string VaiTro { get; set; }
        public string Avatar { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }

        public virtual ICollection<LopMonHoc> LopMonHocs { get; set; }
        public virtual ICollection<ThanhVienLop> ThanhVienLops { get; set; }
        public virtual ICollection<YeuCauDayBu> YeuCauDuocDuyets { get; set; }
        public virtual ICollection<BinhChon> BinhChons { get; set; }
        public virtual ICollection<ThongBao> ThongBaos { get; set; }
    }
}

using System.Data;
using System.Linq;
using ClassSlot.DAL;

namespace ClassSlot.BLL
{
    // Tiện ích thống kê bình chọn xếp hạng giảm dần dùng chung cho ucBangThongKe, GV và SV
    public static class PollStatBLL
    {
        public static DataTable GetSlotRanking(int requestId)
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = db.KhungGioDeXuats.AsNoTracking()
                    .Where(slot => slot.MaYeuCau == requestId)
                    .Select(slot => new
                    {
                        slot.MaKhungGio,
                        slot.MaYeuCau,
                        slot.NgayHoc,
                        slot.TietBatDau,
                        slot.TietKetThuc,
                        slot.LaKhungGioChot,
                        SoLuotChon = slot.BinhChons.Count()
                    })
                    .OrderByDescending(slot => slot.LaKhungGioChot)
                    .ThenByDescending(slot => slot.SoLuotChon)
                    .ThenBy(slot => slot.NgayHoc)
                    .ThenBy(slot => slot.TietBatDau)
                    .ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public static int GetEnrolledStudentCountByRequest(int requestId)
        {
            using (var db = new ClassSlotDbContext())
            {
                return (from member in db.ThanhVienLops
                        join request in db.YeuCauDayBus on member.MaLopMH equals request.MaLopMH
                        where request.MaYeuCau == requestId && member.TrangThai == "DaThamGia"
                        select member.MaSinhVien).Count();
            }
        }

        public static int GetVotedStudentCount(int requestId)
        {
            using (var db = new ClassSlotDbContext())
            {
                return (from vote in db.BinhChons
                        join slot in db.KhungGioDeXuats on vote.MaKhungGio equals slot.MaKhungGio
                        where slot.MaYeuCau == requestId
                        select vote.MaSinhVien).Distinct().Count();
            }
        }
    }
}

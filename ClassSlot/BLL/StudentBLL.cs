using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using ClassSlot.DAL;
using ClassSlot.Models;

namespace ClassSlot.BLL
{
    public class StudentBLL
    {
        public DataTable GetMyClasses(string maSinhVien)
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from member in db.ThanhVienLops.AsNoTracking()
                            join classItem in db.LopMonHocs.AsNoTracking() on member.MaLopMH equals classItem.MaLopMH
                            join lecturer in db.NguoiDungs.AsNoTracking() on classItem.MaGiangVien equals lecturer.MaND
                            where member.MaSinhVien == maSinhVien
                                  && (member.TrangThai == "DaThamGia" || member.TrangThai == "ChoDuyet")
                            orderby member.NgayCapNhat descending
                            select new
                            {
                                member.MaLopMH,
                                TenLopMH = classItem.TenMonHoc,
                                classItem.HocKy,
                                classItem.NamHoc,
                                TenGiangVien = lecturer.HoTen,
                                member.TrangThai,
                                NgayThamGia = member.NgayCapNhat
                            }).ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public DataTable SearchClassByCode(string maLopMH, string maSinhVien)
        {
            string classCode = (maLopMH ?? string.Empty).Trim();
            using (var db = new ClassSlotDbContext())
            {
                var rows = (from classItem in db.LopMonHocs.AsNoTracking()
                            join lecturer in db.NguoiDungs.AsNoTracking() on classItem.MaGiangVien equals lecturer.MaND
                            join member in db.ThanhVienLops.AsNoTracking().Where(x => x.MaSinhVien == maSinhVien)
                                on classItem.MaLopMH equals member.MaLopMH into members
                            from member in members.DefaultIfEmpty()
                            where classItem.MaLopMH == classCode
                            select new
                            {
                                classItem.MaLopMH,
                                TenLopMH = classItem.TenMonHoc,
                                classItem.HocKy,
                                classItem.NamHoc,
                                TenGiangVien = lecturer.HoTen,
                                TrangThaiThamGia = member == null ? "ChuaThamGia" : member.TrangThai
                            }).ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public string RequestJoinClass(string maLopMH, string maSinhVien)
        {
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                try
                {
                    if (!db.LopMonHocs.Any(x => x.MaLopMH == maLopMH))
                    {
                        tx.Rollback();
                        return "Mã lớp môn học không tồn tại.";
                    }

                    ThanhVienLop member = db.ThanhVienLops.SingleOrDefault(x =>
                        x.MaLopMH == maLopMH && x.MaSinhVien == maSinhVien);
                    if (member != null)
                    {
                        if (member.TrangThai == "DaThamGia")
                        {
                            tx.Rollback();
                            return "Bạn đã tham gia lớp môn học này rồi.";
                        }
                        if (member.TrangThai == "ChoDuyet")
                        {
                            tx.Rollback();
                            return "Yêu cầu tham gia của bạn đang chờ giảng viên duyệt.";
                        }

                        member.TrangThai = "ChoDuyet";
                        member.NguonThamGia = "SV_XinVao";
                        member.NgayCapNhat = DateTime.Now;
                    }
                    else
                    {
                        db.ThanhVienLops.Add(new ThanhVienLop
                        {
                            MaLopMH = maLopMH,
                            MaSinhVien = maSinhVien,
                            NguonThamGia = "SV_XinVao",
                            TrangThai = "ChoDuyet",
                            NgayCapNhat = DateTime.Now
                        });
                    }

                    db.SaveChanges();
                    tx.Commit();
                    return "OK";
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public DataRow GetMakeupRequestDetail(int maYeuCau)
        {
            using (var db = new ClassSlotDbContext())
            {
                var row = (from request in db.YeuCauDayBus.AsNoTracking()
                           where request.MaYeuCau == maYeuCau
                           select new
                           {
                               request.MaYeuCau,
                               request.MaLopMH,
                               request.TieuDe,
                               LyDo = request.LyDoNghi,
                               request.TrangThai,
                               request.PhongHoc,
                               request.NgayTao,
                               TenLopMH = request.LopMonHoc.TenMonHoc,
                               request.LopMonHoc.HocKy,
                               request.LopMonHoc.NamHoc,
                               TenGiangVien = request.LopMonHoc.GiangVien.HoTen
                           }).FirstOrDefault();

                return DataTableHelper.ToDataRow(row);
            }
        }

        public string GetStudentClassStatus(string maLopMH, string maSinhVien)
        {
            using (var db = new ClassSlotDbContext())
            {
                string status = db.ThanhVienLops.AsNoTracking()
                    .Where(x => x.MaLopMH == maLopMH && x.MaSinhVien == maSinhVien)
                    .Select(x => x.TrangThai)
                    .FirstOrDefault();
                return status ?? "ChuaThamGia";
            }
        }

        public DataTable GetProposedSlotsForStudent(int maYeuCau, string maSinhVien)
        {
            using (var db = new ClassSlotDbContext())
            {
                var rows = db.KhungGioDeXuats.AsNoTracking()
                    .Where(slot => slot.MaYeuCau == maYeuCau)
                    .Select(slot => new
                    {
                        slot.MaKhungGio,
                        slot.NgayHoc,
                        slot.TietBatDau,
                        slot.TietKetThuc,
                        slot.LaKhungGioChot,
                        DaChon = slot.BinhChons.Any(vote => vote.MaSinhVien == maSinhVien) ? 1 : 0
                    })
                    .OrderBy(slot => slot.NgayHoc)
                    .ThenBy(slot => slot.TietBatDau)
                    .ToList();

                return DataTableHelper.ToDataTable(rows);
            }
        }

        public bool SaveStudentVotes(int maYeuCau, string maSinhVien, List<int> selectedSlotIds, out string errorMessage)
        {
            errorMessage = string.Empty;
            using (var db = new ClassSlotDbContext())
            using (var tx = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    YeuCauDayBu request = db.YeuCauDayBus.SingleOrDefault(x => x.MaYeuCau == maYeuCau);
                    if (request == null || request.TrangThai != "DangMo")
                    {
                        errorMessage = "Đợt bình chọn này đã đóng hoặc bị hủy, không thể lưu thay đổi.";
                        tx.Rollback();
                        return false;
                    }

                    bool isEnrolled = db.ThanhVienLops.Any(x =>
                        x.MaLopMH == request.MaLopMH && x.MaSinhVien == maSinhVien && x.TrangThai == "DaThamGia");
                    if (!isEnrolled)
                    {
                        errorMessage = "Bạn hiện không phải thành viên chính thức của lớp môn học này.";
                        tx.Rollback();
                        return false;
                    }

                    var previousVotes = db.BinhChons
                        .Where(vote => vote.MaSinhVien == maSinhVien && vote.KhungGioDeXuat.MaYeuCau == maYeuCau)
                        .ToList();
                    db.BinhChons.RemoveRange(previousVotes);
                    if (previousVotes.Count > 0) db.SaveChanges();

                    if (selectedSlotIds != null && selectedSlotIds.Count > 0)
                    {
                        var uniqueSlotIds = new HashSet<int>(selectedSlotIds);
                        var validSlotIds = db.KhungGioDeXuats.AsNoTracking()
                            .Where(slot => slot.MaYeuCau == maYeuCau && uniqueSlotIds.Contains(slot.MaKhungGio))
                            .Select(slot => slot.MaKhungGio)
                            .ToList();

                        db.BinhChons.AddRange(validSlotIds.Select(slotId => new BinhChon
                        {
                            MaKhungGio = slotId,
                            MaSinhVien = maSinhVien,
                            ThoiGianChon = DateTime.Now
                        }));
                        if (validSlotIds.Count > 0) db.SaveChanges();
                    }

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}


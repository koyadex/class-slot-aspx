using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using ClassSlot.Models;

namespace ClassSlot.DAL
{
    public class ClassSlotDbContext : DbContext
    {
        static ClassSlotDbContext()
        {
            Database.SetInitializer<ClassSlotDbContext>(null);
        }

        public ClassSlotDbContext() : base("name=QL_LichHocBu")
        {
        }

        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<LopMonHoc> LopMonHocs { get; set; }
        public DbSet<ThanhVienLop> ThanhVienLops { get; set; }
        public DbSet<YeuCauDayBu> YeuCauDayBus { get; set; }
        public DbSet<KhungGioDeXuat> KhungGioDeXuats { get; set; }
        public DbSet<BinhChon> BinhChons { get; set; }
        public DbSet<ThongBao> ThongBaos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung", "dbo").HasKey(x => x.MaND);
            modelBuilder.Entity<NguoiDung>().Property(x => x.MaND).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.TenDangNhap).HasMaxLength(50).IsUnicode(false).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.MatKhau).HasMaxLength(100).IsUnicode(false).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.HoTen).HasMaxLength(100).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.Email).HasMaxLength(100).IsUnicode(false).IsOptional();
            modelBuilder.Entity<NguoiDung>().Property(x => x.VaiTro).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.Avatar).IsMaxLength().IsOptional();
            modelBuilder.Entity<NguoiDung>().Property(x => x.TrangThai).IsRequired();
            modelBuilder.Entity<NguoiDung>().Property(x => x.NgayTao).IsRequired();

            modelBuilder.Entity<LopMonHoc>().ToTable("LopMonHoc", "dbo").HasKey(x => x.MaLopMH);
            modelBuilder.Entity<LopMonHoc>().Property(x => x.MaLopMH).HasMaxLength(30).IsUnicode(false).IsRequired();
            modelBuilder.Entity<LopMonHoc>().Property(x => x.TenMonHoc).HasMaxLength(150).IsRequired();
            modelBuilder.Entity<LopMonHoc>().Property(x => x.NamHoc).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<LopMonHoc>().Property(x => x.MaGiangVien).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<LopMonHoc>().Property(x => x.NgayTao).IsRequired();
            modelBuilder.Entity<LopMonHoc>().HasRequired(x => x.GiangVien).WithMany(x => x.LopMonHocs)
                .HasForeignKey(x => x.MaGiangVien).WillCascadeOnDelete(false);

            modelBuilder.Entity<ThanhVienLop>().ToTable("ThanhVienLop", "dbo")
                .HasKey(x => new { x.MaLopMH, x.MaSinhVien });
            modelBuilder.Entity<ThanhVienLop>().Property(x => x.MaLopMH).HasMaxLength(30).IsUnicode(false).IsRequired();
            modelBuilder.Entity<ThanhVienLop>().Property(x => x.MaSinhVien).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<ThanhVienLop>().Property(x => x.NguonThamGia).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<ThanhVienLop>().Property(x => x.TrangThai).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<ThanhVienLop>().Property(x => x.NgayCapNhat).IsRequired();
            modelBuilder.Entity<ThanhVienLop>().HasRequired(x => x.LopMonHoc).WithMany(x => x.ThanhVienLops)
                .HasForeignKey(x => x.MaLopMH).WillCascadeOnDelete(false);
            modelBuilder.Entity<ThanhVienLop>().HasRequired(x => x.SinhVien).WithMany(x => x.ThanhVienLops)
                .HasForeignKey(x => x.MaSinhVien).WillCascadeOnDelete(false);

            modelBuilder.Entity<YeuCauDayBu>().ToTable("YeuCauDayBu", "dbo").HasKey(x => x.MaYeuCau);
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.MaYeuCau).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.MaLopMH).HasMaxLength(30).IsUnicode(false).IsRequired();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.TieuDe).HasMaxLength(200).IsRequired();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.LyDoNghi).HasMaxLength(500).IsOptional();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.PhongHoc).HasMaxLength(100).IsOptional();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.TrangThai).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.LyDoTuChoi).HasMaxLength(500).IsOptional();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.MaNguoiDuyet).HasMaxLength(20).IsUnicode(false).IsOptional();
            modelBuilder.Entity<YeuCauDayBu>().Property(x => x.NgayTao).IsRequired();
            modelBuilder.Entity<YeuCauDayBu>().HasRequired(x => x.LopMonHoc).WithMany(x => x.YeuCauDayBus)
                .HasForeignKey(x => x.MaLopMH).WillCascadeOnDelete(false);
            modelBuilder.Entity<YeuCauDayBu>().HasOptional(x => x.NguoiDuyet).WithMany(x => x.YeuCauDuocDuyets)
                .HasForeignKey(x => x.MaNguoiDuyet).WillCascadeOnDelete(false);

            modelBuilder.Entity<KhungGioDeXuat>().ToTable("KhungGioDeXuat", "dbo").HasKey(x => x.MaKhungGio);
            modelBuilder.Entity<KhungGioDeXuat>().Property(x => x.MaKhungGio).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<KhungGioDeXuat>().Property(x => x.NgayHoc).HasColumnType("date").IsRequired();
            modelBuilder.Entity<KhungGioDeXuat>().Property(x => x.LaKhungGioChot).IsRequired();
            modelBuilder.Entity<KhungGioDeXuat>().HasRequired(x => x.YeuCauDayBu).WithMany(x => x.KhungGios)
                .HasForeignKey(x => x.MaYeuCau).WillCascadeOnDelete(true);

            modelBuilder.Entity<BinhChon>().ToTable("BinhChon", "dbo")
                .HasKey(x => new { x.MaKhungGio, x.MaSinhVien });
            modelBuilder.Entity<BinhChon>().Property(x => x.MaSinhVien).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<BinhChon>().Property(x => x.ThoiGianChon).IsRequired();
            modelBuilder.Entity<BinhChon>().HasRequired(x => x.KhungGioDeXuat).WithMany(x => x.BinhChons)
                .HasForeignKey(x => x.MaKhungGio).WillCascadeOnDelete(true);
            modelBuilder.Entity<BinhChon>().HasRequired(x => x.SinhVien).WithMany(x => x.BinhChons)
                .HasForeignKey(x => x.MaSinhVien).WillCascadeOnDelete(false);

            modelBuilder.Entity<ThongBao>().ToTable("ThongBao", "dbo").HasKey(x => x.MaThongBao);
            modelBuilder.Entity<ThongBao>().Property(x => x.MaThongBao).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<ThongBao>().Property(x => x.MaNguoiNhan).HasMaxLength(20).IsUnicode(false).IsRequired();
            modelBuilder.Entity<ThongBao>().Property(x => x.NoiDung).HasMaxLength(500).IsRequired();
            modelBuilder.Entity<ThongBao>().Property(x => x.NgayTao).IsRequired();
            modelBuilder.Entity<ThongBao>().HasRequired(x => x.NguoiNhan).WithMany(x => x.ThongBaos)
                .HasForeignKey(x => x.MaNguoiNhan).WillCascadeOnDelete(false);
            // FK MaYeuCau hiện có ON DELETE SET NULL trong SQL Server; không bật cascade trong EF.
            modelBuilder.Entity<ThongBao>().HasOptional(x => x.YeuCauDayBu).WithMany(x => x.ThongBaos)
                .HasForeignKey(x => x.MaYeuCau).WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}

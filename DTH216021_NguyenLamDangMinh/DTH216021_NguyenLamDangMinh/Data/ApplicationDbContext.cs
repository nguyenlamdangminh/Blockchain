using System;
using System.Collections.Generic;
using DTH216021_NguyenLamDangMinh.Models;
using Microsoft.EntityFrameworkCore;

namespace DTH216021_NguyenLamDangMinh.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bangcap> Bangcaps { get; set; }

    public virtual DbSet<Chucvu> Chucvus { get; set; }

    public virtual DbSet<Chuyenmon> Chuyenmons { get; set; }

    public virtual DbSet<Congtac> Congtacs { get; set; }

    public virtual DbSet<Dantoc> Dantocs { get; set; }

    public virtual DbSet<Diemdanh> Diemdanhs { get; set; }

    public virtual DbSet<Gioitinh> Gioitinhs { get; set; }

    public virtual DbSet<Hopdonglaodong> Hopdonglaodongs { get; set; }

    public virtual DbSet<Khenthuong> Khenthuongs { get; set; }

    public virtual DbSet<Khoantru> Khoantrus { get; set; }

    public virtual DbSet<Luong> Luongs { get; set; }

    public virtual DbSet<LuongKhenthuong> LuongKhenthuongs { get; set; }

    public virtual DbSet<LuongKhoantru> LuongKhoantrus { get; set; }

    public virtual DbSet<LuongPhucap> LuongPhucaps { get; set; }

    public virtual DbSet<Magiaodich> Magiaodiches { get; set; }

    public virtual DbSet<Nghiphep> Nghipheps { get; set; }

    public virtual DbSet<Nguoidung> Nguoidungs { get; set; }

    public virtual DbSet<Nhanvien> Nhanviens { get; set; }

    public virtual DbSet<Nhom> Nhoms { get; set; }

    public virtual DbSet<Phongban> Phongbans { get; set; }

    public virtual DbSet<Phucap> Phucaps { get; set; }

    public virtual DbSet<Quoctich> Quoctiches { get; set; }

    public virtual DbSet<Quyen> Quyens { get; set; }

    public virtual DbSet<Tongiao> Tongiaos { get; set; }

    public virtual DbSet<Trangthai> Trangthais { get; set; }

    public virtual DbSet<Trinhdo> Trinhdos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-U2U4NTC\\SQLEXPRESS;Database=QLNhanSuBlockChain;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bangcap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BANGCAP__3214EC2704D5EED2");

            entity.ToTable("BANGCAP");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenBc)
                .HasMaxLength(255)
                .HasColumnName("TenBC");
        });

        modelBuilder.Entity<Chucvu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CHUCVU__3214EC279A45E5D2");

            entity.ToTable("CHUCVU");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenCv)
                .HasMaxLength(255)
                .HasColumnName("TenCV");
        });

        modelBuilder.Entity<Chuyenmon>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CHUYENMO__3214EC27F9087E83");

            entity.ToTable("CHUYENMON");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenCm)
                .HasMaxLength(255)
                .HasColumnName("TenCM");
        });

        modelBuilder.Entity<Congtac>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CONGTAC__3214EC27C7F5653B");

            entity.ToTable("CONGTAC");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DiaDiem).HasMaxLength(500);
            entity.Property(e => e.MucDich).HasMaxLength(500);
            entity.Property(e => e.NgayBd).HasColumnName("NgayBD");
            entity.Property(e => e.NgayKt).HasColumnName("NgayKT");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasMany(d => d.IdnhanViens).WithMany(p => p.IdcongTacs)
                .UsingEntity<Dictionary<string, object>>(
                    "Congtacnhanvien",
                    r => r.HasOne<Nhanvien>().WithMany()
                        .HasForeignKey("IdnhanVien")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CONGTACNH__IDNha__7E37BEF6"),
                    l => l.HasOne<Congtac>().WithMany()
                        .HasForeignKey("IdcongTac")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CONGTACNH__IDCon__7D439ABD"),
                    j =>
                    {
                        j.HasKey("IdcongTac", "IdnhanVien").HasName("PK_CongTac_NhanVien");
                        j.ToTable("CONGTACNHANVIEN");
                        j.IndexerProperty<int>("IdcongTac").HasColumnName("IDCongTac");
                        j.IndexerProperty<int>("IdnhanVien").HasColumnName("IDNhanVien");
                    });

            entity.HasMany(d => d.Idnhoms).WithMany(p => p.IdcongTacs)
                .UsingEntity<Dictionary<string, object>>(
                    "Congtacnhom",
                    r => r.HasOne<Nhom>().WithMany()
                        .HasForeignKey("Idnhom")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CONGTACNH__IDNho__02084FDA"),
                    l => l.HasOne<Congtac>().WithMany()
                        .HasForeignKey("IdcongTac")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CONGTACNH__IDCon__01142BA1"),
                    j =>
                    {
                        j.HasKey("IdcongTac", "Idnhom").HasName("PK_CongTac_Nhom");
                        j.ToTable("CONGTACNHOM");
                        j.IndexerProperty<int>("IdcongTac").HasColumnName("IDCongTac");
                        j.IndexerProperty<int>("Idnhom").HasColumnName("IDNhom");
                    });
        });

        modelBuilder.Entity<Dantoc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DANTOC__3214EC2747305661");

            entity.ToTable("DANTOC");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenDt)
                .HasMaxLength(255)
                .HasColumnName("TenDT");
        });

        modelBuilder.Entity<Diemdanh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DIEMDANH__3214EC272FA8B367");

            entity.ToTable("DIEMDANH");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TglamViec).HasColumnName("TGLamViec");

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Diemdanhs)
                .HasForeignKey(d => d.IdnhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DIEMDANH__IDNhan__6754599E");
        });

        modelBuilder.Entity<Gioitinh>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GIOITINH__3214EC27ACD888BC");

            entity.ToTable("GIOITINH");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GioiTinh1)
                .HasMaxLength(10)
                .HasColumnName("GioiTinh");
        });

        modelBuilder.Entity<Hopdonglaodong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HOPDONGL__3214EC27E52342EB");

            entity.ToTable("HOPDONGLAODONG");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.LuongCb).HasColumnName("LuongCB");
            entity.Property(e => e.MaHd)
                .HasMaxLength(10)
                .HasColumnName("MaHD");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Hopdonglaodongs)
                .HasForeignKey(d => d.IdnhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HOPDONGLA__IDNha__6C190EBB");
        });

        modelBuilder.Entity<Khenthuong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KHENTHUO__3214EC2718CA69E1");

            entity.ToTable("KHENTHUONG");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LyDo).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Khoantru>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KHOANTRU__3214EC27C6B9267E");

            entity.ToTable("KHOANTRU");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LyDo).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Luong>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LUONG__3214EC27F4E1D048");

            entity.ToTable("LUONG");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.NgayChi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TrangThai).HasDefaultValue(1);

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Luongs)
                .HasForeignKey(d => d.IdnhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG__IDNhanVie__75A278F5");
        });

        modelBuilder.Entity<LuongKhenthuong>(entity =>
        {
            entity.HasKey(e => new { e.Idluong, e.IdkhenThuong }).HasName("PK_Luong_KhenThuong");

            entity.ToTable("LUONG_KHENTHUONG");

            entity.Property(e => e.Idluong).HasColumnName("IDLuong");
            entity.Property(e => e.IdkhenThuong).HasColumnName("IDKhenThuong");

            entity.HasOne(d => d.IdkhenThuongNavigation).WithMany(p => p.LuongKhenthuongs)
                .HasForeignKey(d => d.IdkhenThuong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_KHE__IDKhe__09A971A2");

            entity.HasOne(d => d.IdluongNavigation).WithMany(p => p.LuongKhenthuongs)
                .HasForeignKey(d => d.Idluong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_KHE__IDLuo__08B54D69");
        });

        modelBuilder.Entity<LuongKhoantru>(entity =>
        {
            entity.HasKey(e => new { e.Idluong, e.IdkhoanTru }).HasName("PK_Luong_KhoanTru");

            entity.ToTable("LUONG_KHOANTRU");

            entity.Property(e => e.Idluong).HasColumnName("IDLuong");
            entity.Property(e => e.IdkhoanTru).HasColumnName("IDKhoanTru");

            entity.HasOne(d => d.IdkhoanTruNavigation).WithMany(p => p.LuongKhoantrus)
                .HasForeignKey(d => d.IdkhoanTru)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_KHO__IDKho__0D7A0286");

            entity.HasOne(d => d.IdluongNavigation).WithMany(p => p.LuongKhoantrus)
                .HasForeignKey(d => d.Idluong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_KHO__IDLuo__0C85DE4D");
        });

        modelBuilder.Entity<LuongPhucap>(entity =>
        {
            entity.HasKey(e => new { e.Idluong, e.IdtenPhuCap }).HasName("PK_Luong_PhuCap");

            entity.ToTable("LUONG_PHUCAP");

            entity.Property(e => e.Idluong).HasColumnName("IDLuong");
            entity.Property(e => e.IdtenPhuCap).HasColumnName("IDTenPhuCap");

            entity.HasOne(d => d.IdluongNavigation).WithMany(p => p.LuongPhucaps)
                .HasForeignKey(d => d.Idluong)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_PHU__IDLuo__10566F31");

            entity.HasOne(d => d.IdtenPhuCapNavigation).WithMany(p => p.LuongPhucaps)
                .HasForeignKey(d => d.IdtenPhuCap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LUONG_PHU__IDTen__114A936A");
        });

        modelBuilder.Entity<Magiaodich>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MAGIAODI__3214EC27ECDF5196");

            entity.ToTable("MAGIAODICH");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.MaGd)
                .HasMaxLength(500)
                .HasColumnName("MaGD");

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Magiaodiches)
                .HasForeignKey(d => d.IdnhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MAGIAODIC__IDNha__29221CFB");
        });

        modelBuilder.Entity<Nghiphep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NGHIPHEP__3214EC27ED6CE3F1");

            entity.ToTable("NGHIPHEP");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.LyDo).HasMaxLength(255);
            entity.Property(e => e.NgayXinPhep)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TinhTrang).HasDefaultValue(1);

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Nghipheps)
                .HasForeignKey(d => d.IdnhanVien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NGHIPHEP__IDNhan__7A672E12");
        });

        modelBuilder.Entity<Nguoidung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NGUOIDUN__3214EC27C1713BC3");

            entity.ToTable("NGUOIDUNG");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdnhanVien).HasColumnName("IDNhanVien");
            entity.Property(e => e.Idquyen).HasColumnName("IDQuyen");
            entity.Property(e => e.MatKhau).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TenDn)
                .HasMaxLength(255)
                .HasColumnName("TenDN");

            entity.HasOne(d => d.IdnhanVienNavigation).WithMany(p => p.Nguoidungs)
                .HasForeignKey(d => d.IdnhanVien)
                .HasConstraintName("FK__NGUOIDUNG__IDNha__70DDC3D8");

            entity.HasOne(d => d.IdquyenNavigation).WithMany(p => p.Nguoidungs)
                .HasForeignKey(d => d.Idquyen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NGUOIDUNG__IDQuy__6FE99F9F");
        });

        modelBuilder.Entity<Nhanvien>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NHANVIEN__3214EC276AEAE6F7");

            entity.ToTable("NHANVIEN");

            entity.HasIndex(e => e.MaNv, "UQ__NHANVIEN__2725D70B3F1315E1").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Cccd)
                .HasMaxLength(255)
                .HasColumnName("CCCD");
            entity.Property(e => e.DienThoaiNv)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("DienThoaiNV");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.HoKhau).HasMaxLength(255);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.IdbangCap).HasColumnName("IDBangCap");
            entity.Property(e => e.IdchucVu).HasColumnName("IDChucVu");
            entity.Property(e => e.IdchuyenMon).HasColumnName("IDChuyenMon");
            entity.Property(e => e.IddanToc).HasColumnName("IDDanToc");
            entity.Property(e => e.IdgioiTinh).HasColumnName("IDGioiTinh");
            entity.Property(e => e.IdphongBan).HasColumnName("IDPhongBan");
            entity.Property(e => e.IdquocTich).HasColumnName("IDQuocTich");
            entity.Property(e => e.IdtonGiao).HasColumnName("IDTonGiao");
            entity.Property(e => e.IdtrangThai).HasColumnName("IDTrangThai");
            entity.Property(e => e.IdtrinhDo).HasColumnName("IDTrinhDo");
            entity.Property(e => e.MaNv)
                .HasMaxLength(50)
                .HasColumnName("MaNV");
            entity.Property(e => e.NguyenQuan).HasMaxLength(255);
            entity.Property(e => e.NoiCap).HasMaxLength(255);
            entity.Property(e => e.NoiSinh).HasMaxLength(255);
            entity.Property(e => e.TamTru).HasMaxLength(255);
            entity.Property(e => e.ThuongTru).HasMaxLength(255);

            entity.HasOne(d => d.IdbangCapNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdbangCap)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDBang__60A75C0F");

            entity.HasOne(d => d.IdchucVuNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdchucVu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDChuc__5FB337D6");

            entity.HasOne(d => d.IdchuyenMonNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdchuyenMon)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDChuy__619B8048");

            entity.HasOne(d => d.IddanTocNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IddanToc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDDanT__5DCAEF64");

            entity.HasOne(d => d.IdgioiTinhNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdgioiTinh)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDGioi__5BE2A6F2");

            entity.HasOne(d => d.IdphongBanNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdphongBan)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDPhon__5EBF139D");

            entity.HasOne(d => d.IdquocTichNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdquocTich)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDQuoc__628FA481");

            entity.HasOne(d => d.IdtonGiaoNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdtonGiao)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDTonG__6383C8BA");

            entity.HasOne(d => d.IdtrangThaiNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdtrangThai)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDTran__5AEE82B9");

            entity.HasOne(d => d.IdtrinhDoNavigation).WithMany(p => p.Nhanviens)
                .HasForeignKey(d => d.IdtrinhDo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__NHANVIEN__IDTrin__5CD6CB2B");
        });

        modelBuilder.Entity<Nhom>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NHOM__3214EC2778590B79");

            entity.ToTable("NHOM");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MoTa).HasMaxLength(255);

            entity.HasMany(d => d.IdnhanViens).WithMany(p => p.Idnhoms)
                .UsingEntity<Dictionary<string, object>>(
                    "Nhomnhanvien",
                    r => r.HasOne<Nhanvien>().WithMany()
                        .HasForeignKey("IdnhanVien")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__NHOMNHANV__IDNha__05D8E0BE"),
                    l => l.HasOne<Nhom>().WithMany()
                        .HasForeignKey("Idnhom")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__NHOMNHANV__IDNho__04E4BC85"),
                    j =>
                    {
                        j.HasKey("Idnhom", "IdnhanVien").HasName("PK_Nhom_NhanVien");
                        j.ToTable("NHOMNHANVIEN");
                        j.IndexerProperty<int>("Idnhom").HasColumnName("IDNhom");
                        j.IndexerProperty<int>("IdnhanVien").HasColumnName("IDNhanVien");
                    });
        });

        modelBuilder.Entity<Phongban>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PHONGBAN__3214EC2708D52E78");

            entity.ToTable("PHONGBAN");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DienThoaiPb)
                .HasMaxLength(50)
                .HasColumnName("DienThoaiPB");
            entity.Property(e => e.TenPb)
                .HasMaxLength(255)
                .HasColumnName("TenPB");
        });

        modelBuilder.Entity<Phucap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__PHUCAP__3214EC2786EEDEBE");

            entity.ToTable("PHUCAP");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.LyDo).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<Quoctich>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QUOCTICH__3214EC27C71DBB3A");

            entity.ToTable("QUOCTICH");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenQt)
                .HasMaxLength(255)
                .HasColumnName("TenQT");
        });

        modelBuilder.Entity<Quyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__QUYEN__3214EC27FAEFB710");

            entity.ToTable("QUYEN");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Quyen1)
                .HasMaxLength(50)
                .HasColumnName("Quyen");
        });

        modelBuilder.Entity<Tongiao>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TONGIAO__3214EC2776D9DF19");

            entity.ToTable("TONGIAO");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenTg)
                .HasMaxLength(255)
                .HasColumnName("TenTG");
        });

        modelBuilder.Entity<Trangthai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TRANGTHA__3214EC2785F162B4");

            entity.ToTable("TRANGTHAI");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TrangThai1)
                .HasMaxLength(255)
                .HasColumnName("TrangThai");
        });

        modelBuilder.Entity<Trinhdo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TRINHDO__3214EC270FB63AF2");

            entity.ToTable("TRINHDO");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.TenTd)
                .HasMaxLength(255)
                .HasColumnName("TenTD");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

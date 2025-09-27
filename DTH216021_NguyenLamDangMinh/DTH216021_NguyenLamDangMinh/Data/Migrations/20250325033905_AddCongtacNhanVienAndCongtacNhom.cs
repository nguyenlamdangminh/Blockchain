using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DTH216021_NguyenLamDangMinh.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCongtacNhanVienAndCongtacNhom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.CreateTable(
                name: "BANGCAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBC = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__BANGCAP__3214EC27AD23CBD9", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CHUCVU",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCV = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CHUCVU__3214EC27B8967140", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CHUYENMON",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCM = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CHUYENMO__3214EC27ECF2F277", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DANTOC",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DANTOC__3214EC27F9AC0422", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "GIOITINH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GIOITINH__3214EC27AB07E897", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KHENTHUONG",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LyDo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoTienMacDinh = table.Column<double>(type: "float", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KHENTHUO__3214EC27A45CFBE4", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "KHOANTRU",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LyDo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoTienMacDinh = table.Column<double>(type: "float", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KHOANTRU__3214EC272C5DD0AC", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NHOM",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MoTa = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NHOM__3214EC27BC0D14C7", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PHONGBAN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenPB = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DienThoaiPB = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PHONGBAN__3214EC275A791B5E", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PHUCAP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LyDo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoTienMacDinh = table.Column<double>(type: "float", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PHUCAP__3214EC27BFBFFD5E", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "QUOCTICH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__QUOCTICH__3214EC27F8F7BA68", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "QUYEN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quyen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__QUYEN__3214EC2780325F6C", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TONGIAO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTG = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TONGIAO__3214EC27437490FE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRANGTHAI",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrangThai = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TRANGTHA__3214EC273773C63B", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TRINHDO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTD = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TRINHDO__3214EC27842741B5", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NHANVIEN",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNV = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: true),
                    NoiSinh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DienThoaiNV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NguyenQuan = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    HoKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ThuongTru = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TamTru = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CCCD = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayCap = table.Column<DateOnly>(type: "date", nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    HinhAnh = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    LuongCoBan = table.Column<int>(type: "int", nullable: true),
                    IDTrangThai = table.Column<int>(type: "int", nullable: false),
                    IDGioiTinh = table.Column<int>(type: "int", nullable: false),
                    IDTrinhDo = table.Column<int>(type: "int", nullable: false),
                    IDDanToc = table.Column<int>(type: "int", nullable: false),
                    IDPhongBan = table.Column<int>(type: "int", nullable: false),
                    IDChucVu = table.Column<int>(type: "int", nullable: false),
                    IDBangCap = table.Column<int>(type: "int", nullable: false),
                    IDChuyenMon = table.Column<int>(type: "int", nullable: false),
                    IDQuocTich = table.Column<int>(type: "int", nullable: false),
                    IDTonGiao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NHANVIEN__3214EC27E63620E6", x => x.ID);
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDBang__5DCAEF64",
                        column: x => x.IDBangCap,
                        principalTable: "BANGCAP",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDChuc__5CD6CB2B",
                        column: x => x.IDChucVu,
                        principalTable: "CHUCVU",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDChuy__5EBF139D",
                        column: x => x.IDChuyenMon,
                        principalTable: "CHUYENMON",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDDanT__5AEE82B9",
                        column: x => x.IDDanToc,
                        principalTable: "DANTOC",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDGioi__59063A47",
                        column: x => x.IDGioiTinh,
                        principalTable: "GIOITINH",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDPhon__5BE2A6F2",
                        column: x => x.IDPhongBan,
                        principalTable: "PHONGBAN",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDQuoc__5FB337D6",
                        column: x => x.IDQuocTich,
                        principalTable: "QUOCTICH",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDTonG__60A75C0F",
                        column: x => x.IDTonGiao,
                        principalTable: "TONGIAO",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDTran__5812160E",
                        column: x => x.IDTrangThai,
                        principalTable: "TRANGTHAI",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHANVIEN__IDTrin__59FA5E80",
                        column: x => x.IDTrinhDo,
                        principalTable: "TRINHDO",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "CONGTAC",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayBD = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayKT = table.Column<DateOnly>(type: "date", nullable: true),
                    DiaDiem = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MucDich = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<int>(type: "int", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IDNhanVien = table.Column<int>(type: "int", nullable: true),
                    IDNhom = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CONGTAC__3214EC27BC5B1F8C", x => x.ID);
                    table.ForeignKey(
                        name: "FK__CONGTAC__IDNhanV__6477ECF3",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__CONGTAC__IDNhom__656C112C",
                        column: x => x.IDNhom,
                        principalTable: "NHOM",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "DIEMDANH",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TGLamViec = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IDNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DIEMDANH__3214EC270ED846E2", x => x.ID);
                    table.ForeignKey(
                        name: "FK__DIEMDANH__IDNhan__693CA210",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "HOPDONGLAODONG",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHD = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NgayVaoLam = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true),
                    LuongCB = table.Column<double>(type: "float", nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    TrangThai = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    IDNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HOPDONGL__3214EC27947AC12F", x => x.ID);
                    table.ForeignKey(
                        name: "FK__HOPDONGLA__IDNha__6E01572D",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "LUONG",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TongThuNhap = table.Column<double>(type: "float", nullable: true),
                    NgayChi = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Thang = table.Column<int>(type: "int", nullable: false),
                    Nam = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IDNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LUONG__3214EC275489131C", x => x.ID);
                    table.ForeignKey(
                        name: "FK__LUONG__IDNhanVie__04E4BC85",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "NGHIPHEP",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LyDo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TinhTrang = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    NgayNghi = table.Column<DateOnly>(type: "date", nullable: true),
                    NgayXinPhep = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IDNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NGHIPHEP__3214EC2717DB5C85", x => x.ID);
                    table.ForeignKey(
                        name: "FK__NGHIPHEP__IDNhan__00200768",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "NGUOIDUNG",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDN = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    IDQuyen = table.Column<int>(type: "int", nullable: false),
                    IDNhanVien = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NGUOIDUN__3214EC2711E0C001", x => x.ID);
                    table.ForeignKey(
                        name: "FK__NGUOIDUNG__IDNha__72C60C4A",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NGUOIDUNG__IDQuy__71D1E811",
                        column: x => x.IDQuyen,
                        principalTable: "QUYEN",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "NHOMNHANVIEN",
                columns: table => new
                {
                    IDNhom = table.Column<int>(type: "int", nullable: false),
                    IDNhanVien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NHOM_NHANVIEN", x => new { x.IDNhom, x.IDNhanVien });
                    table.ForeignKey(
                        name: "FK__NHOMNHANV__IDNha__14270015",
                        column: x => x.IDNhanVien,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__NHOMNHANV__IDNho__1332DBDC",
                        column: x => x.IDNhom,
                        principalTable: "NHOM",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "CongtacNhanViens",
                columns: table => new
                {
                    CongtacId = table.Column<int>(type: "int", nullable: false),
                    NhanVienId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongtacNhanViens", x => new { x.CongtacId, x.NhanVienId });
                    table.ForeignKey(
                        name: "FK_CongtacNhanViens_CONGTAC_CongtacId",
                        column: x => x.CongtacId,
                        principalTable: "CONGTAC",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CongtacNhanViens_NHANVIEN_NhanVienId",
                        column: x => x.NhanVienId,
                        principalTable: "NHANVIEN",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CongtacNhoms",
                columns: table => new
                {
                    CongtacId = table.Column<int>(type: "int", nullable: false),
                    NhomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongtacNhoms", x => new { x.CongtacId, x.NhomId });
                    table.ForeignKey(
                        name: "FK_CongtacNhoms_CONGTAC_CongtacId",
                        column: x => x.CongtacId,
                        principalTable: "CONGTAC",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CongtacNhoms_NHOM_NhomId",
                        column: x => x.NhomId,
                        principalTable: "NHOM",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LUONG_KHENTHUONG",
                columns: table => new
                {
                    IDLuong = table.Column<int>(type: "int", nullable: false),
                    IDKhenThuong = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LUONG_KHENTHUONG", x => new { x.IDLuong, x.IDKhenThuong });
                    table.ForeignKey(
                        name: "FK__LUONG_KHE__IDKhe__18EBB532",
                        column: x => x.IDKhenThuong,
                        principalTable: "KHENTHUONG",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__LUONG_KHE__IDLuo__17F790F9",
                        column: x => x.IDLuong,
                        principalTable: "LUONG",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "LUONG_KHOANTRU",
                columns: table => new
                {
                    IDLuong = table.Column<int>(type: "int", nullable: false),
                    IDKhoanTru = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LUONG_KHOANTRU", x => new { x.IDLuong, x.IDKhoanTru });
                    table.ForeignKey(
                        name: "FK__LUONG_KHO__IDKho__09A971A2",
                        column: x => x.IDKhoanTru,
                        principalTable: "KHOANTRU",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__LUONG_KHO__IDLuo__08B54D69",
                        column: x => x.IDLuong,
                        principalTable: "LUONG",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "LUONG_PHUCAP",
                columns: table => new
                {
                    IDLuong = table.Column<int>(type: "int", nullable: false),
                    IDTenPhuCap = table.Column<int>(type: "int", nullable: false),
                    SoTien = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LUONG_PHUCAP", x => new { x.IDLuong, x.IDTenPhuCap });
                    table.ForeignKey(
                        name: "FK__LUONG_PHU__IDLuo__0C85DE4D",
                        column: x => x.IDLuong,
                        principalTable: "LUONG",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK__LUONG_PHU__IDTen__0D7A0286",
                        column: x => x.IDTenPhuCap,
                        principalTable: "PHUCAP",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CONGTAC_IDNhanVien",
                table: "CONGTAC",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_CONGTAC_IDNhom",
                table: "CONGTAC",
                column: "IDNhom");

            migrationBuilder.CreateIndex(
                name: "IX_CongtacNhanViens_NhanVienId",
                table: "CongtacNhanViens",
                column: "NhanVienId");

            migrationBuilder.CreateIndex(
                name: "IX_CongtacNhoms_NhomId",
                table: "CongtacNhoms",
                column: "NhomId");

            migrationBuilder.CreateIndex(
                name: "IX_DIEMDANH_IDNhanVien",
                table: "DIEMDANH",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_HOPDONGLAODONG_IDNhanVien",
                table: "HOPDONGLAODONG",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_LUONG_IDNhanVien",
                table: "LUONG",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_LUONG_KHENTHUONG_IDKhenThuong",
                table: "LUONG_KHENTHUONG",
                column: "IDKhenThuong");

            migrationBuilder.CreateIndex(
                name: "IX_LUONG_KHOANTRU_IDKhoanTru",
                table: "LUONG_KHOANTRU",
                column: "IDKhoanTru");

            migrationBuilder.CreateIndex(
                name: "IX_LUONG_PHUCAP_IDTenPhuCap",
                table: "LUONG_PHUCAP",
                column: "IDTenPhuCap");

            migrationBuilder.CreateIndex(
                name: "IX_NGHIPHEP_IDNhanVien",
                table: "NGHIPHEP",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_IDNhanVien",
                table: "NGUOIDUNG",
                column: "IDNhanVien");

            migrationBuilder.CreateIndex(
                name: "IX_NGUOIDUNG_IDQuyen",
                table: "NGUOIDUNG",
                column: "IDQuyen");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDBangCap",
                table: "NHANVIEN",
                column: "IDBangCap");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDChucVu",
                table: "NHANVIEN",
                column: "IDChucVu");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDChuyenMon",
                table: "NHANVIEN",
                column: "IDChuyenMon");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDDanToc",
                table: "NHANVIEN",
                column: "IDDanToc");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDGioiTinh",
                table: "NHANVIEN",
                column: "IDGioiTinh");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDPhongBan",
                table: "NHANVIEN",
                column: "IDPhongBan");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDQuocTich",
                table: "NHANVIEN",
                column: "IDQuocTich");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDTonGiao",
                table: "NHANVIEN",
                column: "IDTonGiao");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDTrangThai",
                table: "NHANVIEN",
                column: "IDTrangThai");

            migrationBuilder.CreateIndex(
                name: "IX_NHANVIEN_IDTrinhDo",
                table: "NHANVIEN",
                column: "IDTrinhDo");

            migrationBuilder.CreateIndex(
                name: "UQ__NHANVIEN__2725D70BFE30ECEC",
                table: "NHANVIEN",
                column: "MaNV",
                unique: true,
                filter: "[MaNV] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NHOMNHANVIEN_IDNhanVien",
                table: "NHOMNHANVIEN",
                column: "IDNhanVien");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CongtacNhanViens");

            migrationBuilder.DropTable(
                name: "CongtacNhoms");

            migrationBuilder.DropTable(
                name: "DIEMDANH");

            migrationBuilder.DropTable(
                name: "HOPDONGLAODONG");

            migrationBuilder.DropTable(
                name: "LUONG_KHENTHUONG");

            migrationBuilder.DropTable(
                name: "LUONG_KHOANTRU");

            migrationBuilder.DropTable(
                name: "LUONG_PHUCAP");

            migrationBuilder.DropTable(
                name: "NGHIPHEP");

            migrationBuilder.DropTable(
                name: "NGUOIDUNG");

            migrationBuilder.DropTable(
                name: "NHOMNHANVIEN");

            migrationBuilder.DropTable(
                name: "CONGTAC");

            migrationBuilder.DropTable(
                name: "KHENTHUONG");

            migrationBuilder.DropTable(
                name: "KHOANTRU");

            migrationBuilder.DropTable(
                name: "LUONG");

            migrationBuilder.DropTable(
                name: "PHUCAP");

            migrationBuilder.DropTable(
                name: "QUYEN");

            migrationBuilder.DropTable(
                name: "NHOM");

            migrationBuilder.DropTable(
                name: "NHANVIEN");

            migrationBuilder.DropTable(
                name: "BANGCAP");

            migrationBuilder.DropTable(
                name: "CHUCVU");

            migrationBuilder.DropTable(
                name: "CHUYENMON");

            migrationBuilder.DropTable(
                name: "DANTOC");

            migrationBuilder.DropTable(
                name: "GIOITINH");

            migrationBuilder.DropTable(
                name: "PHONGBAN");

            migrationBuilder.DropTable(
                name: "QUOCTICH");

            migrationBuilder.DropTable(
                name: "TONGIAO");

            migrationBuilder.DropTable(
                name: "TRANGTHAI");

            migrationBuilder.DropTable(
                name: "TRINHDO");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }
    }
}

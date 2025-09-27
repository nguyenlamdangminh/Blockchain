using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Nhanvien
{
    public int Id { get; set; }

    public string? MaNv { get; set; }

    public string HoTen { get; set; } = null!;

    public DateOnly? NgaySinh { get; set; }

    public string? NoiSinh { get; set; }

    public string? DienThoaiNv { get; set; }

    public string? Email { get; set; }

    public string? NguyenQuan { get; set; }

    public string? HoKhau { get; set; }

    public string? ThuongTru { get; set; }

    public string? TamTru { get; set; }

    public string? Cccd { get; set; }

    public DateOnly? NgayCap { get; set; }

    public string? NoiCap { get; set; }

    public string? HinhAnh { get; set; }

    public int? LuongCoBan { get; set; }

    public int IdtrangThai { get; set; }

    public int IdgioiTinh { get; set; }

    public int IdtrinhDo { get; set; }

    public int IddanToc { get; set; }

    public int IdphongBan { get; set; }

    public int IdchucVu { get; set; }

    public int IdbangCap { get; set; }

    public int IdchuyenMon { get; set; }

    public int IdquocTich { get; set; }

    public int IdtonGiao { get; set; }

    public virtual ICollection<Diemdanh> Diemdanhs { get; set; } = new List<Diemdanh>();

    public virtual ICollection<Hopdonglaodong> Hopdonglaodongs { get; set; } = new List<Hopdonglaodong>();

    public virtual Bangcap IdbangCapNavigation { get; set; } = null!;

    public virtual Chucvu IdchucVuNavigation { get; set; } = null!;

    public virtual Chuyenmon IdchuyenMonNavigation { get; set; } = null!;

    public virtual Dantoc IddanTocNavigation { get; set; } = null!;

    public virtual Gioitinh IdgioiTinhNavigation { get; set; } = null!;

    public virtual Phongban IdphongBanNavigation { get; set; } = null!;

    public virtual Quoctich IdquocTichNavigation { get; set; } = null!;

    public virtual Tongiao IdtonGiaoNavigation { get; set; } = null!;

    public virtual Trangthai IdtrangThaiNavigation { get; set; } = null!;

    public virtual Trinhdo IdtrinhDoNavigation { get; set; } = null!;

    public virtual ICollection<Luong> Luongs { get; set; } = new List<Luong>();

    public virtual ICollection<Magiaodich> Magiaodiches { get; set; } = new List<Magiaodich>();

    public virtual ICollection<Nghiphep> Nghipheps { get; set; } = new List<Nghiphep>();

    public virtual ICollection<Nguoidung> Nguoidungs { get; set; } = new List<Nguoidung>();

    public virtual ICollection<Congtac> IdcongTacs { get; set; } = new List<Congtac>();

    public virtual ICollection<Nhom> Idnhoms { get; set; } = new List<Nhom>();
}

using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Luong
{
    public int Id { get; set; }

    public double? TongThuNhap { get; set; }

    public DateTime? NgayChi { get; set; }

    public int Thang { get; set; }

    public int Nam { get; set; }

    public int TrangThai { get; set; }

    public int IdnhanVien { get; set; }

    public virtual Nhanvien IdnhanVienNavigation { get; set; } = null!;

    public virtual ICollection<LuongKhenthuong> LuongKhenthuongs { get; set; } = new List<LuongKhenthuong>();

    public virtual ICollection<LuongKhoantru> LuongKhoantrus { get; set; } = new List<LuongKhoantru>();

    public virtual ICollection<LuongPhucap> LuongPhucaps { get; set; } = new List<LuongPhucap>();
}

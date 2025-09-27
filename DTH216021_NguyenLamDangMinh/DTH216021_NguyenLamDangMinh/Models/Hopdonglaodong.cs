using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Hopdonglaodong
{
    public int Id { get; set; }

    public string? MaHd { get; set; }

    public DateOnly? NgayVaoLam { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public double? LuongCb { get; set; }

    public DateTime? NgayTao { get; set; }

    public int? TrangThai { get; set; }

    public int IdnhanVien { get; set; }

    public virtual Nhanvien IdnhanVienNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Nguoidung
{
    public int Id { get; set; }

    public string? TenDn { get; set; }

    public string? MatKhau { get; set; }

    public DateTime? NgayTao { get; set; }

    public int Idquyen { get; set; }

    public int? IdnhanVien { get; set; }

    public virtual Nhanvien? IdnhanVienNavigation { get; set; }

    public virtual Quyen IdquyenNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Nghiphep
{
    public int Id { get; set; }

    public string? LyDo { get; set; }

    public int? TinhTrang { get; set; }

    public DateOnly? NgayNghi { get; set; }

    public DateTime? NgayXinPhep { get; set; }

    public int IdnhanVien { get; set; }

    public virtual Nhanvien IdnhanVienNavigation { get; set; } = null!;
}

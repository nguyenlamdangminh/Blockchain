using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Diemdanh
{
    public int Id { get; set; }

    public DateOnly? TglamViec { get; set; }

    public DateTime? NgayTao { get; set; }

    public int IdnhanVien { get; set; }

    public virtual Nhanvien IdnhanVienNavigation { get; set; } = null!;
}

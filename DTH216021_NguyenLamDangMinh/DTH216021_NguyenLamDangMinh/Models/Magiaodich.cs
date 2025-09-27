using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Magiaodich
{
    public int Id { get; set; }

    public string? MaGd { get; set; }

    public int IdnhanVien { get; set; }

    public virtual Nhanvien IdnhanVienNavigation { get; set; } = null!;
}

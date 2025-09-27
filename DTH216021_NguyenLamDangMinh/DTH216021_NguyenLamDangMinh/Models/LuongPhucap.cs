using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class LuongPhucap
{
    public int Idluong { get; set; }

    public int IdtenPhuCap { get; set; }

    public double SoTien { get; set; }

    public virtual Luong IdluongNavigation { get; set; } = null!;

    public virtual Phucap IdtenPhuCapNavigation { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class LuongKhoantru
{
    public int Idluong { get; set; }

    public int IdkhoanTru { get; set; }

    public double SoTien { get; set; }

    public virtual Khoantru IdkhoanTruNavigation { get; set; } = null!;

    public virtual Luong IdluongNavigation { get; set; } = null!;
}

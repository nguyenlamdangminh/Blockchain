using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class LuongKhenthuong
{
    public int Idluong { get; set; }

    public int IdkhenThuong { get; set; }

    public double SoTien { get; set; }

    public virtual Khenthuong IdkhenThuongNavigation { get; set; } = null!;

    public virtual Luong IdluongNavigation { get; set; } = null!;
}

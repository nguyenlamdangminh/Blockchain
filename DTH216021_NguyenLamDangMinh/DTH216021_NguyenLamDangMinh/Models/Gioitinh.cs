using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Gioitinh
{
    public int Id { get; set; }

    public string? GioiTinh1 { get; set; }

    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();
}

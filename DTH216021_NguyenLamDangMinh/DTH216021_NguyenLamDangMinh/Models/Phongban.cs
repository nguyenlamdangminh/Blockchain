using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Phongban
{
    public int Id { get; set; }

    public string? TenPb { get; set; }

    public string? DienThoaiPb { get; set; }

    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();
}

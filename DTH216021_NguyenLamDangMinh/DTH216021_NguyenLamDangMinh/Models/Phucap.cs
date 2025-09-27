using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Phucap
{
    public int Id { get; set; }

    public string LyDo { get; set; } = null!;

    public double? SoTienMacDinh { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<LuongPhucap> LuongPhucaps { get; set; } = new List<LuongPhucap>();
}

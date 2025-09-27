using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Nhom
{
    public int Id { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<Congtac> IdcongTacs { get; set; } = new List<Congtac>();

    public virtual ICollection<Nhanvien> IdnhanViens { get; set; } = new List<Nhanvien>();
}

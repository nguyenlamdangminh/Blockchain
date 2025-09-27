using System;
using System.Collections.Generic;

namespace DTH216021_NguyenLamDangMinh.Models;

public partial class Congtac
{
    public int Id { get; set; }

    public DateOnly? NgayBd { get; set; }

    public DateOnly? NgayKt { get; set; }

    public string? DiaDiem { get; set; }

    public string? MucDich { get; set; }

    public int? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<Nhanvien> IdnhanViens { get; set; } = new List<Nhanvien>();

    public virtual ICollection<Nhom> Idnhoms { get; set; } = new List<Nhom>();
}

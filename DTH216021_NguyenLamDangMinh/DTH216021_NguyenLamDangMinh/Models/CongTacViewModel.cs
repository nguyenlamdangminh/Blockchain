using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class CongTacViewModel
    {
        public int Id { get; set; }
        public DateOnly? NgayBd { get; set; }    // Nullable
        public DateOnly? NgayKt { get; set; }    // Nullable
        public string? DiaDiem { get; set; }     // Nullable
        public string? MucDich { get; set; }     // Nullable
        public int? TrangThai { get; set; }      // Nullable
        public List<int> SelectedNhanVienIds { get; set; } = new List<int>(); // Để nhận từ form
        public List<int> SelectedNhomIds { get; set; } = new List<int>();     // Để nhận từ form
        public List<Nhanvien> NhanViens { get; set; } = new List<Nhanvien>(); // Để hiển thị
        public List<Nhom> Nhoms { get; set; } = new List<Nhom>();             // Để hiển thị
    }
}

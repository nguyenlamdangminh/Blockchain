using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class KhenThuongViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do khen thưởng")]
        public string LyDo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số tiền mặc định")]
        [Range(0, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn hoặc bằng 0")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double? SoTienMacDinh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public string? GhiChu { get; set; }
    }
}

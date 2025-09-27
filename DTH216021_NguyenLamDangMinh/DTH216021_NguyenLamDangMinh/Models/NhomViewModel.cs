using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class NhomViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        [StringLength(255)]
        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }

        [Display(Name = "Nhân viên")]
        [Required(ErrorMessage = "Vui lòng chọn ít nhất một nhân viên")]
        public int[] SelectedNhanVienIds { get; set; } // Mảng chứa ID của các nhân viên được chọn
    }
}

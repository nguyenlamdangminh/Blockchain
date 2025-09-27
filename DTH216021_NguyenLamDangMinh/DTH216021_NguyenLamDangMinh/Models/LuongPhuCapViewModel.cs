using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class LuongPhuCapViewModel
    {
        public int IdLuong { get; set; }          // ID của lương
        public int IdPhuCap { get; set; }         // ID của phụ cấp
        public string TenPhuCap { get; set; }     // Tên phụ cấp (lấy từ Phucap)

        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double SoTien { get; set; }        // Số tiền phụ cấp
        public bool IsSelected { get; set; }      // Checkbox để chọn phụ cấp trong form

    }
}

using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class LuongKhoanTruViewModel
    {
        public int IdLuong { get; set; }          // ID của lương
        public int IdKhoanTru { get; set; }       // ID của khoản trừ
        public string TenKhoanTru { get; set; }   // Tên khoản trừ (lấy từ Khoantru)
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double SoTien { get; set; }        // Số tiền khoản trừ
        public bool IsSelected { get; set; }
    }
}

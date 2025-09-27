using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class LuongKhenThuongViewModel
    {
        public int IdLuong { get; set; }          // ID của lương
        public int IdKhenThuong { get; set; }     // ID của khen thưởng
        public string TenKhenThuong { get; set; } // Tên khen thưởng (lấy từ Khenthuong)
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double SoTien { get; set; }        // Số tiền khen thưởng
        public bool IsSelected { get; set; }
    }
}

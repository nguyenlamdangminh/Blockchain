using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class TinhLuongViewModel
    {
        public int IdNhanVien { get; set; }
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double LuongCoBan { get; set; }
        public DateTime NgayChi { get; set; }
        public int Thang { get; set; } // Thêm Thang
        public int Nam { get; set; }   // Thêm Nam

        public List<LuongKhenThuongViewModel> DanhSachKhenThuong { get; set; } = new List<LuongKhenThuongViewModel>();
        public List<LuongPhuCapViewModel> DanhSachPhuCap { get; set; } = new List<LuongPhuCapViewModel>();
        public List<LuongKhoanTruViewModel> DanhSachKhoanTru { get; set; } = new List<LuongKhoanTruViewModel>();
        public int[] SelectedKhenThuongIds { get; set; }
        public int[] SelectedPhuCapIds { get; set; }
        public int[] SelectedKhoanTruIds { get; set; }
    }
}

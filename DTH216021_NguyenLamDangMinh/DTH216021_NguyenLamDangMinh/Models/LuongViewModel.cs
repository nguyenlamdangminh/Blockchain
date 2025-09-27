using System.ComponentModel.DataAnnotations;

namespace DTH216021_NguyenLamDangMinh.Models
{
    public class LuongViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Tổng thu nhập")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public double TongThuNhap { get; set; }

        [Display(Name = "Ngày chi")]
        [DataType(DataType.Date)]
        public DateTime? NgayChi { get; set; }

        [Display(Name = "Tháng")]
        public int Thang { get; set; }

        [Display(Name = "Năm")]
        public int Nam { get; set; }

        [Display(Name = "Trạng thái")]
        public int TrangThai { get; set; }

        [Display(Name = "ID Nhân viên")]
        public int IdNhanVien { get; set; }

        [Display(Name = "Mã nhân viên")]
        public string MaNhanVien { get; set; } // Lấy từ Nhanvien.IdnhanVienNavigation

        [Display(Name = "Tên nhân viên")]
        public string TenNhanVien { get; set; } // Lấy từ Nhanvien.IdnhanVienNavigation

        [Display(Name = "Lương cơ bản")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public int LuongCoBan { get; set; } // Lấy từ Nhanvien.IdnhanVienNavigation

        [Display(Name = "Khen thưởng")]
        public List<LuongKhenThuongViewModel> DanhSachKhenThuong { get; set; } = new List<LuongKhenThuongViewModel>();

        [Display(Name = "Phụ cấp")]
        public List<LuongPhuCapViewModel> DanhSachPhuCap { get; set; } = new List<LuongPhuCapViewModel>();

        [Display(Name = "Khoản trừ")]
        public List<LuongKhoanTruViewModel> DanhSachKhoanTru { get; set; } = new List<LuongKhoanTruViewModel>();
    }
}

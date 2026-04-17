using System.ComponentModel.DataAnnotations;

namespace EcomerMVC.ViewModels
{
    public class RegisterVM
    {
        [Display(Name = "Tên đăng nhập")]
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        [MaxLength(20, ErrorMessage = "Tên đăng nhập không được vượt quá 20 ký tự.")]
        public string MaKh { get; set; }

        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự.")]
        public string MatKhau { get; set; }

        [Display(Name = "Họ và tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
        [MaxLength(50, ErrorMessage = "Họ tên không được vượt quá 50 ký tự.")]
        public string HoTen { get; set; }

        [Display(Name = "Giới tính")]
        public bool GioiTinh { get; set; } = true;

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date, ErrorMessage = "Định dạng ngày sinh không hợp lệ.")]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [MaxLength(150, ErrorMessage = "Địa chỉ không được vượt quá 150 ký tự.")]
        public string DiaChi { get; set; }

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        // Bắt lỗi số điện thoại Việt Nam: Bắt đầu bằng số 0, theo sau là các đầu số hợp lệ (3,5,7,8,9) và đủ 10 số.
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string DienThoai { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ (ví dụ: abc@gmail.com).")]
        public string Email { get; set; }

        [Display(Name = "Hình đại diện")]
        public string? Hinh { get; set; }
    }
}

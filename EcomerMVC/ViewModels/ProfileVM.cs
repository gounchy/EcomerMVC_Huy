using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace EcomerMVC.ViewModels
{
    public class ProfileVM
    {
        public string MaKh { get; set; } = null!;

        [Display(Name = "Họ và Tên")]
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string HoTen { get; set; } = null!;

        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [Display(Name = "Điện thoại")]
        public string? DienThoai { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Chưa đúng định dạng email")]
        public string Email { get; set; } = null!;

        // Chứa tên file ảnh đang lưu trong CSDL để hiển thị
        public string? HinhMacDinh { get; set; }

        // Để hứng file ảnh mới nếu khách hàng bấm cập nhật avatar
        [Display(Name = "Chọn ảnh đại diện mới")]
        public IFormFile? HinhDaiDien { get; set; }
    }
}
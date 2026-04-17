using AutoMapper;
using EcomerMVC.Data;
using EcomerMVC.Helper;
using EcomerMVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EcomerMVC.Controllers
{
    public class KhachHangController : Controller
    {

        private readonly Hshop2023Context _context;
        private readonly IMapper _mapper;

        public KhachHangController(Hshop2023Context context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        #region Register
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DangKy(RegisterVM model, IFormFile? Hinh)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var khachhang = _mapper.Map<KhachHang>(model);
                    khachhang.RandomKey = Util.GenerateRandomKey();
                    khachhang.MatKhau = model.MatKhau.ToMd5Hash(khachhang.RandomKey);
                    khachhang.HieuLuc = true;//Sẽ xử lí khi dùng mail active
                    khachhang.VaiTro = 0;

                    if (Hinh != null)
                    {
                        khachhang.Hinh = Util.UploadHinh(Hinh, "KhachHang");
                    }
                    _context.Add(khachhang);
                    _context.SaveChanges();
                    TempData["ThongBaoThanhCong"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";

                    return RedirectToAction("DangNhap", "KhachHang");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Đã có lỗi xảy ra trong quá trình lưu dữ liệu: " + ex.Message);
                }
            }
            return View(model);
        }
        #endregion

        #region Login in
        [HttpGet]
        public IActionResult DangNhap(string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DangNhap(LoginVM model, string? ReturnUrl)
        {
            ViewBag.ReturnUrl = ReturnUrl;
            if (ModelState.IsValid)
            {
                var khachHang = _context.KhachHangs.SingleOrDefault(kh => kh.MaKh == model.Username);
                if (khachHang == null)
                {
                    ModelState.AddModelError("Loi", "Sai thông tin đăng nhập");
                }
                else
                {
                    if (!khachHang.HieuLuc)
                    {
                        ModelState.AddModelError("Loi", "Tài Khoản đã bị khoá.Vui lòng liên hệ admin");
                    }
                    else
                    {
                        if (khachHang.MatKhau != model.Password.ToMd5Hash(khachHang.RandomKey))
                        {
                            ModelState.AddModelError("Loi", "Sai thông tin đăng nhập");
                        }
                        else
                        {
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.Email,khachHang.Email),
                                new Claim(ClaimTypes.Name,khachHang.HoTen),
                                new Claim("CustomerID",khachHang.MaKh),

                                new Claim(ClaimTypes.Role,"Customer")
                            };
                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                            await HttpContext.SignInAsync(claimsPrincipal);

                            if (Url.IsLocalUrl(ReturnUrl))
                            {
                                return Redirect(ReturnUrl);
                            }
                            else
                            {
                                return Redirect("/");
                            }
                        }
                    }
                }

            }
            return View();
        }
        #endregion
        #region Profile
        [Authorize]
        [HttpGet]
        public IActionResult Profile()
        {
            // Lấy mã khách hàng từ Cookie đã lưu lúc đăng nhập
            var maKh = User.Claims.FirstOrDefault(c => c.Type == "CustomerID")?.Value;

            // Tìm thông tin khách hàng trong Database
            var khachHang = _context.KhachHangs.SingleOrDefault(kh => kh.MaKh == maKh);
            if (khachHang == null) return RedirectToAction("DangNhap");

            // Đẩy dữ liệu sang ViewModel
            var result = new ProfileVM
            {
                MaKh = khachHang.MaKh,
                HoTen = khachHang.HoTen,
                Email = khachHang.Email,
                DienThoai = khachHang.DienThoai,
                DiaChi = khachHang.DiaChi,
                HinhMacDinh = khachHang.Hinh // Tên hình cũ
            };

            return View(result);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Profile(ProfileVM model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var khachHang = _context.KhachHangs.SingleOrDefault(kh => kh.MaKh == model.MaKh);
                    if (khachHang != null)
                    {
                        // Cập nhật các thông tin văn bản
                        khachHang.HoTen = model.HoTen;
                        khachHang.DiaChi = model.DiaChi;
                        khachHang.DienThoai = model.DienThoai;
                        khachHang.Email = model.Email;

                        // Nếu có chọn ảnh mới thì mới upload và lưu lại
                        if (model.HinhDaiDien != null)
                        {
                            khachHang.Hinh = Util.UploadHinh(model.HinhDaiDien, "KhachHang");
                        }

                        _context.Update(khachHang);
                        _context.SaveChanges();

                        TempData["ThongBao"] = "Cập nhật thông tin thành công!";
                        return RedirectToAction("Profile");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật: " + ex.Message);
                }
            }
            return View(model);
        }
        #endregion
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return Redirect("/");
        }
    }
}

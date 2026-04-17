using EcomerMVC.Data;
using EcomerMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
namespace EcomerMVC.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        public readonly Hshop2023Context _context;
        public MenuViewComponent(Hshop2023Context context) => _context = context;
        public IViewComponentResult Invoke()
        {
            var data = _context.Loais.Select(lo => new MenuVM
            {
                MaLoai = lo.MaLoai,
                TenLoai = lo.TenLoai,
                SoLuong = lo.HangHoas.Count
            }).OrderBy(p => p.TenLoai);

            return View(data); // Default.cshtml
                               //return View("Default", data);
        }
    }
}

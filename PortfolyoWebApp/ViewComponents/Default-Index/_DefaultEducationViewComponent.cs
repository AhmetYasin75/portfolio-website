using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // Bu ViewComponent, ana sayfada "Eğitim" bölümünü besleyecek.
    // About/Banner'dan farkı: burada TEK kayıt değil, LİSTE dönüyoruz.
    public class _DefaultEducationViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultEducationViewComponent(AppDbContext context)
        {
            _context = context;
        }

        // InvokeAsync -> ViewComponent çağrıldığında çalışan metod.
        // Task<IViewComponentResult> dönüyor çünkü asenkron çalışıyoruz.
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Eğitimleri en yeni başlangıç yılından en eskiye doğru sıralıyoruz
            // (kullanıcı en son okuduğu okulu üstte görsün diye)
            var educations = _context.Educations
                .OrderByDescending(e => e.StartYear)
                .ToList();

            // View() metoduna listeyi veriyoruz, Model olarak View'e gidecek
            return View(educations);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultAboutViewComponent -> Ana sayfadaki "Hakkımda" bölümünü besler.
    // ViewComponent'ler Controller'lara benzer, ama tek bir sayfa parçasını
    // (partial UI) render etmek için kullanılır, kendi route'ları yoktur.
    public class _DefaultAboutViewComponent : ViewComponent
    {
        // Dependency Injection ile AppDbContext'i alıyoruz.
        // Program.cs'de "AddDbContext" ile kayıt ettiğimiz için 
        // ASP.NET Core bunu otomatik olarak buraya enjekte ediyor.
        private readonly AppDbContext _context;

        public _DefaultAboutViewComponent(AppDbContext context)
        {
            _context = context;
        }

        // Invoke -> ViewComponent çağrıldığında çalışan metod.
        public IViewComponentResult Invoke()
        {
            // About tablosunda tek bir kayıt olacağı için FirstOrDefault kullanıyoruz.
            var about = _context.Abouts.FirstOrDefault();

            // About bölümünde yetenekleri de gösterebilmek için
            // Skills listesini ViewData'ya koyuyoruz.
            var skills = _context.Skills
                .Where(s => s.IsActive)
                .ToList();

            ViewData["Skills"] = skills;

            // View() -> Views/Shared/Components/_DefaultAbout/Default.cshtml 
            // dosyasını bulup, "about" verisini o View'e Model olarak gönderir.
            return View(about);
        }
    }
}
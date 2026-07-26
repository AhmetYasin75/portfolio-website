using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // Ana sayfada "Deneyim" bölümünü besleyecek ViewComponent.
    // Education'daki gibi liste dönüyoruz.
    public class _DefaultExperienceViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultExperienceViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // En yeni deneyim (en büyük StartYear) en üstte görünsün
            var experiences = _context.Experiences
                .OrderByDescending(e => e.StartYear)
                .ToList();

            return View(experiences);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    public class _DefaultSkillViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultSkillViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Ana sayfada SADECE IsActive=true olan yetenekleri gösteriyoruz.
            // Admin, panelden bir yeteneği "pasif" yapınca sitede otomatik kaybolur.
            var skills = _context.Skills
                .Where(s => s.IsActive)
                .ToList();

            return View(skills);
        }
    }
}
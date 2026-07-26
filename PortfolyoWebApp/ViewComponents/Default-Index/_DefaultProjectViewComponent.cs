using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    public class _DefaultProjectViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultProjectViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Yine Include/ThenInclude -> her projenin teknoloji etiketlerini
            // ana sayfada göstermek için TechStack bilgilerini de birlikte çekiyoruz
            var projects = _context.Projects
                .Include(p => p.ProjectTechStacks)
                    .ThenInclude(pts => pts.TechStack)
                .ToList();

            return View(projects);
        }
    }
}
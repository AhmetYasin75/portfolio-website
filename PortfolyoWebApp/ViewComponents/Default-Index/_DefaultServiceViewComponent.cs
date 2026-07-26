using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    public class _DefaultServiceViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultServiceViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var services = _context.Services.ToList();
            return View(services);
        }
    }
}
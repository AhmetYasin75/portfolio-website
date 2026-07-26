using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    public class _DefaultTestimonialViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultTestimonialViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var testimonials = _context.Testimonials.ToList();
            return View(testimonials);
        }
    }
}
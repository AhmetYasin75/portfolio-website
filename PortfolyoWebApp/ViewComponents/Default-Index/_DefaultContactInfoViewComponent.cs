using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    public class _DefaultContactInfoViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public _DefaultContactInfoViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var contactInfo = _context.ContactInfos.FirstOrDefault();
            return View(contactInfo);
        }
    }
}
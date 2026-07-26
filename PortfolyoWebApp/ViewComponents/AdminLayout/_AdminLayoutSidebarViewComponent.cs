using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.AdminLayout
{
    // _AdminLayoutSidebarViewComponent -> Admin panelindeki sol menüyü (sidebar) besler.
    public class _AdminLayoutSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.AdminLayout
{
    // _AdminLayoutHeadViewComponent -> Admin panelinin <head> içeriğini besler
    // (title, tailwind cdn, font ve stil tanımları).
    public class _AdminLayoutHeadViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
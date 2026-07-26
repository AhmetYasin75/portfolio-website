using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultTopNavbarViewComponent -> Layout'un üst navigasyon çubuðunu besler.
    // Marka ismi, menü linkleri ve "Hadi Konuþalým" butonunu içerir.
    public class _DefaultTopNavbarViewComponent : ViewComponent
    {
        // Invoke -> ViewComponent çaðrýldýðýnda çalýþan metod.
        public IViewComponentResult Invoke()
        {
            // View() -> Views/Shared/Components/_DefaultTopNavbar/Default.cshtml 
            // dosyasýný bulup render eder.
            return View();
        }
    }
}

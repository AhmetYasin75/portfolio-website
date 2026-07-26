using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultHeadViewComponent -> Layout'un <head> bölümünü besler.
    // Tüm meta tag'ler, font linkler, Tailwind CSS ve özel stil tanýmlarý buradan gelir.
    public class _DefaultHeadViewComponent : ViewComponent
    {
        // Invoke -> ViewComponent çaðrýldýðýnda çalýþan metod.
        public IViewComponentResult Invoke()
        {
            // View() -> Views/Shared/Components/_DefaultHead/Default.cshtml 
            // dosyasýný bulup render eder.
            return View();
        }
    }
}

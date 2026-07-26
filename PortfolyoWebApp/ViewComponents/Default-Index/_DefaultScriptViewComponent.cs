using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultScriptViewComponent -> Layout'un slider JavaScript fonksiyonlarýný besler.
    // Slider kontrolleri (prev-btn, next-btn) ve smooth scroll mantýðýný içerir.
    public class _DefaultScriptViewComponent : ViewComponent
    {
        // Invoke -> ViewComponent çaðrýldýðýnda çalýþan metod.
        public IViewComponentResult Invoke()
        {
            // View() -> Views/Shared/Components/_DefaultScript/Default.cshtml 
            // dosyasýný bulup render eder.
            return View();
        }
    }
}

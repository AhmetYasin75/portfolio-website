using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultFooterViewComponent -> Layout'un alt footer bölümünü besler.
    // Marka ismi, copyright bilgisi ve sosyal medya linklerini içerir.
    public class _DefaultFooterViewComponent : ViewComponent
    {
        // Invoke -> ViewComponent çaðrýldýðýnda çalýþan metod.
        public IViewComponentResult Invoke()
        {
            // View() -> Views/Shared/Components/_DefaultFooter/Default.cshtml 
            // dosyasýný bulup render eder.
            return View();
        }
    }
}

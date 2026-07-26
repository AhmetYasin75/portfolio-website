using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.Controllers
{
    // DefaultController -> Sitenin ana (public) tek sayfasını gösterir.
    // Bu controller'ın Index action'ı, tüm bölümleri (About, Banner, 
    // ContactInfo vb.) barındıran TEK bir View döndürecek.
    // O View'in içindeki her bölüm ise ayrı bir ViewComponent ile beslenecek.
    public class DefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
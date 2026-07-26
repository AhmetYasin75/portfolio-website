using Microsoft.AspNetCore.Mvc;

namespace PortfolyoWebApp.ViewComponents.Default_Index
{
    // _DefaultUserMessageViewComponent -> Ana sayfadaki iletişim formunu (mesaj gönderme) besler.
    // Veritabanından veri çekmiyor, sadece formu render ediyor;
    // form gönderildiğinde MessageController.Send bunu karşılıyor.
    public class _DefaultUserMessageViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
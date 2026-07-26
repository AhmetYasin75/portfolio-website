using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // MessageController -> Ziyaretçilerin iletişim formundan gönderdiği mesajları
    // veritabanına kaydeden PUBLIC (giriş gerektirmeyen) controller.
    public class MessageController : Controller
    {
        private readonly AppDbContext _context;

        public MessageController(AppDbContext context)
        {
            _context = context;
        }

        // POST: /Message/Send
        // Ana sayfadaki iletişim formu bu action'a POST edecek.
        [HttpPost]
        public IActionResult Send(UserMessage message)
        {
            // Formdan gelen Name, Email, MessageBody dolu geldi mi diye basit bir kontrol
            if (string.IsNullOrWhiteSpace(message.Name) ||
                string.IsNullOrWhiteSpace(message.Email) ||
                string.IsNullOrWhiteSpace(message.MessageBody))
            {
                // Boş geçilen alan varsa, ana sayfaya geri dön (ileride burada hata mesajı da gösterebiliriz)
                return RedirectToAction("Index", "Default");
            }

            // IsRead'i özellikle belirtmiyoruz -> bool'un varsayılan değeri zaten "false"
            // (yeni gelen mesaj = okunmamış, entity'de de bunu böyle yorumlamıştık)
            _context.UserMessages.Add(message);
            _context.SaveChanges();

            // Mesaj gönderildikten sonra ziyaretçiyi tekrar ana sayfaya yönlendiriyoruz
            return RedirectToAction("Index", "Default");
        }
    }
}
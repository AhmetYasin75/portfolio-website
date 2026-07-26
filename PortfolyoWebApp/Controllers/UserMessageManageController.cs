using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.Controllers
{
    // UserMessageManageController -> Admin panelinde gelen mesajları yönetir.
    // Diğerlerinden farkı: Create yok (mesajlar ziyaretçiden geliyor),
    // bunun yerine okundu/okunmadı mantığı ve filtreleme var.
    public class UserMessageManageController : BaseController
    {
        private readonly AppDbContext _context;

        public UserMessageManageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /UserMessageManage?filter=unread
        // filter parametresi opsiyonel -> hiç yazılmazsa "all" kabul edilir (varsayılan değer sayesinde)
        public IActionResult Index(string filter = "all")
        {
            // Önce tüm mesajları çekiyoruz, en yeni mesaj en üstte olacak şekilde sıralıyoruz
            var query = _context.UserMessages.OrderByDescending(m => m.Id).AsQueryable();

            // filter'a göre sorguyu daraltıyoruz
            if (filter == "unread")
            {
                query = query.Where(m => !m.IsRead);
            }
            else if (filter == "read")
            {
                query = query.Where(m => m.IsRead);
            }
            // filter == "all" ise hiçbir Where uygulamıyoruz, hepsini gösteriyoruz

            var messages = query.ToList();

            // Aktif filtreyi View'e taşıyoruz ki sekmelerden hangisinin "seçili" göründüğünü bilelim
            ViewBag.ActiveFilter = filter;

            // Ayrıca dashboard'da ve sayfa başlığında kullanmak için okunmamış mesaj sayısını da taşıyalım
            ViewBag.UnreadCount = _context.UserMessages.Count(m => !m.IsRead);

            return View(messages);
        }

        // GET: /UserMessageManage/Details/5
        // Bir mesajın detayına girildiğinde -> hem detayı gösteriyoruz hem de otomatik "okundu" işaretliyoruz
        public IActionResult Details(int id)
        {
            var message = _context.UserMessages.Find(id);
            if (message == null) return NotFound();

            // Eğer mesaj henüz okunmadıysa, okundu olarak işaretleyip kaydediyoruz.
            // "if (!message.IsRead)" kontrolü koymamızın sebebi: zaten okunmuşsa
            // gereksiz yere veritabanına tekrar UPDATE göndermeyelim.
            if (!message.IsRead)
            {
                message.IsRead = true;
                _context.SaveChanges();
            }

            return View(message);
        }

        // GET: /UserMessageManage/Delete/5
        public IActionResult Delete(int id)
        {
            var message = _context.UserMessages.Find(id);
            if (message == null) return NotFound();
            return View(message);
        }

        // POST: /UserMessageManage/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var message = _context.UserMessages.Find(id);
            _context.UserMessages.Remove(message);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
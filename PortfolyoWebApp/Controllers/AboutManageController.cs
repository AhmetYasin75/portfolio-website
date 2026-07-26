using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // AboutManageController -> Admin panelinde "Hakkımda" bilgisini yönetir (CRUD).
    public class AboutManageController : BaseController
    {
        private readonly AppDbContext _context;

        public AboutManageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /AboutManage
        // Tüm About kayıtlarını listeler (normalde tek kayıt olacak).
        public IActionResult Index()
        {
            var abouts = _context.Abouts.ToList();
            return View(abouts);
        }

        // GET: /AboutManage/Create
        // Boş formu gösterir.
        public IActionResult Create()
        {
            return View();
        }

        // POST: /AboutManage/Create
        // Form gönderildiğinde çalışır, yeni kaydı veritabanına ekler.
        [HttpPost]
        public IActionResult Create(About about)
        {
            // ModelState.IsValid -> Entity üzerindeki [Required] gibi kurallara uyuluyor mu kontrol eder.
            // About'ta attribute yok ama ileride Project gibi entity'lerde bu önemli olacak.
            _context.Abouts.Add(about);
            _context.SaveChanges();

            // İşlem bitince listeleme sayfasına geri dön
            return RedirectToAction("Index");
        }

        // GET: /AboutManage/Edit/5
        // id parametresi -> düzenlenecek kaydın Id'si, URL'den otomatik gelir.
        public IActionResult Edit(int id)
        {
            var about = _context.Abouts.Find(id);
            if (about == null)
            {
                return NotFound();
            }
            return View(about);
        }

        // POST: /AboutManage/Edit/5
        [HttpPost]
        public IActionResult Edit(About about)
        {
            _context.Abouts.Update(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /AboutManage/Delete/5
        public IActionResult Delete(int id)
        {
            var about = _context.Abouts.Find(id);
            if (about == null)
            {
                return NotFound();
            }
            return View(about);
        }

        // POST: /AboutManage/Delete/5
        // Not: HTML formları DELETE metodunu desteklemez, bu yüzden 
        // "silme onay sayfası" GET ile gösterilir, gerçek silme POST ile yapılır.
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var about = _context.Abouts.Find(id);
            _context.Abouts.Remove(about);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
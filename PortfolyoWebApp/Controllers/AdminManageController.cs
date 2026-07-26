using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // AdminManageController -> Panelde admin kullanıcılarını yönetir.
    // DİKKAT: Bu entity login sistemiyle doğrudan bağlantılı, o yüzden
    // Delete işleminde "kendi kendini silme" gibi bir riske karşı basit bir kontrol ekleyeceğiz.
    public class AdminManageController : BaseController
    {
        private readonly AppDbContext _context;

        public AdminManageController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var admins = _context.Admins.ToList();
            return View(admins);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Admin admin)
        {
            _context.Admins.Add(admin);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();
            return View(admin);
        }

        [HttpPost]
        public IActionResult Edit(Admin admin)
        {
            _context.Admins.Update(admin);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var admin = _context.Admins.Find(id);
            if (admin == null) return NotFound();
            return View(admin);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Basit bir güvenlik kontrolü: sistemde SADECE 1 admin kaldıysa silmeye izin vermiyoruz,
            // yoksa hiç admin kalmaz ve login ekranından içeri kimse giremez (kilitli kalırsın).
            var toplamAdminSayisi = _context.Admins.Count();
            if (toplamAdminSayisi <= 1)
            {
                TempData["HataMesaji"] = "Sistemde en az 1 admin kalmalı, son admin silinemez.";
                return RedirectToAction("Index");
            }

            var admin = _context.Admins.Find(id);
            _context.Admins.Remove(admin);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
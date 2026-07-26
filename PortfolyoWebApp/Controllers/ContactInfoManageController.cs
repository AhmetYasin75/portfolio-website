using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    public class ContactInfoManageController : BaseController
    {
        private readonly AppDbContext _context;

        public ContactInfoManageController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var items = _context.ContactInfos.ToList();
            return View(items);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ContactInfo contactInfo)
        {
            _context.ContactInfos.Add(contactInfo);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var item = _context.ContactInfos.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public IActionResult Edit(ContactInfo contactInfo)
        {
            _context.ContactInfos.Update(contactInfo);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var item = _context.ContactInfos.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _context.ContactInfos.Find(id);
            _context.ContactInfos.Remove(item);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
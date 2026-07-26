using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // EducationManageController -> Admin panelinde eğitim geçmişi (Education) 
    // kayıtlarının CRUD işlemlerini yönetir.
    public class EducationManageController : BaseController
    {
        private readonly AppDbContext _context;

        public EducationManageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /EducationManage
        // Tüm eğitim kayıtlarını listeler. Education birden fazla olabileceği
        // için burada gerçek bir liste görüntüsü söz konusu (About/Banner'dan farklı).
        public IActionResult Index()
        {
            var educations = _context.Educations.ToList();
            return View(educations);
        }

        // GET: /EducationManage/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /EducationManage/Create
        [HttpPost]
        public IActionResult Create(Education education)
        {
            _context.Educations.Add(education);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /EducationManage/Edit/5
        public IActionResult Edit(int id)
        {
            var education = _context.Educations.Find(id);
            if (education == null) return NotFound();
            return View(education);
        }

        // POST: /EducationManage/Edit/5
        [HttpPost]
        public IActionResult Edit(Education education)
        {
            _context.Educations.Update(education);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /EducationManage/Delete/5
        public IActionResult Delete(int id)
        {
            var education = _context.Educations.Find(id);
            if (education == null) return NotFound();
            return View(education);
        }

        // POST: /EducationManage/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var education = _context.Educations.Find(id);
            _context.Educations.Remove(education);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
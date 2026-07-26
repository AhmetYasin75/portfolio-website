using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // ExperienceManageController -> Admin panelinde iş deneyimi (Experience) 
    // kayıtlarının CRUD işlemlerini yönetir. Desen Education ile birebir aynı.
    public class ExperienceManageController : BaseController
    {
        private readonly AppDbContext _context;

        public ExperienceManageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /ExperienceManage
        public IActionResult Index()
        {
            var experiences = _context.Experiences.ToList();
            return View(experiences);
        }

        // GET: /ExperienceManage/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /ExperienceManage/Create
        [HttpPost]
        public IActionResult Create(Experience experience)
        {
            _context.Experiences.Add(experience);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /ExperienceManage/Edit/5
        public IActionResult Edit(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null) return NotFound();
            return View(experience);
        }

        // POST: /ExperienceManage/Edit/5
        [HttpPost]
        public IActionResult Edit(Experience experience)
        {
            _context.Experiences.Update(experience);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /ExperienceManage/Delete/5
        public IActionResult Delete(int id)
        {
            var experience = _context.Experiences.Find(id);
            if (experience == null) return NotFound();
            return View(experience);
        }

        // POST: /ExperienceManage/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var experience = _context.Experiences.Find(id);
            _context.Experiences.Remove(experience);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // TechStackManageController -> Admin panelinde kullanılabilir teknolojilerin
    // (React, .NET, SQL Server vb.) CRUD işlemleri. Bu bir "lookup" tablo yönetimi.
    public class TechStackManageController : BaseController
    {
        private readonly AppDbContext _context;

        public TechStackManageController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var techStacks = _context.TechStacks.ToList();
            return View(techStacks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(TechStack techStack)
        {
            _context.TechStacks.Add(techStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var techStack = _context.TechStacks.Find(id);
            if (techStack == null) return NotFound();
            return View(techStack);
        }

        [HttpPost]
        public IActionResult Edit(TechStack techStack)
        {
            _context.TechStacks.Update(techStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var techStack = _context.TechStacks.Find(id);
            if (techStack == null) return NotFound();
            return View(techStack);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var techStack = _context.TechStacks.Find(id);
            _context.TechStacks.Remove(techStack);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
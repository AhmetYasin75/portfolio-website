using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    // SkillManageController -> Admin panelinde yeteneklerin (Skill) CRUD işlemleri
    public class SkillManageController : BaseController
    {
        private readonly AppDbContext _context;

        public SkillManageController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var skills = _context.Skills.ToList();
            return View(skills);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Skill skill)
        {
            _context.Skills.Add(skill);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpPost]
        public IActionResult Edit(Skill skill)
        {
            _context.Skills.Update(skill);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var skill = _context.Skills.Find(id);
            if (skill == null) return NotFound();
            return View(skill);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var skill = _context.Skills.Find(id);
            _context.Skills.Remove(skill);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
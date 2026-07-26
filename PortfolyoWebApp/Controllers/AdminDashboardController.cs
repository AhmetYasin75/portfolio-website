using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.Controllers
{
    public class AdminDashboardController : BaseController
    {
        private readonly AppDbContext _context;
        public AdminDashboardController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // 2. İSTATİSTİKLER: Veritabanından gerçek verileri sayıyoruz (Count)
            ViewBag.TotalMessages = _context.UserMessages.Count();
            ViewBag.UnreadMessages = _context.UserMessages.Count(m => !m.IsRead);
            ViewBag.TotalProjects = _context.Projects.Count();
            ViewBag.TotalExperiences = _context.Experiences.Count();
            ViewBag.TotalSkills = _context.Skills.Count();
            // 3. HIZLI BAKIŞ: Son eklenen 5 projeyi listelemek için çekiyoruz
            var recentProjects = _context.Projects
                                         .OrderByDescending(p => p.Id)
                                         .Take(5)
                                         .ToList();
            // Modeli View'a gönderiyoruz
            return View(recentProjects);
        }
    }
}
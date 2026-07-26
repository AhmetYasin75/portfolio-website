using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include() metodu için gerekli
using PortfolyoWebApp.Data.Context;
using PortfolyoWebApp.Data.Entities;

namespace PortfolyoWebApp.Controllers
{
    public class ProjectManageController : BaseController
    {
        private readonly AppDbContext _context;

        public ProjectManageController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /ProjectManage
        // Include(...).ThenInclude(...) -> Projenin ProjectTechStacks listesini VE
        // her birinin bağlı olduğu TechStack'i de birlikte çekiyoruz.
        // (Yoksa item.ProjectTechStacks[i].TechStack null gelir, EF Core lazy loading yapmaz)
        public IActionResult Index()
        {
            var projects = _context.Projects
                .Include(p => p.ProjectTechStacks)
                    .ThenInclude(pts => pts.TechStack)
                .ToList();

            return View(projects);
        }

        // GET: /ProjectManage/Create
        public IActionResult Create()
        {
            // Formda checkbox olarak göstermek için TÜM teknolojileri ViewBag ile View'e taşıyoruz
            ViewBag.TechStacks = _context.TechStacks.ToList();
            return View();
        }

        // POST: /ProjectManage/Create
        // selectedTechStackIds -> checkbox'ların name="selectedTechStackIds" olarak gönderdiği id dizisi
        [HttpPost]
        public IActionResult Create(Project project, int[] selectedTechStackIds)
        {
            // Model doğrulaması (Required, MinLength vb.) geçmezse formu tekrar göster
            if (!ModelState.IsValid)
            {
                ViewBag.TechStacks = _context.TechStacks.ToList();
                return View(project);
            }

            // 1. Adım: Önce projeyi kaydediyoruz, çünkü ProjectTechStack'lerin ProjectId'ye ihtiyacı var
            _context.Projects.Add(project);
            _context.SaveChanges(); // Bu satırdan sonra project.Id dolu oluyor (DB otomatik atadı)

            // 2. Adım: İşaretlenen her TechStack için bir köprü kaydı oluşturuyoruz
            if (selectedTechStackIds != null)
            {
                foreach (var techStackId in selectedTechStackIds)
                {
                    _context.ProjectTechStacks.Add(new ProjectTechStack
                    {
                        ProjectId = project.Id,
                        TechStackId = techStackId
                    });
                }
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // GET: /ProjectManage/Edit/5
        public IActionResult Edit(int id)
        {
            var project = _context.Projects
                .Include(p => p.ProjectTechStacks)
                .FirstOrDefault(p => p.Id == id);

            if (project == null) return NotFound();

            ViewBag.TechStacks = _context.TechStacks.ToList();

            // Bu projenin şu an bağlı olduğu TechStack Id'lerini View'e taşıyoruz,
            // View'de "bu id işaretliyse checkbox checked olsun" kontrolü için kullanacağız
            ViewBag.SelectedTechStackIds = project.ProjectTechStacks.Select(pts => pts.TechStackId).ToList();

            return View(project);
        }

        // POST: /ProjectManage/Edit/5
        [HttpPost]
        public IActionResult Edit(Project project, int[] selectedTechStackIds)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TechStacks = _context.TechStacks.ToList();
                ViewBag.SelectedTechStackIds = selectedTechStackIds?.ToList() ?? new List<int>();
                return View(project);
            }

            // 1. Adım: Projenin kendi alanlarını güncelle
            _context.Projects.Update(project);

            // 2. Adım: Bu projenin ESKİ tüm bağlantılarını sil
            var eskiBaglantilar = _context.ProjectTechStacks.Where(pts => pts.ProjectId == project.Id);
            _context.ProjectTechStacks.RemoveRange(eskiBaglantilar);

            // 3. Adım: Formdan gelen YENİ işaretlenmiş bağlantıları ekle
            if (selectedTechStackIds != null)
            {
                foreach (var techStackId in selectedTechStackIds)
                {
                    _context.ProjectTechStacks.Add(new ProjectTechStack
                    {
                        ProjectId = project.Id,
                        TechStackId = techStackId
                    });
                }
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /ProjectManage/Delete/5
        public IActionResult Delete(int id)
        {
            var project = _context.Projects
                .Include(p => p.ProjectTechStacks)
                    .ThenInclude(pts => pts.TechStack)
                .FirstOrDefault(p => p.Id == id);

            if (project == null) return NotFound();
            return View(project);
        }

        // POST: /ProjectManage/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            // Önce bu projenin köprü tablo kayıtlarını silmemiz lazım,
            // yoksa Foreign Key kısıtlaması yüzünden Project silinemez (hata alırsın)
            var baglantilar = _context.ProjectTechStacks.Where(pts => pts.ProjectId == id);
            _context.ProjectTechStacks.RemoveRange(baglantilar);

            var project = _context.Projects.Find(id);
            _context.Projects.Remove(project);

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
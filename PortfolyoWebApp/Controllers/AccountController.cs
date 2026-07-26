using Microsoft.AspNetCore.Mvc;
using PortfolyoWebApp.Data.Context;

namespace PortfolyoWebApp.Controllers
{
    // AccountController -> Admin girişini (Login) yönetir.
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        // Login sayfasını görüntüler (sadece formu gösterir, henüz işlem yapmaz).
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        // Kullanıcı formu doldurup "Giriş Yap" butonuna bastığında burası çalışır.
        // [HttpPost] -> Bu action'ın sadece form gönderiminde (POST isteğinde) çalışacağını belirtir.
        [HttpPost]
        public IActionResult Login(string userName, string password)
        {
            // Admins tablosunda, girilen kullanıcı adı VE şifre birebir eşleşen bir kayıt var mı?
            var admin = _context.Admins
                .FirstOrDefault(a => a.UserName == userName && a.Password == password);

            if (admin != null)
            {
                // Eşleşme bulundu -> Session'a admin bilgisini yazıyoruz.
                // Bu, "bu tarayıcıda giriş yapılmış" demek. Session, sunucu tarafında
                // tutulan geçici bir "hafıza" gibi düşünülebilir.
                HttpContext.Session.SetInt32("AdminId", admin.Id);
                HttpContext.Session.SetString("AdminFullName", admin.FullName);

                // Başarılı giriş -> Admin dashboard'a yönlendir
                return RedirectToAction("Index", "AdminDashboard");
            }

            // Eşleşme bulunamadı -> Hata mesajıyla login sayfasına geri dön
            ViewBag.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
            return View();
        }

        // GET: /Account/Logout
        // Admin çıkış yaptığında session'ı temizler, login sayfasına yönlendirir.
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
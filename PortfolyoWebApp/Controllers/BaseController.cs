using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PortfolyoWebApp.Controllers
{
    // BaseController -> Admin paneline ait TÜM controller'ların türeyeceği ortak sınıf.
    // Amaç: Session kontrolünü her controller'a tek tek yazmak yerine
    // burada TEK SEFERDE yapmak ve hepsinin otomatik korunmasını sağlamak.
    public abstract class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Session'da "AdminId" yoksa -> giriş yapılmamış demektir.
            if (HttpContext.Session.GetInt32("AdminId") == null)
            {
                context.Result = RedirectToAction("Login", "Account");
                return; // Action hiç çalışmadan burada durur
            }

            base.OnActionExecuting(context);
        }
    }
}
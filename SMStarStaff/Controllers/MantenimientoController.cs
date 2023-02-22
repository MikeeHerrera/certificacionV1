using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class MantenimientoController : Controller
    {
        // GET: Mantenimiento
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult IndexP()
        {
            return PartialView("Index");
        }

    }
}

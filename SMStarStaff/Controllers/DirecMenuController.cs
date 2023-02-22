using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class DirecMenuController : Controller
    {
        // GET: DirecMenu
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

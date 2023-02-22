using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class UtilMenuController : Controller
    {
        // GET: UtilMenu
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

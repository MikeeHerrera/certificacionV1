using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class AlertMenuController : Controller
    {
        // GET: AlertMenu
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

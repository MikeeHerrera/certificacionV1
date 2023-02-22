using System.Web.Mvc;

namespace SMStarStaff.Controllers
{
    [SecurityAuthorize]
    public class CredenMenuController : Controller
    {
        // GET: CredenMenu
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

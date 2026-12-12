
using System.Web.Mvc;
using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "GroupLeader")]
    public class GroupLeaderController : Controller
    {
        // GET: GroupLeader
        public ActionResult Index()
        {
            ViewBag.FullName = Session["FullName"];

            return View();
        }
    }
}

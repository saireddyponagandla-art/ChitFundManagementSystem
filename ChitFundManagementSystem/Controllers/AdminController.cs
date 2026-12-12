
using System.Web.Mvc;
using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }
    }
}

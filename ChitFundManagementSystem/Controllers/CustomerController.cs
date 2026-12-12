
using System.Web.Mvc;
using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult Index()
        {
            ViewBag.FullName = Session["FullName"];

            return View();
        }
    }
}

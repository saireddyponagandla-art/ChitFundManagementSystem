
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;

namespace ChitFundManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        public async Task<ActionResult> Index()
        {
            ViewBag.TotalMembers =
                await db.Members.CountAsync();

            ViewBag.TotalChitGroups =
                await db.ChitGroups.CountAsync();

            ViewBag.TotalPayments =
                await db.Payments.CountAsync();

            ViewBag.TotalAuctions =
                await db.Auctions.CountAsync();

            ViewBag.TotalPayouts =
                await db.Payouts.CountAsync();

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}


using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class PayoutController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Payout
        public async Task<ActionResult> Index()
        {
            var payouts = await db.Payouts
                .Include(p => p.Auction)
                .Include(p => p.Auction.ChitGroup)
                .Include(p => p.Auction.Winner.Member)
                .ToListAsync();

            return View(payouts);
        }

        // GET: Payout/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payout = await db.Payouts
                .Include(p => p.Auction)
                .Include(p => p.Auction.ChitGroup)
                .Include(p => p.Auction.Winner.Member)
                .FirstOrDefaultAsync(p => p.PayoutId == id);

            if (payout == null)
                return HttpNotFound();

            return View(payout);
        }

        // GET: Payout/Create
        public ActionResult Create()
        {
            PopulateAuctions();
            return View();
        }

        // POST: Payout/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Payout payout)
        {
            if (ModelState.IsValid)
            {
                db.Payouts.Add(payout);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateAuctions(payout);
            return View(payout);
        }

        // GET: Payout/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payout = await db.Payouts.FindAsync(id);

            if (payout == null)
                return HttpNotFound();

            PopulateAuctions(payout);
            return View(payout);
        }

        // POST: Payout/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Payout payout)
        {
            if (ModelState.IsValid)
            {
                db.Entry(payout).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateAuctions(payout);
            return View(payout);
        }

        // GET: Payout/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payout = await db.Payouts
                .Include(p => p.Auction)
                .Include(p => p.Auction.ChitGroup)
                .Include(p => p.Auction.Winner.Member)
                .FirstOrDefaultAsync(p => p.PayoutId == id);

            if (payout == null)
                return HttpNotFound();

            return View(payout);
        }

        // POST: Payout/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var payout = await db.Payouts.FindAsync(id);

            if (payout == null)
                return HttpNotFound();

            db.Payouts.Remove(payout);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Auction Dropdown
        private void PopulateAuctions(Payout payout = null)
        {
            ViewBag.AuctionId = new SelectList(
                db.Auctions,
                "AuctionId",
                "AuctionId",
                payout?.AuctionId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}

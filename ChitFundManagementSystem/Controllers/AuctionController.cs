
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class AuctionController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Auction
        public async Task<ActionResult> Index()
        {
            var auctions = await db.Auctions
                .Include(a => a.ChitGroup)
                .Include(a => a.Winner.Member)
                .ToListAsync();

            return View(auctions);
        }

        // GET: Auction/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var auction = await db.Auctions
                .Include(a => a.ChitGroup)
                .Include(a => a.Winner.Member)
                .FirstOrDefaultAsync(a => a.AuctionId == id);

            if (auction == null)
                return HttpNotFound();

            return View(auction);
        }

        // GET: Auction/Create
        public ActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Auction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Auction auction)
        {
            if (ModelState.IsValid)
            {
                db.Auctions.Add(auction);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(auction);
            return View(auction);
        }

        // GET: Auction/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var auction = await db.Auctions.FindAsync(id);

            if (auction == null)
                return HttpNotFound();

            PopulateDropdowns(auction);
            return View(auction);
        }

        // POST: Auction/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Auction auction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(auction).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(auction);
            return View(auction);
        }

        // GET: Auction/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var auction = await db.Auctions
                .Include(a => a.ChitGroup)
                .Include(a => a.Winner.Member)
                .FirstOrDefaultAsync(a => a.AuctionId == id);

            if (auction == null)
                return HttpNotFound();

            return View(auction);
        }

        // POST: Auction/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var auction = await db.Auctions.FindAsync(id);

            if (auction == null)
                return HttpNotFound();

            db.Auctions.Remove(auction);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Dropdown Lists
        private void PopulateDropdowns(Auction auction = null)
        {
            ViewBag.ChitGroupId = new SelectList(
                db.ChitGroups,
                "ChitGroupId",
                "GroupName",
                auction?.ChitGroupId);

            ViewBag.WinnerGroupMemberId = new SelectList(
                db.GroupMembers.Include(g => g.Member),
                "GroupMemberId",
                "Member.FullName",
                auction?.WinnerGroupMemberId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}

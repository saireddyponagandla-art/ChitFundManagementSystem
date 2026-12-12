
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class ReceiptController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Receipt
        public async Task<ActionResult> Index()
        {
            var receipts = await db.Receipts
                .Include(r => r.Payment)
                .Include(r => r.Payment.GroupMember.Member)
                .Include(r => r.Payment.GroupMember.ChitGroup)
                .Include(r => r.Payment.Installment)
                .ToListAsync();

            return View(receipts);
        }

        // GET: Receipt/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var receipt = await db.Receipts
                .Include(r => r.Payment)
                .Include(r => r.Payment.GroupMember.Member)
                .Include(r => r.Payment.GroupMember.ChitGroup)
                .Include(r => r.Payment.Installment)
                .FirstOrDefaultAsync(r => r.ReceiptId == id);

            if (receipt == null)
                return HttpNotFound();

            return View(receipt);
        }

        // GET: Receipt/Create
        public ActionResult Create()
        {
            PopulatePayments();
            return View();
        }

        // POST: Receipt/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Receipt receipt)
        {
            if (ModelState.IsValid)
            {
                db.Receipts.Add(receipt);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulatePayments(receipt);
            return View(receipt);
        }

        // GET: Receipt/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var receipt = await db.Receipts.FindAsync(id);

            if (receipt == null)
                return HttpNotFound();

            PopulatePayments(receipt);
            return View(receipt);
        }

        // POST: Receipt/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Receipt receipt)
        {
            if (ModelState.IsValid)
            {
                db.Entry(receipt).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulatePayments(receipt);
            return View(receipt);
        }

        // GET: Receipt/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var receipt = await db.Receipts
                .Include(r => r.Payment)
                .Include(r => r.Payment.GroupMember.Member)
                .Include(r => r.Payment.GroupMember.ChitGroup)
                .Include(r => r.Payment.Installment)
                .FirstOrDefaultAsync(r => r.ReceiptId == id);

            if (receipt == null)
                return HttpNotFound();

            return View(receipt);
        }

        // POST: Receipt/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var receipt = await db.Receipts.FindAsync(id);

            if (receipt == null)
                return HttpNotFound();

            db.Receipts.Remove(receipt);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Payment Dropdown
        private void PopulatePayments(Receipt receipt = null)
        {
            ViewBag.PaymentId = new SelectList(
                db.Payments,
                "PaymentId",
                "PaymentId",
                receipt?.PaymentId);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}

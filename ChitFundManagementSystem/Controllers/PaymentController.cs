
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;


namespace ChitFundManagementSystem.Controllers
{

    [RoleAuthorize(Roles = "Admin")]
     // Keep all existing CRUD methods unchanged.
    

    public class PaymentController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Payment
        public async Task<ActionResult> Index()
        {
            var payments = await db.Payments
                .Include(p => p.GroupMember.Member)
                .Include(p => p.GroupMember.ChitGroup)
                .Include(p => p.Installment)
                .ToListAsync();

            return View(payments);
        }

        // GET: Payment/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payment = await db.Payments
                .Include(p => p.GroupMember.Member)
                .Include(p => p.GroupMember.ChitGroup)
                .Include(p => p.Installment)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return HttpNotFound();

            return View(payment);
        }

        // GET: Payment/Create
        public ActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Payment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Payment payment)
        {
            if (ModelState.IsValid)
            {
                db.Payments.Add(payment);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(payment);
            return View(payment);
        }

        // GET: Payment/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payment = await db.Payments.FindAsync(id);

            if (payment == null)
                return HttpNotFound();

            PopulateDropdowns(payment);
            return View(payment);
        }

        // POST: Payment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Payment payment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(payment).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(payment);
            return View(payment);
        }

        // GET: Payment/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var payment = await db.Payments
                .Include(p => p.GroupMember.Member)
                .Include(p => p.GroupMember.ChitGroup)
                .Include(p => p.Installment)
                .FirstOrDefaultAsync(p => p.PaymentId == id);

            if (payment == null)
                return HttpNotFound();

            return View(payment);
        }

        // POST: Payment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int PaymentId)
        {
            var payment = await db.Payments.FindAsync(PaymentId);

            if (payment == null)
                return HttpNotFound();

            db.Payments.Remove(payment);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Populate dropdowns
        private void PopulateDropdowns(Payment payment = null)
        {
            ViewBag.GroupMemberId = new SelectList(
                db.GroupMembers,
                "GroupMemberId",
                "GroupMemberId",
                payment?.GroupMemberId
            );

            ViewBag.InstallmentId = new SelectList(
                db.Installments,
                "InstallmentId",
                "InstallmentNumber",
                payment?.InstallmentId
            );
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}

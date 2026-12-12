
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{

    [RoleAuthorize(Roles = "Admin")]
    public class InstallmentController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Installment
        public async Task<ActionResult> Index()
        {
            var installments = await db.Installments
                .Include(i => i.ChitGroup)
                .ToListAsync();

            return View(installments);
        }

        // GET: Installment/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var installment = await db.Installments
                .Include(i => i.ChitGroup)
                .FirstOrDefaultAsync(i => i.InstallmentId == id);

            if (installment == null)
                return HttpNotFound();

            return View(installment);
        }

        // GET: Installment/Create
        public ActionResult Create()
        {
            PopulateChitGroups();
            return View();
        }

        // POST: Installment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Installment installment)
        {
            if (ModelState.IsValid)
            {
                db.Installments.Add(installment);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateChitGroups(installment.ChitGroupId);
            return View(installment);
        }

        // GET: Installment/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var installment = await db.Installments.FindAsync(id);

            if (installment == null)
                return HttpNotFound();

            PopulateChitGroups(installment.ChitGroupId);
            return View(installment);
        }

        // POST: Installment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Installment installment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(installment).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateChitGroups(installment.ChitGroupId);
            return View(installment);
        }

        // GET: Installment/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var installment = await db.Installments
                .Include(i => i.ChitGroup)
                .FirstOrDefaultAsync(i => i.InstallmentId == id);

            if (installment == null)
                return HttpNotFound();

            return View(installment);
        }

        // POST: Installment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int InstallmentId)
        {
            var installment = await db.Installments
                .FindAsync(InstallmentId);

            if (installment == null)
                return HttpNotFound();

            db.Installments.Remove(installment);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Populate ChitGroup dropdown
        private void PopulateChitGroups(int? selectedId = null)
        {
            ViewBag.ChitGroupId = new SelectList(
                db.ChitGroups,
                "ChitGroupId",
                "GroupName",
                selectedId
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

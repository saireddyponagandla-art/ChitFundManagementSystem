
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{

    [RoleAuthorize(Roles = "Admin")]
    public class ChitGroupController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: ChitGroup
        public async Task<ActionResult> Index()
        {
            var groups = await db.ChitGroups.ToListAsync();

            return View(groups);
        }

        // GET: ChitGroup/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            ChitGroup group = await db.ChitGroups.FindAsync(id);

            if (group == null)
                return HttpNotFound();

            return View(group);
        }

        // GET: ChitGroup/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ChitGroup/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ChitGroup group)
        {
            if (ModelState.IsValid)
            {
                db.ChitGroups.Add(group);

                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(group);
        }

        // GET: ChitGroup/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            ChitGroup group = await db.ChitGroups.FindAsync(id);

            if (group == null)
                return HttpNotFound();

            return View(group);
        }

        // POST: ChitGroup/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(ChitGroup group)
        {
            if (ModelState.IsValid)
            {
                db.Entry(group).State = EntityState.Modified;

                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(group);
        }

        // GET: ChitGroup/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            ChitGroup group = await db.ChitGroups.FindAsync(id);

            if (group == null)
                return HttpNotFound();

            return View(group);
        }

        // POST: ChitGroup/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            ChitGroup group = await db.ChitGroups.FindAsync(id);

            if (group == null)
                return HttpNotFound();

            db.ChitGroups.Remove(group);

            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}

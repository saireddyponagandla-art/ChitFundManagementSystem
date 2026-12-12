
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;


namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Member
        public async Task<ActionResult> Index()
        {
            var members = await db.Members.ToListAsync();

            return View(members);
        }

        // GET: Member/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            Member member = await db.Members.FindAsync(id);

            if (member == null)
                return HttpNotFound();

            return View(member);
        }

        // GET: Member/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Member member)
        {
            if (ModelState.IsValid)
            {
                db.Members.Add(member);

                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(member);
        }

        // GET: Member/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            Member member = await db.Members.FindAsync(id);

            if (member == null)
                return HttpNotFound();

            return View(member);
        }

        // POST: Member/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Member member)
        {
            if (ModelState.IsValid)
            {
                db.Entry(member).State =
                    EntityState.Modified;

                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return View(member);
        }

        // GET: Member/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            Member member = await db.Members.FindAsync(id);

            if (member == null)
                return HttpNotFound();

            return View(member);
        }

        // POST: Member/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            Member member = await db.Members.FindAsync(id);

            if (member == null)
                return HttpNotFound();

            db.Members.Remove(member);

            await db.SaveChangesAsync();

            return RedirectToAction("Index");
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

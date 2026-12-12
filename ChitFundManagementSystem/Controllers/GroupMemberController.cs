
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;

using ChitFundManagementSystem.Filters;


namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class GroupMemberController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: GroupMember
        public async Task<ActionResult> Index()
        {
            var groupMembers = await db.GroupMembers
                .Include(g => g.Member)
                .Include(g => g.ChitGroup)
                .ToListAsync();

            return View(groupMembers);
        }

        // GET: GroupMember/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var groupMember = await db.GroupMembers
                .Include(g => g.Member)
                .Include(g => g.ChitGroup)
                .FirstOrDefaultAsync(g => g.GroupMemberId == id);

            if (groupMember == null)
                return HttpNotFound();

            return View(groupMember);
        }

        // GET: GroupMember/Create
        public ActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: GroupMember/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(GroupMember groupMember)
        {
            if (ModelState.IsValid)
            {
                db.GroupMembers.Add(groupMember);
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(groupMember);
            return View(groupMember);
        }

        // GET: GroupMember/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var groupMember = await db.GroupMembers.FindAsync(id);

            if (groupMember == null)
                return HttpNotFound();

            PopulateDropdowns(groupMember);
            return View(groupMember);
        }

        // POST: GroupMember/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(GroupMember groupMember)
        {
            if (ModelState.IsValid)
            {
                db.Entry(groupMember).State = EntityState.Modified;
                await db.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            PopulateDropdowns(groupMember);
            return View(groupMember);
        }

        // GET: GroupMember/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(400);

            var groupMember = await db.GroupMembers
                .Include(g => g.Member)
                .Include(g => g.ChitGroup)
                .FirstOrDefaultAsync(g => g.GroupMemberId == id);

            if (groupMember == null)
                return HttpNotFound();

            return View(groupMember);
        }

        // POST: GroupMember/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int GroupMemberId)
        {
            var groupMember = await db.GroupMembers
                .FindAsync(GroupMemberId);

            if (groupMember == null)
                return HttpNotFound();

            db.GroupMembers.Remove(groupMember);
            await db.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Populate Member and ChitGroup dropdowns
        private void PopulateDropdowns(GroupMember groupMember = null)
        {
            ViewBag.MemberId = new SelectList(
                db.Members,
                "MemberId",
                "FullName",
                groupMember?.MemberId
            );

            ViewBag.ChitGroupId = new SelectList(
                db.ChitGroups,
                "ChitGroupId",
                "GroupName",
                groupMember?.ChitGroupId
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

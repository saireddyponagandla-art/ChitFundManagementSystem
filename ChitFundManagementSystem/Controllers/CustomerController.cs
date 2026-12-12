
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Filters;
using ChitFundManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Customer
        public ActionResult Index()
        {
            ViewBag.FullName = Session["FullName"];
            return View();
        }


        // GET: Customer/MyProfile
        public async Task<ActionResult> MyProfile()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .Include(u => u.Member)
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null)
                return HttpNotFound();

            if (user.Member == null)
            {
                ViewBag.Message =
                    "Your member profile is not linked to your account.";

                return View("MyProfile");
            }

            return View(user.Member);
        }
        // GET: Customer/JoinChitGroup
        public ActionResult JoinChitGroup()
        {
            return View();
        }
        // POST: Customer/JoinChitGroup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> JoinChitGroup(
            JoinChitGroupViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
                return RedirectToAction("MyProfile");

            string joinKey = model.GroupJoinKey.Trim().ToUpper();

            var group = await db.ChitGroups
                .FirstOrDefaultAsync(g =>
                    g.GroupJoinKey == joinKey);

            if (group == null)
            {
                ModelState.AddModelError("GroupJoinKey",
                    "Invalid group joining key.");

                return View(model);
            }

            if (!string.Equals(group.Status, "Active",
                StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("",
                    "This chit group is not currently active.");

                return View(model);
            }

            int memberId = user.MemberId.Value;

            bool alreadyJoined = await db.GroupMembers
                .AnyAsync(gm =>
                    gm.MemberId == memberId &&
                    gm.ChitGroupId == group.ChitGroupId);

            if (alreadyJoined)
            {
                ModelState.AddModelError("",
                    "You have already joined this chit group.");

                return View(model);
            }

            int currentMembers = await db.GroupMembers
                .CountAsync(gm =>
                    gm.ChitGroupId == group.ChitGroupId &&
                    gm.Status == "Active");

            if (currentMembers >= group.MaxMembers)
            {
                ModelState.AddModelError("",
                    "This chit group has reached its maximum capacity.");

                return View(model);
            }

            var groupMember = new GroupMember
            {
                MemberId = memberId,
                ChitGroupId = group.ChitGroupId,
                JoinedDate = DateTime.Now,
                Status = "Active"
            };

            db.GroupMembers.Add(groupMember);

            await db.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "You have successfully joined the chit group.";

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

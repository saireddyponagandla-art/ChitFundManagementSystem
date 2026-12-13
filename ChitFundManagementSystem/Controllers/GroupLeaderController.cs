
using System.Linq;
using System.Data.Entity;
using System.Web.Mvc;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Filters;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "GroupLeader")]
    public class GroupLeaderController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: GroupLeader
        public ActionResult Index()
        {
            int userId = (int)Session["UserId"];

            var user = db.ApplicationUsers
                .Include(u => u.Member)
                .FirstOrDefault(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var groupMember = db.GroupMembers
                .Include(gm => gm.ChitGroup)
                .FirstOrDefault(gm =>
                    gm.MemberId == user.MemberId.Value &&
                    gm.Status == "Active" &&
                    gm.ChitGroup.LeaderGroupMemberId ==
                        gm.GroupMemberId);

            if (groupMember == null)
            {
                ViewBag.GroupMessage =
                    "No assigned leader group was found.";

                ViewBag.FullName = user.FullName;

                return View();
            }

            ViewBag.FullName = user.FullName;
            ViewBag.GroupName = groupMember.ChitGroup.GroupName;
            ViewBag.GroupCode = groupMember.ChitGroup.GroupCode;
            ViewBag.MonthlyInstallment =
                groupMember.ChitGroup.MonthlyInstallment;
            ViewBag.TotalChitValue =
                groupMember.ChitGroup.TotalChitValue;
            ViewBag.TotalMembers = db.GroupMembers.Count(gm =>
                gm.ChitGroupId ==
                    groupMember.ChitGroupId &&
                gm.Status == "Active");

            return View();
        }


        // GET: GroupLeader/Members
        public ActionResult Members()
        {
            int userId = (int)Session["UserId"];

            var user = db.ApplicationUsers
                .FirstOrDefault(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var leaderGroup = db.GroupMembers
                .FirstOrDefault(gm =>
                    gm.MemberId == user.MemberId.Value &&
                    gm.Status == "Active" &&
                    gm.ChitGroup.LeaderGroupMemberId ==
                        gm.GroupMemberId);

            if (leaderGroup == null)
            {
                return RedirectToAction("Index");
            }

            var members = db.GroupMembers
                .Include(gm => gm.Member)
                .Where(gm =>
                    gm.ChitGroupId == leaderGroup.ChitGroupId)
                .OrderBy(gm => gm.Member.FullName)
                .ToList();

            ViewBag.GroupName = leaderGroup.ChitGroup.GroupName;

            return View(members);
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

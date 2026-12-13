
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Filters;
using ChitFundManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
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

        // GET: Customer/MyChitGroups
        public async Task<ActionResult> MyChitGroups()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
                return RedirectToAction("MyProfile");

            int memberId = user.MemberId.Value;

            var myGroups = await db.GroupMembers
                .Include(gm => gm.ChitGroup)
                .Where(gm => gm.MemberId == memberId)
                .OrderByDescending(gm => gm.JoinedDate)
                .ToListAsync();

            return View(myGroups);
        }

        // GET: Customer/MyInstallments
        public async Task<ActionResult> MyInstallments()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
                return RedirectToAction("MyProfile");

            int memberId = user.MemberId.Value;

            var groupIds = db.GroupMembers
                .Where(gm =>
                    gm.MemberId == memberId &&
                    gm.Status == "Active")
                .Select(gm => gm.ChitGroupId);

            var installments = await db.Installments
                .Where(i => groupIds.Contains(i.ChitGroupId))
                .Select(i => new MyInstallmentViewModel
                {
                    GroupCode = i.ChitGroup.GroupCode,
                    GroupName = i.ChitGroup.GroupName,
                    InstallmentNumber = i.InstallmentNumber,
                    DueDate = i.DueDate,
                    InstallmentAmount = i.InstallmentAmount,
                    Status = i.Status
                })
                .OrderBy(i => i.DueDate)
                .ToListAsync();

            return View(installments);
        }

        // GET: Customer/PaymentHistory
        public async Task<ActionResult> PaymentHistory()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
                return RedirectToAction("MyProfile");

            int memberId = user.MemberId.Value;

            var payments = await db.Payments
                .Where(p => p.GroupMember.MemberId == memberId)
                .Select(p => new PaymentHistoryViewModel
                {
                    GroupCode = p.GroupMember.ChitGroup.GroupCode,
                    GroupName = p.GroupMember.ChitGroup.GroupName,
                    InstallmentNumber = p.Installment.InstallmentNumber,
                    AmountPaid = p.AmountPaid,
                    PaymentDate = p.PaymentDate,
                    PaymentMode = p.PaymentMode,
                    TransactionReference = p.TransactionReference,
                    PaymentStatus = p.PaymentStatus
                })
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        // GET: Customer/MyReceipts
        public async Task<ActionResult> MyReceipts()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("Login", "Account");

            int userId = Convert.ToInt32(Session["UserId"]);

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u =>
                    u.ApplicationUserId == userId);

            if (user == null || user.MemberId == null)
                return RedirectToAction("MyProfile");

            int memberId = user.MemberId.Value;

            var receipts = await db.Receipts
                .Where(r =>
                    r.Payment.GroupMember.MemberId == memberId)
                .Select(r => new ReceiptViewModel
                {
                    ReceiptNumber = r.ReceiptNumber,
                    GeneratedDate = r.GeneratedDate,
                    GroupName = r.Payment.GroupMember.ChitGroup.GroupName,
                    AmountPaid = r.Payment.AmountPaid,
                    PaymentDate = r.Payment.PaymentDate,
                    PaymentMode = r.Payment.PaymentMode,
                    TransactionReference = r.Payment.TransactionReference,
                    Status = r.Status
                })
                .OrderByDescending(r => r.GeneratedDate)
                .ToListAsync();

            return View(receipts);
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}


using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Filters;
using ChitFundManagementSystem.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Security.Cryptography;

namespace ChitFundManagementSystem.Controllers
{
    [RoleAuthorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/CreateChitGroup

        // GET: Admin/CreateChitGroup
        public ActionResult CreateChitGroup()
        {
            return View(new CreateChitGroupViewModel
            {
                StartDate = DateTime.Today
            });
        }

        // POST: Admin/CreateChitGroup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateChitGroup(
            CreateChitGroupViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string groupCode = "GRP" +
                Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            string groupJoinKey =
                Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();

            var group = new ChitGroup
            {
                GroupCode = groupCode,
                GroupName = model.GroupName.Trim(),
                TotalChitValue = model.TotalChitValue,
                MonthlyInstallment = model.MonthlyInstallment,
                DurationMonths = model.DurationMonths,
                MaxMembers = model.MaxMembers,
                StartDate = model.StartDate,
                Status = "Active",
                GroupJoinKey = groupJoinKey
            };

            db.ChitGroups.Add(group);
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Chit group created successfully. Group joining key: " +
                groupJoinKey;

            return RedirectToAction("Index");
        }

        // GET: Admin/GenerateInstallments
        public async Task<ActionResult> GenerateInstallments()
        {
            var groups = await db.ChitGroups
                .OrderBy(g => g.GroupName)
                .ToListAsync();

            ViewBag.ChitGroups = new SelectList(
                groups,
                "ChitGroupId",
                "GroupName"
            );

            return View(new GenerateInstallmentsViewModel());
        }

        // POST: Admin/GenerateInstallments
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> GenerateInstallments(
            GenerateInstallmentsViewModel model)
        {
            var groups = await db.ChitGroups
                .OrderBy(g => g.GroupName)
                .ToListAsync();

            if (!ModelState.IsValid)
            {
                ViewBag.ChitGroups = new SelectList(
                    groups,
                    "ChitGroupId",
                    "GroupName",
                    model.ChitGroupId
                );

                return View(model);
            }

            var group = await db.ChitGroups
                .FirstOrDefaultAsync(g =>
                    g.ChitGroupId == model.ChitGroupId);

            if (group == null)
            {
                ModelState.AddModelError(
                    "",
                    "Selected chit group was not found."
                );

                ViewBag.ChitGroups = new SelectList(
                    groups,
                    "ChitGroupId",
                    "GroupName",
                    model.ChitGroupId
                );

                return View(model);
            }

            bool installmentsExist = await db.Installments
                .AnyAsync(i => i.ChitGroupId == group.ChitGroupId);

            if (installmentsExist)
            {
                ModelState.AddModelError(
                    "",
                    "Installments have already been generated for this group."
                );

                ViewBag.ChitGroups = new SelectList(
                    groups,
                    "ChitGroupId",
                    "GroupName",
                    model.ChitGroupId
                );

                return View(model);
            }

            for (int i = 1; i <= group.DurationMonths; i++)
            {
                var installment = new Installment
                {
                    ChitGroupId = group.ChitGroupId,
                    InstallmentNumber = i,
                    DueDate = group.StartDate.AddMonths(i - 1),
                    InstallmentAmount = group.MonthlyInstallment,
                    Status = "Pending"
                };

                db.Installments.Add(installment);
            }

            await db.SaveChangesAsync();

            TempData["SuccessMessage"] =
                group.DurationMonths +
                " monthly installments generated successfully.";

            return RedirectToAction("Index");
        }

        // GET: Admin/ManageInstallments
        public async Task<ActionResult> ManageInstallments()
        {
            var installments = await db.Installments
                .Include(i => i.ChitGroup)
                .OrderBy(i => i.ChitGroup.GroupName)
                .ThenBy(i => i.InstallmentNumber)
                .ToListAsync();

            return View(installments);
        }

        // Populate dropdown lists
        private async Task PopulateGroupLeaderLists(
            int? selectedGroupId = null,
            int? selectedLeaderId = null)
        {
            var groups = await db.ChitGroups
                .OrderBy(g => g.GroupName)
                .ToListAsync();

            ViewBag.ChitGroups = new SelectList(
                groups,
                "ChitGroupId",
                "GroupName",
                selectedGroupId
            );

            var members = await db.GroupMembers
                .Include(gm => gm.Member)
                .Include(gm => gm.ChitGroup)
                .Where(gm => gm.Status == "Active")
                .OrderBy(gm => gm.Member.FullName)
                .ToListAsync();

            var leaderOptions = members.Select(gm => new SelectListItem
            {
                Value = gm.GroupMemberId.ToString(),
                Text = gm.Member.FullName + " - " +
                       gm.ChitGroup.GroupName,
                Selected = selectedLeaderId == gm.GroupMemberId
            }).ToList();

            ViewBag.GroupLeaders = leaderOptions;
        }

        // GET: Admin/AssignGroupLeader
        public async Task<ActionResult> AssignGroupLeader()
        {
            await PopulateGroupLeaderLists();

            return View(new AssignGroupLeaderViewModel());
        }

        // POST: Admin/AssignGroupLeader
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AssignGroupLeader(
            AssignGroupLeaderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateGroupLeaderLists(
                    model.ChitGroupId,
                    model.LeaderGroupMemberId
                );

                return View(model);
            }

            var group = await db.ChitGroups
                .FirstOrDefaultAsync(g =>
                    g.ChitGroupId == model.ChitGroupId);

            if (group == null)
            {
                ModelState.AddModelError("", "Chit group not found.");

                await PopulateGroupLeaderLists(
                    model.ChitGroupId,
                    model.LeaderGroupMemberId
                );

                return View(model);
            }

            if (group.LeaderGroupMemberId != null)
            {
                ModelState.AddModelError(
                    "",
                    "A Group Leader is already assigned to this group."
                );

                await PopulateGroupLeaderLists(
                    model.ChitGroupId,
                    model.LeaderGroupMemberId
                );

                return View(model);
            }

            var leader = await db.GroupMembers
                .FirstOrDefaultAsync(gm =>
                    gm.GroupMemberId == model.LeaderGroupMemberId &&
                    gm.ChitGroupId == model.ChitGroupId &&
                    gm.Status == "Active");

            if (leader == null)
            {
                ModelState.AddModelError(
                    "",
                    "Please select an active member of the selected group."
                );

                await PopulateGroupLeaderLists(
                    model.ChitGroupId,
                    model.LeaderGroupMemberId
                );

                return View(model);
            }

            // Generate a secure random collection key
            byte[] randomBytes = new byte[24];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            string collectionKey = Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');

            // Find the login account belonging to this member
            var leaderUser = await db.ApplicationUsers
                .FirstOrDefaultAsync(u => u.MemberId == leader.MemberId);

            if (leaderUser == null)
            {
                ModelState.AddModelError(
                    "",
                    "No login account was found for the selected member.");

                await PopulateGroupLeaderLists(
                    model.ChitGroupId,
                    model.LeaderGroupMemberId);

                return View(model);
            }

            // Change the member's account role
            leaderUser.Role = "GroupLeader";

            // Assign leader and store only the hashed key
            group.LeaderGroupMemberId = leader.GroupMemberId;

            group.LeaderPaymentKeyHash =
                PasswordHelper.HashPassword(collectionKey);

            await db.SaveChangesAsync();

            TempData["GeneratedLeaderPaymentKey"] = collectionKey;

            TempData["SuccessMessage"] =
                "Group Leader assigned successfully.";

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


using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;
using ChitFundManagementSystem.Data;
using ChitFundManagementSystem.Models;
using System.Data.Entity;

namespace ChitFundManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly SchitpayDbContext db =
            new SchitpayDbContext();

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLower();

            bool emailExists = await db.ApplicationUsers
                .AnyAsync(u => u.Email.ToLower() == email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email address is already registered.");

                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName.Trim(),
                Email = email,
                PhoneNumber = model.PhoneNumber.Trim(),

                PasswordHash =
                    PasswordHelper.HashPassword(model.Password),

                Role = "Customer",
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            db.ApplicationUsers.Add(user);

            await db.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Registration successful. Please log in.";

            return RedirectToAction("Login");
        }

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLower();

            var user = await db.ApplicationUsers
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email);

            if (user == null ||
                !user.IsActive ||
                !PasswordHelper.VerifyPassword(
                    model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password.");

                return View(model);
            }

            FormsAuthentication.SetAuthCookie(
                user.Email,
                model.RememberMe);

            Session["UserId"] = user.ApplicationUserId;
            Session["FullName"] = user.FullName;
            Session["UserRole"] = user.Role;

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            if (user.Role == "GroupLeader")
            {
                return RedirectToAction("Index", "GroupLeader");
            }

            return RedirectToAction("Index", "Customer");
        }


        // GET: Account/Logout
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();

            return RedirectToAction("Login");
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

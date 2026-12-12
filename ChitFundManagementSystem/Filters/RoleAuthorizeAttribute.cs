
using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ChitFundManagementSystem.Filters
{
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(
            HttpContextBase httpContext)
        {
            if (httpContext.Session == null)
                return false;

            string userRole =
                httpContext.Session["UserRole"] as string;

            if (string.IsNullOrEmpty(userRole))
                return false;

            return userRole.Equals(
                Roles,
                StringComparison.OrdinalIgnoreCase);
        }

        protected override void HandleUnauthorizedRequest(
            AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
                new RouteValueDictionary
                {
                    { "controller", "Account" },
                    { "action", "Login" }
                });
        }
    }
}

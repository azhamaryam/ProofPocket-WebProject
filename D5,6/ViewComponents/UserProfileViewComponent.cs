
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ProofPocket.Models;
using ProofPocket.ViewModels;

namespace ProofPocket.ViewComponents
{
    public class UserProfileViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserProfileViewComponent(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool showRole = true)
        {
            var user = await _userManager.GetUserAsync(
                HttpContext.User);

            if (user == null)
            {
                return Content(string.Empty);
            }

            var model = new UserProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = HttpContext.User.IsInRole(AppRoles.Admin)
                    ? AppRoles.Admin
                    : AppRoles.User,
                ShowRole = showRole
            };

            // Store profile information in Session.
            HttpContext.Session.SetString(
                "UserFullName", model.FullName);

            HttpContext.Session.SetString(
                "UserEmail", model.Email);

            HttpContext.Session.SetString(
                "UserRole", model.Role);

            return View(model);
        }
    }
}

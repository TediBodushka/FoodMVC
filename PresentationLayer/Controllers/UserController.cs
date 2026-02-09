using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    public class UserController : Controller
    {
        private readonly IdentityContext identityContext;

        public UserController(IdentityContext identityContext)
        {
            this.identityContext = identityContext;
        }

        public IActionResult Register()
        {
            return View(new User());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var result = await identityContext.Register(user);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("", e.Description);

                return View(user);
            }

            return RedirectToAction(nameof(Login));
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var result = await identityContext.Login(username, password);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Invalid login attempt");
                return View();
            }

            return RedirectToAction("Index", "Food");
        }

        public async Task<IActionResult> Logout()
        {
            await identityContext.Logout();
            return RedirectToAction(nameof(Login));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var users = await identityContext.ReadAll();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(string id, int displayId)
        {
            var user = await identityContext.Read(id);
            if (user == null) return NotFound();

            ViewBag.DisplayId = displayId;
            return View(user);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await identityContext.Read(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            var dbUser = await identityContext.Read(user.Id);
            if (dbUser == null) return NotFound();

            dbUser.Email = user.Email;
            dbUser.Telephone = user.Telephone;

            await identityContext.Update(dbUser);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await identityContext.Read(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, User _)
        {
            await identityContext.Delete(id);
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await identityContext.Read(id);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string id, string newPassword)
        {
            await identityContext.ResetPassword(id, newPassword);
            return RedirectToAction(nameof(Index));
        }

    }
}

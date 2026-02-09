using BusinessLayer;
using DataLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Threading.Tasks;

namespace PresentationLayer.Controllers
{
    public class FoodController : Controller
    {
        private readonly FoodContext foodContext;
        private readonly IdentityContext identityContext;

        public FoodController(FoodContext foodContext, IdentityContext identityContext)
        {
            this.foodContext = foodContext;
            this.identityContext = identityContext;
        }

        public async Task<IActionResult> Index()
        {
            var foods = await foodContext.ReadAllAsync();
            return View(foods);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await foodContext.ReadAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        public async Task<IActionResult> Create()
        {
            var users = await identityContext.ReadAll();
            ViewBag.Users = new SelectList(users, "Id", "UserName");
            return View(new Food());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Food food)
        {
            if (!ModelState.IsValid)
            {
                var users = await identityContext.ReadAll();
                ViewBag.Users = new SelectList(users, "Id", "UserName");
                return View(food);
            }

            await foodContext.CreateAsync(food);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await foodContext.ReadAsync(id);
            if (item == null) return NotFound();

            var users = await identityContext.ReadAll();
            ViewBag.Users = new SelectList(users, "Id", "UserName", item.UserId);

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Food food)
        {
            if (!ModelState.IsValid)
            {
                var users = await identityContext.ReadAll();
                ViewBag.Users = new SelectList(users, "Id", "UserName", food.UserId);
                return View(food);
            }

            await foodContext.UpdateAsync(food);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await foodContext.ReadAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Food _)
        {
            await foodContext.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

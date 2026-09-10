using FoodOrdering.Data;
using FoodOrdering.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrdering.Controllers
{
    [Route("menu")]
    public class ItemsController : Controller
    {

        private readonly ApplicationDbContext _context;

        public ItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult Index(int id)
        {
            var items = _context.menuItems.Where(i => i.ShopId == id);
            return View(items.ToList());
        }

        [HttpGet("add")]
        public IActionResult Add(int id)
        {
            var model = new MenuItems
            {
                ShopId = id
            };
            return View(model);
        }

        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public IActionResult Add(MenuItems item)
        {
            if (ModelState.IsValid)
            {
                _context.menuItems.Add(item);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index), new { id = item.ShopId });
            }

            return View(item);
        }

        // GET: HomeController1/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HomeController1/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: HomeController1/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HomeController1/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

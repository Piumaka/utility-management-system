using Microsoft.AspNetCore.Mvc;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class UtilitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UtilitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Utilities
        public IActionResult Index()
        {
            return View(_context.Utilities.ToList());
        }

        // GET: Utilities/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Utilities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Utility utility)
        {
            if (ModelState.IsValid)
            {
                _context.Utilities.Add(utility);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(utility);
        }

        // GET: Utilities/Edit/5
        public IActionResult Edit(int id)
        {
            var utility = _context.Utilities.Find(id);

            if (utility == null)
            {
                return NotFound();
            }

            return View(utility);
        }

        // POST: Utilities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Utility utility)
        {
            if (id != utility.UtilityId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Utilities.Update(utility);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(utility);
        }

        // GET: Utilities/Delete/5
        public IActionResult Delete(int id)
        {
            var utility = _context.Utilities.Find(id);

            if (utility == null)
            {
                return NotFound();
            }

            _context.Utilities.Remove(utility);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
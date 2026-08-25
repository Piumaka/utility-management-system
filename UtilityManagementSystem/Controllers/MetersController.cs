using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class MetersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MetersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Meters
        public IActionResult Index()
        {
            var meters = _context.Meters
                .Include(m => m.Customer)
                .Include(m => m.Utility)
                .ToList();

            return View(meters);
        }

        // GET: Meters/Create
        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "FullName"
            );

            ViewBag.Utilities = new SelectList(
                _context.Utilities,
                "UtilityId",
                "UtilityName"
            );

            return View();
        }

        // POST: Meters/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Meter meter)
        {
            if (ModelState.IsValid)
            {
                _context.Meters.Add(meter);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "FullName",
                meter.CustomerId
            );

            ViewBag.Utilities = new SelectList(
                _context.Utilities,
                "UtilityId",
                "UtilityName",
                meter.UtilityId
            );

            return View(meter);
        }

        // GET: Meters/Edit/5
        public IActionResult Edit(int id)
        {
            var meter = _context.Meters
                .Include(m => m.Customer)
                .Include(m => m.Utility)
                .FirstOrDefault(m => m.MeterId == id);

            if (meter == null)
            {
                return NotFound();
            }

            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "FullName",
                meter.CustomerId
            );

            ViewBag.Utilities = new SelectList(
                _context.Utilities,
                "UtilityId",
                "UtilityName",
                meter.UtilityId
            );

            return View(meter);
        }

        // POST: Meters/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Meter meter)
        {
            if (id != meter.MeterId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Meters.Update(meter);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "FullName",
                meter.CustomerId
            );

            ViewBag.Utilities = new SelectList(
                _context.Utilities,
                "UtilityId",
                "UtilityName",
                meter.UtilityId
            );

            return View(meter);
        }

        // GET: Meters/Delete/5
        public IActionResult Delete(int id)
        {
            var meter = _context.Meters.Find(id);

            if (meter == null)
            {
                return NotFound();
            }

            _context.Meters.Remove(meter);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
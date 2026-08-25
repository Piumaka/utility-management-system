using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class MeterReadingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MeterReadingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MeterReadings
        public IActionResult Index()
        {
            var readings = _context.MeterReadings
                .Include(r => r.Meter)
                .ThenInclude(m => m.Customer)
                .ToList();

            return View(readings);
        }

        // GET: MeterReadings/Create
        public IActionResult Create()
        {
            ViewBag.Meters = new SelectList(
                _context.Meters,
                "MeterId",
                "MeterNumber"
            );

            return View();
        }

        // POST: MeterReadings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MeterReading reading)
        {
            if (ModelState.IsValid)
            {
                _context.MeterReadings.Add(reading);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Meters = new SelectList(
                _context.Meters,
                "MeterId",
                "MeterNumber",
                reading.MeterId
            );

            return View(reading);
        }

        // GET: MeterReadings/Edit/5
        public IActionResult Edit(int id)
        {
            var reading = _context.MeterReadings
                .Include(r => r.Meter)
                .FirstOrDefault(r => r.ReadingId == id);

            if (reading == null)
            {
                return NotFound();
            }

            ViewBag.Meters = new SelectList(
                _context.Meters,
                "MeterId",
                "MeterNumber",
                reading.MeterId
            );

            return View(reading);
        }

        // POST: MeterReadings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, MeterReading reading)
        {
            if (id != reading.ReadingId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.MeterReadings.Update(reading);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Meters = new SelectList(
                _context.Meters,
                "MeterId",
                "MeterNumber",
                reading.MeterId
            );

            return View(reading);
        }

        // GET: MeterReadings/Delete/5
        public IActionResult Delete(int id)
        {
            var reading = _context.MeterReadings.Find(id);

            if (reading == null)
            {
                return NotFound();
            }

            _context.MeterReadings.Remove(reading);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
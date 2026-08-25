using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class BillsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BillsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var bills = _context.Bills.Include(b => b.Meter).ThenInclude(m => m.Customer).ToList();
            return View(bills);
        }

        public IActionResult Create()
        {
            ViewBag.Meters = _context.Meters
             .Include(m => m.Customer)
             .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(int meterId, string billingMonth)
        {
            var totalUnits = _context.MeterReadings
                .Where(r => r.MeterId == meterId)
                .Sum(r => r.UnitsConsumed);

            var meter = _context.Meters.Include(m => m.Utility).First(m => m.MeterId == meterId);
            var tariff = _context.Tariffs.First(t => t.UtilityId == meter.UtilityId);

            var amount = _context.Database
                .SqlQuery<decimal>($"SELECT dbo.fn_CalculateBill({totalUnits}, {tariff.RatePerUnit})")
                .AsEnumerable()
                .First();

            var bill = new Bill
            {
                MeterId = meterId,
                BillingMonth = billingMonth,
                TotalUnits = totalUnits,
                Amount = amount,
                Status = "UNPAID"
            };

            _context.Bills.Add(bill);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}

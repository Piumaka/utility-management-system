using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var payments = _context.Payments
                .Include(p => p.Bill)
                .ThenInclude(b => b.Meter)
                .ThenInclude(m => m.Customer)
                .ToList();

            return View(payments);
        }

        public IActionResult Create()
        {
            ViewBag.Bills = _context.Bills
                .Where(b => b.Status == "UNPAID")
                .ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Payment payment)
        {
            _context.Payments.Add(payment);
            _context.SaveChanges(); 
            return RedirectToAction("Index");
        }
    }
}


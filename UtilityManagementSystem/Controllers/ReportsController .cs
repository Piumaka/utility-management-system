using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UtilityManagementSystem.Data;
using UtilityManagementSystem.Models;

namespace UtilityManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult UnpaidBills()
        {
            var bills = _context.UnpaidBills.ToList();
            return View(bills);
        }
        public IActionResult Defaulters()
        {
            var data = _context.Defaulters
             .FromSqlRaw("EXEC dbo.sp_GetDefaulters")
             .ToList();


            return View(data);
        }

    }
}

using ButceVeAbonelik.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Linq;

namespace ButceVeAbonelik.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        public IActionResult Index()
        {
            int userId = GetUserId();
            var categoryData = _context.Expenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => e.Category)
                .Select(g => new 
                {
                    Category = g.Key,
                    Total = g.Sum(e => e.Amount)
                })
                .ToList();

            ViewBag.Labels = categoryData.Select(c => c.Category).ToList();
            ViewBag.Totals = categoryData.Select(c => c.Total).ToList();

            return View();
        }
    }
}
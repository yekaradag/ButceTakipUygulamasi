using ButceVeAbonelik.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ButceVeAbonelik.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        public IActionResult Index()
        {
            int userId = GetUserId();
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;
            
            var monthlyExpenses = _context.Expenses
                .Where(e => e.UserId == userId && e.Date.Month == currentMonth && e.Date.Year == currentYear)
                .Sum(e => e.Amount);

            var totalSubscriptionCost = _context.Subscriptions
                .Where(s => s.UserId == userId && s.IsActive)
                .Sum(s => s.MonthlyFee);

            var today = DateTime.Now.Day;
            var upcomingSubscriptions = _context.Subscriptions
                .Where(s => s.UserId == userId && s.IsActive && s.RenewalDay >= today && s.RenewalDay <= today + 7)
                .Count();

            var recentExpenses = _context.Expenses
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Date)
                .Take(5)
                .ToList();

            ViewBag.MonthlyExpenses = monthlyExpenses;
            ViewBag.TotalSubscriptionCost = totalSubscriptionCost;
            ViewBag.UpcomingSubscriptions = upcomingSubscriptions;

            return View(recentExpenses);
        }
    }
}
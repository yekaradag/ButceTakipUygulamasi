using ButceVeAbonelik.Data;
using ButceVeAbonelik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ButceVeAbonelik.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly AppDbContext _context;

        public SubscriptionController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        public IActionResult Index()
        {
            int userId = GetUserId();
            var subscriptions = _context.Subscriptions
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.RenewalDay)
                .ToList();
            return View(subscriptions);
        }

        [HttpPost]
        public IActionResult Create(Subscription subscription)
        {
            subscription.UserId = GetUserId();
            if (ModelState.IsValid)
            {
                _context.Subscriptions.Add(subscription);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int userId = GetUserId();
            var subscription = _context.Subscriptions.FirstOrDefault(s => s.Id == id && s.UserId == userId);
            if (subscription != null)
            {
                _context.Subscriptions.Remove(subscription);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
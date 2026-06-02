using ButceVeAbonelik.Data;
using ButceVeAbonelik.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ButceVeAbonelik.Controllers
{
    [Authorize]
    public class TargetController : Controller
    {
        private readonly AppDbContext _context;

        public TargetController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

        public IActionResult Index()
        {
            int userId = GetUserId();
            var targets = _context.Targets.Where(t => t.UserId == userId).ToList();
            return View(targets);
        }

        [HttpPost]
        public IActionResult Create(Target target)
        {
            target.UserId = GetUserId();
            if (ModelState.IsValid)
            {
                _context.Targets.Add(target);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddFunds(int id, decimal amountToAdd)
        {
            int userId = GetUserId();
            var target = _context.Targets.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            
            if (target != null && amountToAdd > 0)
            {
                target.CurrentAmount += amountToAdd;
                if (target.CurrentAmount > target.TargetAmount)
                {
                    target.CurrentAmount = target.TargetAmount;
                }
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            int userId = GetUserId();
            var target = _context.Targets.FirstOrDefault(t => t.Id == id && t.UserId == userId);
            if (target != null)
            {
                _context.Targets.Remove(target);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
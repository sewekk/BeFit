using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.Session!.UserId == userId && e.Session.Start >= fourWeeksAgo)
                .GroupBy(e => new { e.ExerciseTypeId, ExerciseTypeName = e.ExerciseType!.Name })
                .Select(g => new ExerciseStatViewModel
                {
                    ExerciseTypeName = g.Key.ExerciseTypeName,
                    TimesPerformed = g.Count(),
                    TotalReps = g.Sum(e => e.NumOfSeries * e.NumOfReps),
                    AverageWeight = Math.Round(g.Average(e => (double)e.Weight), 1),
                    MaxWeight = g.Max(e => e.Weight)
                })
                .OrderBy(s => s.ExerciseTypeName)
                .ToListAsync();

            return View(stats);
        }
    }
}

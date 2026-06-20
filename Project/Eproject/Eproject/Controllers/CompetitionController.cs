using Eproject.Data;
using Eproject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eproject.Controllers
{
    public class CompetitionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompetitionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all competition winners
        public async Task<IActionResult> Winners()
        {
            var winners = await _context.Participations
                .Include(p => p.Competition)
                .Include(p => p.Student)
                .Include(p => p.Staff)
                .Where(p => p.IsWinner || p.Status == "Winner")
                .OrderByDescending(p => p.RegistrationDate)
                .ToListAsync();

            return View(winners);
        }

        // List all competitions (general view)
        public async Task<IActionResult> Index()
        {
            var competitions = await _context.Competitions
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();

            return View(competitions);
        }
    }
}

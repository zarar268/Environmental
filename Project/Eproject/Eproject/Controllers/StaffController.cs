using Eproject.Data;
using Eproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Eproject.Controllers
{
    [Authorize(Roles = "Staff")]
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var staff = await _context.Staffs.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == userId);

            if (staff == null) return NotFound();

            ViewBag.ActiveSurveys = await _context.Surveys.CountAsync(s => s.IsActive && (s.TargetRole == "All" || s.TargetRole == "Staff"));
            
            ViewBag.MySeminars = await _context.EffectiveParticipations.CountAsync(ep => ep.StaffId == staff.Id);

            return View(staff);
        }

        public async Task<IActionResult> Competitions()
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == userId);

            if (staff == null) return NotFound();

            var today = DateTime.UtcNow.Date;
            var activeCompetitions = await _context.Competitions
                .Where(c => c.IsActive && c.EndDate >= today)
                .OrderBy(c => c.EndDate)
                .ToListAsync();

            var myParticipations = await _context.Participations
                .Where(p => p.StaffId == staff.Id)
                .ToDictionaryAsync(p => p.CompetitionId, p => p.Status);

            ViewBag.MyParticipations = myParticipations;

            return View(activeCompetitions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Participate(int competitionId)
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == userId);

            if (staff != null)
            {
                var existing = await _context.Participations.FirstOrDefaultAsync(p => p.StaffId == staff.Id && p.CompetitionId == competitionId);
                
                if (existing == null)
                {
                    var participation = new Participation
                    {
                        StaffId = staff.Id,
                        CompetitionId = competitionId,
                        Status = "Registered",
                        RegistrationDate = DateTime.UtcNow
                    };
                    
                    _context.Participations.Add(participation);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Successfully registered for the competition!";
                }
                else
                {
                    TempData["Info"] = "You have already registered for this competition.";
                }
            }

            return RedirectToAction(nameof(Competitions));
        }
    }
}

using Eproject.Data;
using Eproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Eproject.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdClaim)) return RedirectToAction("Login", "Account");

            var userId = int.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            
            if (student == null) return NotFound();

            // Active Surveys count
            ViewBag.ActiveSurveys = await _context.Surveys.CountAsync(s => s.IsActive && (s.TargetRole == "All" || s.TargetRole == "Student"));
            
            // Completed Surveys count
            ViewBag.CompletedSurveys = await _context.Responses
                .Where(r => r.UserId == userId)
                .Select(r => r.SurveyId)
                .Distinct()
                .CountAsync();

            // Get IDs of competitions the student has already joined
            var joinedCompetitionIds = await _context.Participations
                .Where(p => p.StudentId == student.Id)
                .Select(p => p.CompetitionId)
                .ToListAsync();

            // Active Competitions count (Only ones the student has NOT joined)
            var today = DateTime.UtcNow.Date;
            ViewBag.ActiveCompetitions = await _context.Competitions
                .CountAsync(c => c.IsActive && c.EndDate >= today && !joinedCompetitionIds.Contains(c.Id));

            // My Participations count
            ViewBag.MyParticipationsCount = joinedCompetitionIds.Count;

            return View(student);
        }

        public async Task<IActionResult> Competitions()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdClaim)) return RedirectToAction("Login", "Account");

            var userId = int.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return NotFound();

            // Get IDs of competitions the student has already joined
            var joinedCompetitionIds = await _context.Participations
                .Where(p => p.StudentId == student.Id)
                .Select(p => p.CompetitionId)
                .ToListAsync();

            // Get all active competitions that the student has NOT joined yet
            var today = DateTime.UtcNow.Date;
            var newCompetitions = await _context.Competitions
                .Where(c => c.IsActive && c.EndDate >= today && !joinedCompetitionIds.Contains(c.Id))
                .OrderBy(c => c.EndDate)
                .ToListAsync();

            return View(newCompetitions);
        }

        public async Task<IActionResult> MyParticipations()
        {
            var userIdClaim = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdClaim)) return RedirectToAction("Login", "Account");

            var userId = int.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null) return NotFound();

            // Get all competitions the student has participated in
            var myParticipations = await _context.Participations
                .Where(p => p.StudentId == student.Id)
                .Include(p => p.Competition)
                .OrderByDescending(p => p.RegistrationDate)
                .ToListAsync();

            return View(myParticipations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Participate(int competitionId)
        {
            try
            {
                var userIdClaim = User.FindFirstValue("UserId");
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    TempData["Error"] = "User session expired. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                var userId = int.Parse(userIdClaim);
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);

                if (student == null)
                {
                    TempData["Error"] = "Student profile not found. Please contact support.";
                    return RedirectToAction(nameof(Index));
                }

                var existing = await _context.Participations.FirstOrDefaultAsync(p => p.StudentId == student.Id && p.CompetitionId == competitionId);
                
                if (existing == null)
                {
                    var participation = new Participation
                    {
                        StudentId = student.Id,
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
            catch (Exception ex)
            {
                TempData["Error"] = "Database Error: " + ex.Message;
            }

            return RedirectToAction(nameof(Competitions));
        }
    }
}

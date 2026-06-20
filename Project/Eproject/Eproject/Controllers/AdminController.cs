using Eproject.Data;
using Eproject.Models;
using Eproject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Eproject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- DASHBOARD ---
        public async Task<IActionResult> Index()
        {
            ViewBag.PendingUsers = await _context.Users.CountAsync(u => !u.IsApproved);
            ViewBag.TotalSurveys = await _context.Surveys.CountAsync();
            ViewBag.TotalCompetitions = await _context.Competitions.CountAsync();
            ViewBag.OpenTickets = await _context.Supports.CountAsync(s => s.Status == "Open");
            
            // Reverting to what the Index view expects (a list of competitions)
            var competitions = await _context.Competitions.OrderByDescending(c => c.StartDate).ToListAsync();
            return View(competitions);
        }

        public async Task<IActionResult> Dashboard() => await Index();

        // --- USERS MANAGEMENT ---
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                user.IsApproved = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "User approved successfully.";
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                TempData["Success"] = "User deleted successfully.";
            }
            return RedirectToAction(nameof(Users));
        }

        // --- SURVEYS MANAGEMENT ---
        public async Task<IActionResult> Surveys()
        {
            var surveys = await _context.Surveys.Include(s => s.Staff).ThenInclude(st => st.User).ToListAsync();
            return View(surveys);
        }

        [HttpGet]
        public IActionResult CreateSurvey()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSurvey(CreateSurveyViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Assign to the admin as the creator, or we need a StaffId. 
                // Admin is technically a user, we might need a Staff record for Admin or just allow Survey to link to User.
                // Our schema says Survey links to StaffId. So let's find the first staff or handle it carefully.
                var adminUserId = int.Parse(User.FindFirstValue("UserId")!);
                var adminStaff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == adminUserId);
                
                if (adminStaff == null)
                {
                    // Create a dummy staff profile for admin if it doesn't exist so they can create surveys
                    adminStaff = new Staff { UserId = adminUserId, FirstName = "Admin", LastName = "User", Department = "Administration" };
                    _context.Staffs.Add(adminStaff);
                    await _context.SaveChangesAsync();
                }

                var survey = new Survey
                {
                    Title = model.Title,
                    Description = model.Description,
                    TargetRole = model.TargetRole,
                    StaffId = adminStaff.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.Surveys.Add(survey);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Survey created successfully.";
                return RedirectToAction(nameof(Surveys));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSurvey(int id)
        {
            var survey = await _context.Surveys.FindAsync(id);
            if (survey != null)
            {
                _context.Surveys.Remove(survey);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Survey deleted successfully.";
            }
            return RedirectToAction(nameof(Surveys));
        }

        // --- COMPETITIONS MANAGEMENT ---
        public async Task<IActionResult> Competitions()
        {
            var comps = await _context.Competitions.Include(c => c.Staff).ThenInclude(st => st.User).ToListAsync();
            return View(comps);
        }

        [HttpGet]
        public IActionResult CreateCompetition()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompetition(CreateCompetitionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var adminUserId = int.Parse(User.FindFirstValue("UserId")!);
                var adminStaff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == adminUserId);
                
                if (adminStaff == null)
                {
                    adminStaff = new Staff { UserId = adminUserId, FirstName = "Admin", LastName = "User", Department = "Administration" };
                    _context.Staffs.Add(adminStaff);
                    await _context.SaveChangesAsync();
                }

                var comp = new Competition
                {
                    Title = model.Title,
                    Description = model.Description,
                    StartDate = model.StartDate.Date,
                    // Store end of day so competition stays active the entire end date
                    EndDate = model.EndDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59),
                    StaffId = adminStaff.Id,
                    IsActive = true
                };

                _context.Competitions.Add(comp);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Competition created successfully.";
                return RedirectToAction(nameof(Competitions));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCompetition(int id)
        {
            var comp = await _context.Competitions.FindAsync(id);
            if (comp != null)
            {
                _context.Competitions.Remove(comp);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Competition deleted successfully.";
            }
            return RedirectToAction(nameof(Competitions));
        }

        public async Task<IActionResult> ManageParticipants(int id)
        {
            var comp = await _context.Competitions
                .Include(c => c.Participations)
                .ThenInclude(p => p.Student)
                .ThenInclude(s => s!.User)
                .Include(c => c.Participations)
                .ThenInclude(p => p.Staff)
                .ThenInclude(s => s!.User)
                .FirstOrDefaultAsync(c => c.Id == id);
                
            if (comp == null) return NotFound();
            
            return View(comp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetWinner(int participationId, int competitionId)
        {
            var participation = await _context.Participations.FindAsync(participationId);
            if (participation != null)
            {
                participation.Status = "Winner";
                participation.IsWinner = true;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Winner selected successfully.";
            }
            return RedirectToAction(nameof(ManageParticipants), new { id = competitionId });
        }

        // --- FAQs MANAGEMENT ---
        public async Task<IActionResult> FAQs()
        {
            return View(await _context.FAQs.ToListAsync());
        }

        [HttpGet]
        public IActionResult CreateFAQ()
        {
            return View(new FAQ());
        }

        [HttpPost]
        public async Task<IActionResult> CreateFAQ(FAQ model)
        {
            if (ModelState.IsValid)
            {
                _context.FAQs.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "FAQ added successfully.";
                return RedirectToAction(nameof(FAQs));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditFAQ(int id)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq == null) return NotFound();
            return View(faq);
        }

        [HttpPost]
        public async Task<IActionResult> EditFAQ(FAQ model)
        {
            if (ModelState.IsValid)
            {
                _context.FAQs.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "FAQ updated successfully.";
                return RedirectToAction(nameof(FAQs));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFAQ(int id)
        {
            var faq = await _context.FAQs.FindAsync(id);
            if (faq != null)
            {
                _context.FAQs.Remove(faq);
                await _context.SaveChangesAsync();
                TempData["Success"] = "FAQ deleted successfully.";
            }
            return RedirectToAction(nameof(FAQs));
        }

        // --- SUPPORT MANAGEMENT ---
        public async Task<IActionResult> SupportTickets()
        {
            var tickets = await _context.Supports.Include(s => s.User).OrderByDescending(s => s.CreatedAt).ToListAsync();
            return View(tickets);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveSupport(int id)
        {
            var ticket = await _context.Supports.FindAsync(id);
            if (ticket != null)
            {
                ticket.Status = "Resolved";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ticket resolved successfully.";
            }
            return RedirectToAction(nameof(SupportTickets));
        }

        // --- MANAGE SUPPORT INFO ---
        [HttpGet]
        public async Task<IActionResult> ManageSupportInfo()
        {
            var info = await _context.SupportInfos.FirstOrDefaultAsync();
            if (info == null)
            {
                info = new SupportInfo();
                _context.SupportInfos.Add(info);
                await _context.SaveChangesAsync();
            }
            return View(info);
        }

        public async Task<IActionResult> StudentDetails(int id)
        {
            var student = await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == id);
                
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> ManageSupportInfo(SupportInfo model)
        {
            if (ModelState.IsValid)
            {
                _context.SupportInfos.Update(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Support Information updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}

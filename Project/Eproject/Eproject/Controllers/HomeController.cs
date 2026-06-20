using Eproject.Data;
using Eproject.Models;
using Eproject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace Eproject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel();

            // Fetch latest 3 active surveys
            model.LatestSurveys = await _context.Surveys
                .Where(s => s.IsActive)
                .OrderByDescending(s => s.CreatedAt)
                .Take(3)
                .ToListAsync();

            // Fetch next 3 active competitions
            var today = DateTime.UtcNow.Date;
            model.ActiveCompetitions = await _context.Competitions
                .Where(c => c.IsActive && c.EndDate >= today)
                .OrderBy(c => c.EndDate)
                .Take(3)
                .ToListAsync();

            // Fetch latest 3 winners
            model.RecentWinners = await _context.Participations
                .Include(p => p.Competition)
                .Include(p => p.Student)
                .Include(p => p.Staff)
                .Where(p => p.IsWinner || p.Status == "Winner")
                .OrderByDescending(p => p.RegistrationDate)
                .Take(3)
                .ToListAsync();

            // Fetch latest 4 survey respondents
            model.RecentRespondents = await _context.Responses
                .Include(r => r.User)
                .OrderByDescending(r => r.SubmittedAt)
                .Select(r => r.User)
                .Distinct()
                .Take(4)
                .ToListAsync();

            // Statistics
            model.TotalSurveys = await _context.Surveys.CountAsync();
            
            var surveyResponses = await _context.Responses.CountAsync();
            var competitionJoins = await _context.Participations.CountAsync();
            model.TotalParticipations = surveyResponses + competitionJoins;



            return View(model);
        }

        public IActionResult Cookies()
        {
            return View();
        }

        public IActionResult Gallery()
        {
            return View();
        }

        public IActionResult GalleryDetails(string imageName)
        {
            if (string.IsNullOrEmpty(imageName)) return RedirectToAction("Gallery");
            
            ViewBag.ImageName = imageName;
            return View();
        }


        public IActionResult Accessibility()
        {
            return View();
        }

        public async Task<IActionResult> FAQ()
        {
            var faqs = await _context.FAQs.Where(f => f.IsActive).ToListAsync();

            // Seed default FAQs if the table is empty
            if (!faqs.Any())
            {
                faqs = new List<FAQ>
                {
                    new FAQ { Question = "How to register?", Answer = "Click on the Register button at the top, fill out your details, select your role (Student or Staff), and submit. You will need to wait for an Admin to approve your account before you can log in.", Category = "Account" },
                    new FAQ { Question = "How to participate in a survey or competition?", Answer = "Once logged in, navigate to your Student or Staff dashboard. You will see a list of available surveys and active competitions. Click 'Take Survey' or 'Participate Now' to join.", Category = "Participation" },
                    new FAQ { Question = "I am seeing Survey errors, what should I do?", Answer = "If you encounter errors while taking a survey, ensure you have filled out all required fields. If the issue persists, please submit a Support Ticket from your dashboard.", Category = "Technical" },
                    new FAQ { Question = "I am having Login issues.", Answer = "Ensure you are using the correct username and password. Remember that new accounts require Admin approval before they can be accessed. Contact support if your account remains unapproved for more than 48 hours.", Category = "Account" }
                };

                _context.FAQs.AddRange(faqs);
                await _context.SaveChangesAsync();
            }

            return View(faqs);
        }

        public async Task<IActionResult> Support()
        {
            var supportInfo = await _context.SupportInfos.FirstOrDefaultAsync();

            if (supportInfo == null)
            {
                supportInfo = new SupportInfo();
                _context.SupportInfos.Add(supportInfo);
                await _context.SaveChangesAsync();
            }

            return View(supportInfo);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Analytics()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult HowItWorks()
        {
            return View();
        }
        
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Contact(Support model)
        {
            ModelState.Remove("User");
            ModelState.Remove("UserId");
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue("UserId")!);
                model.UserId = userId;
                model.Status = "Open";
                model.CreatedAt = DateTime.UtcNow;
                _context.Supports.Add(model);
                await _context.SaveChangesAsync();
                
                // Keep it on the same page with a success flag
                TempData["ContactSuccess"] = "true";
                return RedirectToAction(nameof(Contact));
            }
            return View(model);
        }

        [HttpGet]
        [Authorize]
        public IActionResult SubmitTicket()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SubmitTicket(Support model)
        {
            ModelState.Remove("User");
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue("UserId")!);
                model.UserId = userId;
                model.Status = "Open";
                model.CreatedAt = DateTime.UtcNow;
                _context.Supports.Add(model);
                await _context.SaveChangesAsync();
                TempData["TicketSuccess"] = "Your support ticket has been submitted! We will get back to you soon.";
                return RedirectToAction(nameof(Support));
            }
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}






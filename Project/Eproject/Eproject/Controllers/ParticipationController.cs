using Eproject.Data;
using Eproject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Eproject.Controllers
{
    [Authorize(Roles = "Staff")]
    public class ParticipationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParticipationController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);
            var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == userId);

            if (staff == null) return NotFound();

            var participations = await _context.EffectiveParticipations
                .Where(ep => ep.StaffId == staff.Id)
                .OrderByDescending(ep => ep.Date)
                .ToListAsync();

            return View(participations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EffectiveParticipation model)
        {
            ModelState.Remove("StaffId");
            ModelState.Remove("Staff");

            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.FindFirstValue("UserId")!);
                var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.UserId == userId);

                if (staff != null)
                {
                    model.StaffId = staff.Id;
                    _context.EffectiveParticipations.Add(model);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Effective participation logged successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(model);
        }
    }
}

using Eproject.Data;
using Eproject.Models;
using Eproject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Eproject.Controllers
{
    [Authorize]
    public class SurveyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SurveyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- USER ACTIONS ---

        // List available surveys for the logged-in user
        public async Task<IActionResult> Index()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userId = int.Parse(User.FindFirstValue("UserId")!);

            // Get surveys targeted for "All" or the user's specific role
            var activeSurveys = await _context.Surveys
                .Where(s => s.IsActive && (s.TargetRole == "All" || s.TargetRole == userRole))
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            // Find which ones the user has already taken
            var takenSurveyIds = await _context.Responses
                .Where(r => r.UserId == userId)
                .Select(r => r.SurveyId)
                .Distinct()
                .ToListAsync();

            ViewBag.TakenSurveyIds = takenSurveyIds;

            return View(activeSurveys);
        }

        [HttpGet]
        public async Task<IActionResult> Take(int id)
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);

            // Check if already taken
            var hasTaken = await _context.Responses.AnyAsync(r => r.SurveyId == id && r.UserId == userId);
            if (hasTaken)
            {
                TempData["Error"] = "You have already completed this survey.";
                return RedirectToAction(nameof(Index));
            }

            var survey = await _context.Surveys.FindAsync(id);
            if (survey == null || !survey.IsActive) return NotFound();

            var questions = await _context.Questions
                .Include(q => q.Options)
                .Where(q => q.SurveyId == id)
                .ToListAsync();

            var model = new TakeSurveyViewModel
            {
                Survey = survey,
                Questions = questions
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(int id, IFormCollection form)
        {
            var userId = int.Parse(User.FindFirstValue("UserId")!);

            var hasTaken = await _context.Responses.AnyAsync(r => r.SurveyId == id && r.UserId == userId);
            if (hasTaken)
            {
                return RedirectToAction(nameof(Completed));
            }

            var questions = await _context.Questions.Where(q => q.SurveyId == id).ToListAsync();

            if (!questions.Any())
            {
                TempData["Error"] = "This survey has no questions and cannot be submitted.";
                return RedirectToAction(nameof(Index));
            }

            var responses = new List<Response>();

            foreach (var q in questions)
            {
                var inputName = $"question_{q.Id}";
                var answerValue = form[inputName].ToString();

                if (!string.IsNullOrEmpty(answerValue))
                {
                    var response = new Response
                    {
                        SurveyId = id,
                        QuestionId = q.Id,
                        UserId = userId,
                        SubmittedAt = DateTime.UtcNow
                    };

                    if (q.Type == "MultipleChoice" || q.Type == "Both")
                    {
                        if (int.TryParse(answerValue, out int optionId))
                        {
                            response.SelectedOptionId = optionId;
                        }
                    }

                    if (q.Type == "Text")
                    {
                        response.TextAnswer = answerValue;
                    }

                    responses.Add(response);

                    // For 'Both' type, also save the text answer as a separate response
                    if (q.Type == "Both")
                    {
                        var textInputName = $"question_{q.Id}_text";
                        var textValue = form[textInputName].ToString();
                        if (!string.IsNullOrEmpty(textValue))
                        {
                            var textResponse = new Response
                            {
                                SurveyId = id,
                                QuestionId = q.Id,
                                UserId = userId,
                                TextAnswer = textValue,
                                SubmittedAt = DateTime.UtcNow
                            };
                            responses.Add(textResponse);
                        }
                    }
                }
            }

            if (!responses.Any())
            {
                TempData["Error"] = "Please answer at least one question before submitting.";
                return RedirectToAction(nameof(Take), new { id });
            }

            _context.Responses.AddRange(responses);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Completed));
        }

        public IActionResult Completed()
        {
            return View();
        }

        // --- ADMIN / STAFF ACTIONS ---

        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> ManageQuestions(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();

            ViewBag.SurveyId = id;
            ViewBag.SurveyTitle = survey.Title;

            return View(survey.Questions);
        }

        // Display all survey members (respondents)
        public async Task<IActionResult> Members()
        {
            var members = await _context.Responses
                .Include(r => r.User)
                .Select(r => r.User)
                .Distinct()
                .ToListAsync();

            return View(members);
        }

        [Authorize(Roles = "Admin,Staff")]
        [HttpPost]
        public async Task<IActionResult> AddQuestion(AddQuestionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var question = new Question
                {
                    SurveyId = model.SurveyId,
                    Text = model.Text,
                    Type = model.Type
                };

                _context.Questions.Add(question);
                await _context.SaveChangesAsync(); // Save to get the question ID

                // If Multiple Choice, parse options string
                if (model.Type == "MultipleChoice" && !string.IsNullOrWhiteSpace(model.OptionsString))
                {
                    var optionsList = model.OptionsString.Split(',')
                        .Select(o => o.Trim())
                        .Where(o => !string.IsNullOrEmpty(o));

                    foreach (var optText in optionsList)
                    {
                        _context.Options.Add(new Option
                        {
                            QuestionId = question.Id,
                            Text = optText
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                // Also save options for 'Both' type
                if (model.Type == "Both" && !string.IsNullOrWhiteSpace(model.OptionsString))
                {
                    var optionsList = model.OptionsString.Split(',')
                        .Select(o => o.Trim())
                        .Where(o => !string.IsNullOrEmpty(o));

                    foreach (var optText in optionsList)
                    {
                        _context.Options.Add(new Option
                        {
                            QuestionId = question.Id,
                            Text = optText
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Question added successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to add question. Please fill all required fields.";
            }

            return RedirectToAction(nameof(ManageQuestions), new { id = model.SurveyId });
        }
    }
}

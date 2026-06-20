using Eproject.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Eproject.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Update existing users' passwords if null
            var studentsToUpdate = context.Students.Where(s => s.Password == null).ToList();
            foreach (var s in studentsToUpdate)
            {
                s.Password = "Student123";
            }
            if (studentsToUpdate.Any()) context.SaveChanges();

            var staffToUpdate = context.Staffs.Where(s => s.Password == null).ToList();
            foreach (var s in staffToUpdate)
            {
                s.Password = "Staff123";
            }
            if (staffToUpdate.Any()) context.SaveChanges();

            // 1. Seed Staff Users
            if (!context.Users.Any(u => u.Role == "Staff"))
            {
                var staffUsers = new List<User>
                {
                    new User { Username = "staff1", Email = "staff1@eproject.com", PasswordHash = HashPassword("Staff123"), Role = "Staff", IsApproved = true },
                    new User { Username = "staff2", Email = "staff2@eproject.com", PasswordHash = HashPassword("Staff123"), Role = "Staff", IsApproved = true }
                };
                context.Users.AddRange(staffUsers);
                context.SaveChanges();

                var staffInfos = new List<Staff>
                {
                    new Staff { UserId = staffUsers[0].Id, FirstName = "Ahmad", LastName = "Khan", Department = "IT", DateJoining = DateTime.Now.AddYears(-2), Password = "Staff123" },
                    new Staff { UserId = staffUsers[1].Id, FirstName = "Sana", LastName = "Ali", Department = "Management", DateJoining = DateTime.Now.AddYears(-1), Password = "Staff123" }
                };
                context.Staffs.AddRange(staffInfos);
                context.SaveChanges();
            }

            // 2. Seed Student Users
            if (!context.Users.Any(u => u.Role == "Student"))
            {
                var studentUsers = new List<User>();
                for (int i = 1; i <= 6; i++)
                {
                    studentUsers.Add(new User { Username = $"student{i}", Email = $"student{i}@eproject.com", PasswordHash = HashPassword("Student123"), Role = "Student", IsApproved = true });
                }
                context.Users.AddRange(studentUsers);
                context.SaveChanges();

                var studentInfos = new List<Student>();
                string[] firstNames = { "Ali", "Zain", "Hamza", "Sara", "Dua", "Bilal" };
                for (int i = 0; i < 6; i++)
                {
                    studentInfos.Add(new Student 
                    { 
                        UserId = studentUsers[i].Id, 
                        FirstName = firstNames[i], 
                        LastName = "Awan", 
                        RollNumber = $"STU-00{i+1}", 
                        Class = "ADSE", 
                        Section = "A",
                        EnrollmentDate = DateTime.UtcNow.AddMonths(-1),
                        Password = "Student123"
                    });
                }
                context.Students.AddRange(studentInfos);
                context.SaveChanges();
            }

            // 3. Seed Competitions
            if (!context.Competitions.Any())
            {
                var staff = context.Staffs.FirstOrDefault();
                if (staff != null)
                {
                    var competitions = new List<Competition>
                    {
                        new Competition { Title = "Code Sprint 2026", Description = "Fast-paced coding challenge.", StartDate = DateTime.Now.AddDays(-5), EndDate = DateTime.Now.AddDays(10), StaffId = staff.Id, IsActive = true },
                        new Competition { Title = "UI/UX Design Master", Description = "Create a modern dashboard design.", StartDate = DateTime.Now.AddDays(-2), EndDate = DateTime.Now.AddDays(15), StaffId = staff.Id, IsActive = true },
                        new Competition { Title = "Tech Quiz Battle", Description = "General IT knowledge quiz.", StartDate = DateTime.Now.AddDays(1), EndDate = DateTime.Now.AddDays(5), StaffId = staff.Id, IsActive = true }
                    };
                    context.Competitions.AddRange(competitions);
                    context.SaveChanges();
                }
            }

            // 4. Seed Participations and Winners (5 Winners)
            if (!context.Participations.Any())
            {
                var competitions = context.Competitions.ToList();
                var students = context.Students.ToList();
                var participations = new List<Participation>();

                if (competitions.Any() && students.Count >= 5)
                {
                    // Add some participations
                    for (int i = 0; i < 5; i++)
                    {
                        participations.Add(new Participation 
                        { 
                            CompetitionId = competitions[0].Id, 
                            StudentId = students[i].Id, 
                            Status = "Submitted", 
                            IsWinner = true 
                        });
                    }
                }
                
                // Add staff participation to one competition if allowed
                var staff = context.Staffs.FirstOrDefault();
                if (staff != null && competitions.Count >= 2)
                {
                    participations.Add(new Participation 
                    { 
                        CompetitionId = competitions[1].Id, 
                        StaffId = staff.Id, 
                        Status = "Submitted", 
                        IsWinner = false 
                    });
                }

                if (participations.Any())
                {
                    context.Participations.AddRange(participations);
                    context.SaveChanges();
                }
            }

            // 5. Seed FAQs
            if (!context.FAQs.Any())
            {
                context.FAQs.AddRange(new List<FAQ>
                {
                    new FAQ { Question = "How to join a competition?", Answer = "Go to the Competitions tab and click Participate.", Category = "Competition" },
                    new FAQ { Question = "What is the passing criteria for surveys?", Answer = "Surveys are for feedback, no passing marks required.", Category = "Survey" },
                    new FAQ { Question = "How to reset my password?", Answer = "Contact the admin via the Support ticket system.", Category = "Account" }
                });
                context.SaveChanges();
            }

            // 6. Seed Surveys
            if (!context.Surveys.Any())
            {
                var staff = context.Staffs.FirstOrDefault();
                if (staff != null)
                {
                    var survey = new Survey 
                    { 
                        Title = "Campus Facilities Feedback", 
                        Description = "Please rate our lab and library facilities.", 
                        StaffId = staff.Id, 
                        TargetRole = "All", 
                        IsActive = true 
                    };
                    context.Surveys.Add(survey);
                    context.SaveChanges();

                    var questions = new List<Question>
                    {
                        new Question { SurveyId = survey.Id, Text = "How satisfied are you with the Lab PCs?", Type = "MCQ" },
                        new Question { SurveyId = survey.Id, Text = "Any suggestions for the Library?", Type = "Text" }
                    };
                    context.Questions.AddRange(questions);
                    context.SaveChanges();

                    context.Options.Add(new Option { QuestionId = questions[0].Id, Text = "Very Satisfied" });
                    context.Options.Add(new Option { QuestionId = questions[0].Id, Text = "Satisfied" });
                    context.Options.Add(new Option { QuestionId = questions[0].Id, Text = "Not Satisfied" });
                    context.SaveChanges();
                }
            }

            // 7. Seed Support Tickets
            if (!context.Supports.Any())
            {
                var user = context.Users.FirstOrDefault(u => u.Role == "Student");
                if (user != null)
                {
                    context.Supports.Add(new Support 
                    { 
                        UserId = user.Id, 
                        Subject = "Login Issue", 
                        Message = "I cannot log in to my student portal.", 
                        Status = "Open" 
                    });
                    context.SaveChanges();
                }
            }
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}

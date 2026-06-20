using System.ComponentModel.DataAnnotations;
using Eproject.Models;

namespace Eproject.ViewModels
{
    public class AddQuestionViewModel
    {
        public int SurveyId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Question Type")]
        public string Type { get; set; } = "Text"; // Text or MultipleChoice

        // Comma separated options if MultipleChoice
        [Display(Name = "Options (comma separated)")]
        public string? OptionsString { get; set; }
    }

    public class TakeSurveyViewModel
    {
        public Survey Survey { get; set; } = null!;
        public List<Question> Questions { get; set; } = new List<Question>();
    }
}

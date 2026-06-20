using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class Response
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SurveyId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public int UserId { get; set; }

        public int? SelectedOptionId { get; set; }

        public string? TextAnswer { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("SurveyId")]
        public Survey Survey { get; set; } = null!;

        [ForeignKey("QuestionId")]
        public Question Question { get; set; } = null!;

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [ForeignKey("SelectedOptionId")]
        public Option? SelectedOption { get; set; }
    }
}

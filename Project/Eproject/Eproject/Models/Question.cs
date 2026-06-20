using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SurveyId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = "Text"; // Text, MultipleChoice

        // Navigation Properties
        [ForeignKey("SurveyId")]
        public Survey Survey { get; set; } = null!;

        public ICollection<Option> Options { get; set; } = new List<Option>();
        public ICollection<Response> Responses { get; set; } = new List<Response>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class Option
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        // Navigation Property
        [ForeignKey("QuestionId")]
        public Question Question { get; set; } = null!;
    }
}

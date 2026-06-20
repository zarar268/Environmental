using System.ComponentModel.DataAnnotations;

namespace Eproject.Models
{
    public class FAQ
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        [StringLength(50)]
        public string Category { get; set; } = "General";

        public bool IsActive { get; set; } = true;
    }
}

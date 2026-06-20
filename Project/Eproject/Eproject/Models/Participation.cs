using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class Participation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CompetitionId { get; set; }

        public int? StudentId { get; set; }

        public int? StaffId { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string Status { get; set; } = "Registered"; // Registered, Submitted, Graded

        public bool IsWinner { get; set; } = false;

        // Navigation Properties
        [ForeignKey("CompetitionId")]
        public Competition Competition { get; set; } = null!;

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        [ForeignKey("StaffId")]
        public Staff? Staff { get; set; }
    }
}

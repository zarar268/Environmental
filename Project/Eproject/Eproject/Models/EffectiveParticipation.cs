using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class EffectiveParticipation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StaffId { get; set; }

        [Required]
        [Display(Name = "Seminar Details")]
        public string SeminarDetails { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(1, 10000)]
        [Display(Name = "Participants Count")]
        public int ParticipantsCount { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        // Navigation Property
        [ForeignKey("StaffId")]
        public Staff Staff { get; set; } = null!;
    }
}

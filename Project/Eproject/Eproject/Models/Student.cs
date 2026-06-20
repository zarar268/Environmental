using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [StringLength(30)]
        public string? RollNumber { get; set; }
        
        [StringLength(50)]
        public string? Class { get; set; }
        
        [StringLength(50)]  
        public string? Specialization { get; set; }
        
        [StringLength(20)]
        public string? Section { get; set; }

        public DateTime? AdmissionDate { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? Password { get; set; }

        // Navigation Property
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        public ICollection<Participation> Participations { get; set; } = new List<Participation>();
    }
}

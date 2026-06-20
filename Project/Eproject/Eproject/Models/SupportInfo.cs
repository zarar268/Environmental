using System.ComponentModel.DataAnnotations;

namespace Eproject.Models
{
    public class SupportInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Support Email")]
        public string Email { get; set; } = "awanzarar66@gmail.com";

        [Required]
        [Phone]
        [Display(Name = "Support Phone")]
        public string Phone { get; set; } = "+03140263356";
    }
}

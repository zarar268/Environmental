using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eproject.ViewModels
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = string.Empty; // Student or Staff
        
        // Additional info based on role
        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Last Name is required")]
        public string LastName { get; set; } = string.Empty;
        
        [Display(Name = "Department Name")]
        public string? Department { get; set; }

        [StringLength(30, ErrorMessage = "Roll Number cannot exceed 30 characters")]
        public string? RollNumber { get; set; }

        [StringLength(50)]
        public string? Class { get; set; }

        [StringLength(50)]
        [Display(Name = "Specialization")]
        public string? Specialization { get; set; }

        [StringLength(20)]
        public string? Section { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Admission Date")]
        public DateTime? AdmissionDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Enrollment Date")]
        public DateTime? EnrollmentDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Joining")]
        public DateTime? DateJoining { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Role == "Staff")
            {
                if (string.IsNullOrWhiteSpace(Department))
                {
                    yield return new ValidationResult("Department Name is required for Staff.", new[] { nameof(Department) });
                }
            }

            if (Role == "Student")
            {
                if (string.IsNullOrWhiteSpace(RollNumber))
                {
                    yield return new ValidationResult("Roll Number is required for Students.", new[] { nameof(RollNumber) });
                }
            }
        }
    }
}

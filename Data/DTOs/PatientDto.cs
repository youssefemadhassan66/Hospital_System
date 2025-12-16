using System.ComponentModel.DataAnnotations;

namespace HIS_V3.Data.DTOs
{
    // Create DTO
    public class CreatePatientDto
    {
        [Required]
        [StringLength(20, MinimumLength = 14)]
        [Display(Name = "National ID")]
        public string NationalID { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 8)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100, MinimumLength = 5)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(15)]
        [Display(Name = "Blood Type")]
        public string BloodType { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 10)]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(500, MinimumLength = 8)]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Country")]
        public string Country { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Emergency Contact Name")]
        public string? EmergencyContactName { get; set; }

        [StringLength(20, MinimumLength = 8)]
        [Display(Name = "Emergency Contact Phone")]
        public string? EmergencyContactPhone { get; set; }

        [StringLength(500)]
        [Display(Name = "Allergies")]
        public string? Allergies { get; set; }

        [StringLength(20, MinimumLength = 5)]
        [Display(Name = "Marital Status")]
        public string? MaritalStatus { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;
    }

    // Update DTO
    public class UpdatePatientDto
    {
        [Required]
        public int PatientID { get; set; }

        [StringLength(20, MinimumLength = 14)]
        [Display(Name = "National ID")]
        public string? NationalID { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [StringLength(50)]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Display(Name = "Gender")]
        public string? Gender { get; set; }

        [StringLength(20, MinimumLength = 8)]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(100, MinimumLength = 5)]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(15)]
        [Display(Name = "Blood Type")]
        public string? BloodType { get; set; }

        [StringLength(20, MinimumLength = 10)]
        [Display(Name = "Mobile Number")]
        public string? MobileNumber { get; set; }

        [StringLength(500, MinimumLength = 8)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "City")]
        public string? City { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [Display(Name = "Country")]
        public string? Country { get; set; }

        [StringLength(100)]
        [Display(Name = "Emergency Contact Name")]
        public string? EmergencyContactName { get; set; }

        [StringLength(20, MinimumLength = 8)]
        [Display(Name = "Emergency Contact Phone")]
        public string? EmergencyContactPhone { get; set; }

        [StringLength(500)]
        [Display(Name = "Allergies")]
        public string? Allergies { get; set; }

        [StringLength(20, MinimumLength = 5)]
        [Display(Name = "Marital Status")]
        public string? MaritalStatus { get; set; }

        [Display(Name = "Active")]
        public bool? IsActive { get; set; }
    }

    // Response DTO
    public class PatientResponseDto
    {
        public int PatientID { get; set; }
        public string MRN { get; set; } = string.Empty;
        public string NationalID { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();
        public DateTime DateOfBirth { get; set; }
        public int Age => DateTime.Now.Year - DateOfBirth.Year - (DateTime.Now.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);
        public string Gender { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? Allergies { get; set; }
        public string? MaritalStatus { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Search Result DTO
    public class PatientSearchResultDto
    {
        public int PatientID { get; set; }
        public string MRN { get; set; } = string.Empty;
        public string NationalID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string BloodType { get; set; } = string.Empty;
    }
}
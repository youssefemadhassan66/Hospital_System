using System.ComponentModel.DataAnnotations;

namespace HIS_V3.Data.DTOs
{
    // Create DTO
    public class CreateStaffDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [StringLength(20, MinimumLength = 5)]
        public string? Phone { get; set; }

        [StringLength(20)]
        public string? MobileNumber { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Required]
        public int DepartmentID { get; set; }

        public int? SpecializationID { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Position { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LicenseNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        public bool IsActive { get; set; } = true;
    }

    // Update DTO
    public class UpdateStaffDto
    {
        [Required]
        public int StaffID { get; set; }

        [StringLength(30, MinimumLength = 2)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? MiddleName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        public string? LastName { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(20)]
        public string? MobileNumber { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public int? DepartmentID { get; set; }

        public int? SpecializationID { get; set; }

        [StringLength(100)]
        public string? Position { get; set; }

        [StringLength(50)]
        public string? LicenseNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? HireDate { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Salary { get; set; }

        public bool? IsActive { get; set; }

        public int? UserId { get; set; }
    }

    // Response DTO
    public class StaffResponseDto
    {
        public int StaffID { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? MobileNumber { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? SpecializationID { get; set; }
        public string? SpecializationName { get; set; }
        public string Position { get; set; } = string.Empty;
        public string? LicenseNumber { get; set; }
        public DateTime HireDate { get; set; }
        public decimal? Salary { get; set; }
        public int? YearsOfExperience { get; set; }
        public int? Age { get; set; }
        public int? YearsOfService { get; set; }
        public string? RoleName { get; set; }
        public string? RoleDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    // Search Result DTO
    public class StaffSearchResultDto
    {
        public int StaffID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? SpecializationName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? MobileNumber { get; set; }
    }

    // Doctor DTO (for Get_Doctors_Staff)
    public class DoctorStaffDto
    {
        public int StaffID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? MobileNumber { get; set; }
        public string? DepartmentName { get; set; }
        public string? SpecializationName { get; set; }
        public string? LicenseNumber { get; set; }
        public int? YearsOfService { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
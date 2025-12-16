// DTOs/SpecializationDto.cs
using System.ComponentModel.DataAnnotations;

namespace HIS_V3.Data.DTOs
{
    public class CreateSpecializationDto
    {
        [Required(ErrorMessage = "Specialization name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string SpecializationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization code is required")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Code must be between 2 and 20 characters")]
        public string SpecializationCode { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters")]
        public string? Description { get; set; }
    }

    public class UpdateSpecializationDto
    {
        [Required(ErrorMessage = "Specialization ID is required")]
        public int SpecializationID { get; set; } 

        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string? SpecializationName { get; set; }

        [StringLength(20, MinimumLength = 2, ErrorMessage = "Code must be between 2 and 20 characters")]
        public string? SpecializationCode { get; set; }

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters")]
        public string? Description { get; set; }
    }

    public class SpecializationResponseDto
    {
        public int SpecializationID { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string SpecializationCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Degree { get; set; } 
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class SpecializationSearchResultDto
    {
        public int SpecializationID { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string SpecializationCode { get; set; } = string.Empty;
    }
}
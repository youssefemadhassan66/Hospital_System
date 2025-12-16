using System.ComponentModel.DataAnnotations;

namespace HIS_V3.Data.DTOs
{
    // Create DTO
 public class CreateDepartmentDto
{
    [Required]
    [StringLength(50, MinimumLength = 4)]
    public string DepartmentName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string DepartmentCode { get; set; } = string.Empty;

    public int? ManagerID { get; set; }
    public bool IsActive { get; set; } = true;
}

    // Update DTO
 public class UpdateDepartmentDto
{
    [Required]
    public int DepartmentID { get; set; }

    [StringLength(50, MinimumLength = 4)]
    public string? DepartmentName { get; set; }

    [StringLength(20)]
    public string? DepartmentCode { get; set; }

    public int? ManagerID { get; set; }
    public bool IsActive { get; set; }
}
    // Response DTO
   public class DepartmentResponseDto
{
    public int DepartmentID { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string DepartmentCode { get; set; } = string.Empty;
    public int? ManagerID { get; set; }
    public string? ManagerName { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
    public int StaffCount { get; set; }
}

    // Search Result DTO
    public class DepartmentSearchResultDto
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
    }
}
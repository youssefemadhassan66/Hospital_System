using System.ComponentModel.DataAnnotations;

namespace HIS_V3.ViewModels
{
    // For creating a new department
    public class CreateDepartmentViewModel
    {
        [Required]
        [StringLength(50, MinimumLength = 4)]
        [Display(Name = "Department Name")]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Department Code")]
        public string DepartmentCode { get; set; } = string.Empty;

        [Display(Name = "Manager ID")]
        public int? ManagerID { get; set; }

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;
    }

    // For updating an existing department
    public class UpdateDepartmentViewModel
    {
        [Required]
        public int DepartmentID { get; set; }

        [StringLength(50, MinimumLength = 4)]
        [Display(Name = "Department Name")]
        public string? DepartmentName { get; set; }

        [StringLength(20)]
        [Display(Name = "Department Code")]
        public string? DepartmentCode { get; set; }

        [Display(Name = "Manager ID")]
        public int? ManagerID { get; set; }

        [Display(Name = "Active Status")]
        public bool? IsActive { get; set; }
    }

    // For displaying department details
    public class DepartmentViewModel
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public int? ManagerID { get; set; }
        public string? ManagerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public int StaffCount { get; set; }
        public int WardCount { get; set; }
    }

    // For department list display
    public class DepartmentListViewModel
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
        public int StaffCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // For search results
    public class DepartmentSearchViewModel
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string DepartmentCode { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
    }
}
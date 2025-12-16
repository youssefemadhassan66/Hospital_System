using HIS_V3.Models.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.CoreSystem
{
    [Table("Staff", Schema = "Core_system")]
    public class Staff
    {
        [Key]
        public int StaffID { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(30)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string MiddleName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

       
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(20)]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; }

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        public int? DepartmentID { get; set; }

        public int? SpecializationID { get; set; }

        [StringLength(100)]
        public string Position { get; set; } = string.Empty;

        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Salary { get; set; }

        public int? YearsOfExperience { get; set; }

        [StringLength(200)]
        public string Certification { get; set; } = string.Empty;

        [StringLength(4000)]
        public string Bio { get; set; } = string.Empty;

        [Column(TypeName = "decimal(3,2)")]
        public decimal? Rating { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("DepartmentID")]
        public virtual Department Department { get; set; }

        [ForeignKey("SpecializationID")]
        public virtual Specialization Specialization { get; set; }
    }
}
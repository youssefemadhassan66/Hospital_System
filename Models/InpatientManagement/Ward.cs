using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.InpatientManagement
{
    [Table("Wards", Schema = "Inpatient_Management")]
    public class Ward
    {
        [Key]
        [Column("WardID")]
        public int WardId { get; set; }

        [Required]
        [StringLength(100)]
        public string WardName { get; set; } = string.Empty;

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [StringLength(50)]
        public string WardType { get; set; } = "General";

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public int MaxBedCapacity { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

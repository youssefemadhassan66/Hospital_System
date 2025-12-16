using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("QueueConfiguration", Schema = "Clinical_Management")]
    public class QueueConfiguration
    {
        [Key]
        [Column("ConfigID")]
        public int ConfigId { get; set; }

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [Column("PhysicianID")]
        public int? PhysicianId { get; set; }

        [Required]
        [StringLength(5)]
        public string QueuePrefix { get; set; } = string.Empty;

        public int AverageConsultationTime { get; set; } = 15;

        public int? MaxPatientsPerDay { get; set; }

        public bool DisplayOnScreen { get; set; } = true;

        public int? DisplayOrder { get; set; }

        public int StartingNumber { get; set; } = 1;

        public bool ResetDaily { get; set; } = true;

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

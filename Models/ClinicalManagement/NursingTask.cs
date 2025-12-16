using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("NursingTasks", Schema = "Clinical_Management")]
    public class NursingTask
    {
        [Key]
        [Column("TaskID")]
        public int TaskId { get; set; }

        [Required]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        [Required]
        [StringLength(500)]
        public string TaskDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TaskType { get; set; } = string.Empty;

        [StringLength(20)]
        public string Priority { get; set; } = "Normal";

        public DateTime? ScheduledTime { get; set; }

        public DateTime? PerformedTime { get; set; }

        [Required]
        [Column("OrderedBy")]
        public int OrderedByStaffId { get; set; }

        [Column("PerformedBy")]
        public int? PerformedByStaffId { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Planned";

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("CreatedBy")]
        public int CreatedByStaffId { get; set; }
    }
}

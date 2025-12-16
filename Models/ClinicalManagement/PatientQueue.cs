using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("PatientQueue", Schema = "Clinical_Management")]
    public class PatientQueue
    {
        [Key]
        [Column("QueueID")]
        public int QueueId { get; set; }

        [Required]
        [StringLength(20)]
        public string QueueNumber { get; set; } = string.Empty;

        [Required]
        public DateOnly QueueDate { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("AppointmentID")]
        public int? AppointmentId { get; set; }

        [Required]
        [Column("PhysicianID")]
        public int PhysicianId { get; set; }

        [Required]
        [Column("DepartmentID")]
        public int DepartmentId { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Waiting";

        [StringLength(20)]
        public string Priority { get; set; } = "Normal";

        [StringLength(20)]
        public string VisitType { get; set; } = "Walk-in";

        [Required]
        public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

        public int? EstimatedWaitTime { get; set; }

        public DateTime? CalledTime { get; set; }

        public DateTime? ConsultationStartTime { get; set; }

        public DateTime? ConsultationEndTime { get; set; }

        [Required]
        public int SequenceNumber { get; set; }

        public int? CurrentPosition { get; set; }

        [StringLength(500)]
        public string? ChiefComplaint { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [StringLength(20)]
        public string? ArrivalMethod { get; set; }

        public int? WaitingTime { get; set; }

        [StringLength(20)]
        public string? CheckInCounter { get; set; }

        [Required]
        [Column("CheckInBy")]
        public int CheckInByStaffId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("CreatedBy")]
        public int CreatedByUserId { get; set; }
    }
}

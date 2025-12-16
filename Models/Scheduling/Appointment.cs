using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.Scheduling
{
    [Table("Appointments", Schema = "Scheduling")]
    public class Appointment
    {
        [Key]
        [Column("AppointmentID")]
        public int AppointmentId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [Column("PhysicianID")]
        public int PhysicianId { get; set; }

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [Required]
        [Column("AppointmentDateTime")]
        public DateTime AppointmentDateTime { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Scheduled";

        [Required]
        public int Duration { get; set; }

        [StringLength(20)]
        public string Priority { get; set; } = "Normal";

        [StringLength(20)]
        public string? VisitType { get; set; }

        public bool ReminderSent { get; set; } = false;

        [StringLength(500)]
        public string? Complaint { get; set; }

        [StringLength(500)]
        public string? CancellationReason { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByUserId { get; set; }
    }
}

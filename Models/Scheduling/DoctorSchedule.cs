using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.Scheduling
{
    [Table("DoctorsSchedules", Schema = "Scheduling")]
    public class DoctorSchedule
    {
        [Key]
        [Column("ScheduleID")]
        public int ScheduleId { get; set; }

        [Required]
        [Column("DoctorID")]
        public int DoctorId { get; set; }

        [Column("DayOfTheWeek")]
        public byte? DayOfTheWeek { get; set; }

        public DateOnly? SpecificDate { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        public int SlotDuration { get; set; } = 30;

        public int MaxAppointments { get; set; } = 1;

        [Required]
        public bool IsRecurring { get; set; }

        [Required]
        public DateOnly EffectiveStart { get; set; }

        public DateOnly? EffectiveEnd { get; set; }

        [Required]
        public bool IsAvailable { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByUserId { get; set; }
    }
}

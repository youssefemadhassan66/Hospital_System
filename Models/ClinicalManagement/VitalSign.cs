using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("VitalSigns", Schema = "Clinical_Management")]
    public class VitalSign
    {
        [Key]
        [Column("VitalSignID")]
        public int VitalSignId { get; set; }

        [Required]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        public decimal? Temperature { get; set; }

        [StringLength(20)]
        public string? BloodPressure { get; set; }

        public int? HeartRate { get; set; }

        public int? RespiratoryRate { get; set; }

        public decimal? OxygenSaturation { get; set; }

        public decimal? Height { get; set; }

        public decimal? Weight { get; set; }

        [NotMapped]
        public decimal? BMI
        {
            get
            {
                if (Height.HasValue && Height > 0 && Weight.HasValue)
                {
                    decimal heightInMeters = Height.Value / 100;
                    return Weight.Value / (heightInMeters * heightInMeters);
                }
                return null;
            }
        }

        public decimal? BloodGlucose { get; set; }

        public int? PainScore { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("RecordedBy")]
        public int RecordedByStaffId { get; set; }
    }
}

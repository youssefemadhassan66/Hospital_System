using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("Diagnoses", Schema = "Clinical_Management")]
    public class Diagnosis
    {
        [Key]
        [Column("DiagnosisID")]
        public int DiagnosisId { get; set; }

        [Required]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [StringLength(20)]
        public string DiagnosisCode { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string DiagnosisDescription { get; set; } = string.Empty;

        [StringLength(20)]
        public string DiagnosisType { get; set; } = "Primary";

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [Required]
        public DateTime DiagnosisDate { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("DiagnosedBy")]
        public int DiagnosedByStaffId { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

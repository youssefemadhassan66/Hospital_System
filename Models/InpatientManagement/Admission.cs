using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.InpatientManagement
{
    [Table("Admissions", Schema = "Inpatient_Management")]
    public class Admission
    {
        [Key]
        [Column("AdmissionID")]
        public int AdmissionId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("EncounterID")]
        public int? EncounterId { get; set; }

        [Required]
        [Column("AdmittingPhysicianID")]
        public int AdmittingPhysicianId { get; set; }

        [Required]
        public DateTime AdmissionDate { get; set; }

        public DateTime? DischargeDate { get; set; }

        [StringLength(50)]
        public string? AdmittedFrom { get; set; }

        [Required]
        [Column("BedID")]
        public int BedId { get; set; }

        [StringLength(500)]
        public string? AdmissionReason { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [Column(TypeName = "decimal(12, 2)")]
        public decimal TotalCharges { get; set; } = 0;

        public DateOnly? EstimatedDischargeDate { get; set; }

        public string? DischargeSummary { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByUserId { get; set; }
    }
}

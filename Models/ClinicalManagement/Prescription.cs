using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("Prescriptions", Schema = "Clinical_Management")]
    public class Prescription
    {
        [Key]
        [Column("PrescriptionID")]
        public int PrescriptionId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        [Column("MedicationID")]
        public int? MedicationId { get; set; }

        [StringLength(200)]
        public string? MedicationName { get; set; }

        [Required]
        [Column("PrescribedBy")]
        public int PrescribedByStaffId { get; set; }

        [Required]
        [StringLength(100)]
        public string Dosage { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Frequency { get; set; } = string.Empty;

        [Required]
        public int Duration { get; set; }

        [Required]
        public int Quantity { get; set; }

        [StringLength(200)]
        public string? Instructions { get; set; }

        [Required]
        public DateOnly StartDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

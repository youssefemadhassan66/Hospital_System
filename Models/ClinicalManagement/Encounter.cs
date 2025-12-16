using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("Encounters", Schema = "Clinical_Management")]
    public class Encounter
    {
        [Key]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        [Required]
        [StringLength(20)]
        public string EncounterNumber { get; set; } = string.Empty;

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [Column("PhysicianID")]
        public int PhysicianId { get; set; }

        [Required]
        public DateTime EncounterDate { get; set; }

        [Required]
        [StringLength(50)]
        public string EncounterType { get; set; } = string.Empty;

        [StringLength(20)]
        public string? VisitType { get; set; }

        [StringLength(500)]
        public string? ChiefComplaint { get; set; }

        public string? ReviewOfSystems { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";

        public string? FollowUpInstructions { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByUserId { get; set; }
    }
}

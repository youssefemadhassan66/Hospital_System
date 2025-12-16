using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.MedicationManagement
{
    [Table("Medications", Schema = "Medication_Management")]
    public class Medication
    {
        [Key]
        [Column("MedicationID")]
        public int MedicationId { get; set; }

        [Required]
        [StringLength(200)]
        public string MedicationName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? GenericName { get; set; }

        [StringLength(50)]
        public string? Strength { get; set; }

        [StringLength(50)]
        public string? Form { get; set; }

        [StringLength(50)]
        public string Route { get; set; } = "Oral";

        [StringLength(100)]
        public string? DrugClass { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

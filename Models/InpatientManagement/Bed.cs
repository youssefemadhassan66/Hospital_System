using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.InpatientManagement
{
    [Table("Beds", Schema = "Inpatient_Management")]
    public class Bed
    {
        [Key]
        [Column("BedID")]
        public int BedId { get; set; }

        [Required]
        [Column("WardID")]
        public int WardId { get; set; }

        [Required]
        [StringLength(10)]
        public string BedNumber { get; set; } = string.Empty;

        [StringLength(20)]
        public string BedStatus { get; set; } = "Available";

        [StringLength(200)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

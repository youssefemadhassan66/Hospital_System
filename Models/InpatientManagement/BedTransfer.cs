using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.InpatientManagement
{
    [Table("BedTransfers", Schema = "Inpatient_Management")]
    public class BedTransfer
    {
        [Key]
        [Column("TransferID")]
        public int TransferId { get; set; }

        [Required]
        [Column("AdmissionID")]
        public int AdmissionId { get; set; }

        [Required]
        [Column("FromBedID")]
        public int FromBedId { get; set; }

        [Required]
        [Column("ToBedID")]
        public int ToBedId { get; set; }

        [Required]
        public DateTime TransferDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Reason { get; set; }

        [Required]
        [Column("OrderedBy")]
        public int OrderedByStaffId { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

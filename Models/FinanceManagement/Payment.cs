using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("Payments", Schema = "Finance_Management")]
    public class Payment
    {
        [Key]
        [Column("PaymentID")]
        public int PaymentId { get; set; }

        [Required]
        [Column("InvoiceID")]
        public int InvoiceId { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [StringLength(20)]
        public string? PaymentMethod { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal Amount { get; set; }

        [StringLength(50)]
        public string? ReferenceNumber { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Completed";

        [StringLength(20)]
        public string PaymentType { get; set; } = "Patient";

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        [Column("ProcessedBy")]
        public int ProcessedByStaffId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}

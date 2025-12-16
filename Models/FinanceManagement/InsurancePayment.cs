using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("InsurancePayments", Schema = "Finance_Management")]
    public class InsurancePayment
    {
        [Key]
        [Column("InsurancePaymentID")]
        public int InsurancePaymentId { get; set; }

        [Required]
        [Column("ClaimID")]
        public int ClaimId { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal PaymentAmount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

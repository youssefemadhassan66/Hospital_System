using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("InsuranceClaims", Schema = "Finance_Management")]
    public class InsuranceClaim
    {
        [Key]
        [Column("ClaimID")]
        public int ClaimId { get; set; }

        [Required]
        [Column("InvoiceID")]
        public int InvoiceId { get; set; }

        [Required]
        [Column("InsurancePlanID")]
        public int InsurancePlanId { get; set; }

        [Required]
        [StringLength(100)]
        public string ClaimNumber { get; set; } = string.Empty;

        [Required]
        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovedDate { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal ClaimAmount { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? ApprovedAmount { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? RejectedAmount { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Submitted";

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        public DateTime? PaymentDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("Invoices", Schema = "Finance_Management")]
    public class Invoice
    {
        [Key]
        [Column("InvoiceID")]
        public int InvoiceId { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Column("AdmissionID")]
        public int? AdmissionId { get; set; }

        [Column("EncounterID")]
        public int? EncounterId { get; set; }

        [Column("PhysicianID")]
        public int? PhysicianId { get; set; }

        [Column("InsurancePlanID")]
        public int? InsurancePlanId { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal SubTotal { get; set; } = 0;

        [Column(TypeName = "decimal(5, 2)")]
        public decimal TaxRate { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal TaxAmount { get; set; } = 0;

        [Column(TypeName = "decimal(5, 2)")]
        public decimal DiscountRate { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal TotalAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal InsuranceCoverageAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal PatientResponsibilityAmount { get; set; } = 0;

        [StringLength(100)]
        public string? InsuranceClaimNumber { get; set; }

        [StringLength(20)]
        public string InsuranceStatus { get; set; } = "Not Submitted";

        [Column(TypeName = "decimal(10, 2)")]
        public decimal CoPayAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal DeductibleAmount { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal PaidAmount { get; set; } = 0;

        [NotMapped]
        public decimal BalanceAmount
        {
            get { return TotalAmount - PaidAmount; }
        }

        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Unpaid";

        [StringLength(20)]
        public string Status { get; set; } = "Draft";

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        public DateOnly? DueDate { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        [Required]
        [Column("CreatedBy")]
        public int CreatedByStaffId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("UpdatedBy")]
        public int? UpdatedByStaffId { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}

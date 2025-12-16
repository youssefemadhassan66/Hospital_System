using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("InsurancePlans", Schema = "Finance_Management")]
    public class InsurancePlan
    {
        [Key]
        [Column("PlanID")]
        public int PlanId { get; set; }

        [Required]
        [Column("CompanyID")]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(100)]
        public string PlanName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? PlanCode { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal CoveragePercentage { get; set; } = 80.00m;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal DeductibleAmount { get; set; } = 100.00m;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? MaxAnnualCoverage { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal CoPayAmount { get; set; } = 20.00m;

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [Column("UpdatedBy")]
        public int? UpdatedByStaffId { get; set; }
    }
}

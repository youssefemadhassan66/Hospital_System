using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("InsuranceVerificationLog", Schema = "Finance_Management")]
    public class InsuranceVerificationLog
    {
        [Key]
        [Column("LogID")]
        public int LogId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [Column("InsurancePlanID")]
        public int InsurancePlanId { get; set; }

        [StringLength(50)]
        public string? VerificationMethod { get; set; }

        [Required]
        public DateTime VerificationDate { get; set; } = DateTime.UtcNow;

        [Column("VerifiedBy")]
        public int? VerifiedByStaffId { get; set; }

        public bool IsSuccessful { get; set; } = true;

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateOnly? NextVerificationDate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

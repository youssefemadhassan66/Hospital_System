using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("PatientInsurance", Schema = "Patient_Management")]
    public class PatientInsurance
    {
        [Key]
        [Column("PatientInsuranceID")]
        public int PatientInsuranceId { get; set; }

        [Required]
        [Column("PatientID")]
        public int PatientId { get; set; }

        [Required]
        [Column("PlanID")]
        public int PlanId { get; set; }

        [Required]
        [StringLength(100)]
        public string PolicyNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? GroupNumber { get; set; }

        [Required]
        public DateOnly EffectiveDate { get; set; }

        [Required]
        public DateOnly ExpiryDate { get; set; }

        public bool IsPrimary { get; set; } = true;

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

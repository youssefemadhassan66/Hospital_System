using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("Services", Schema = "Finance_Management")]
    public class Service
    {
        [Key]
        [Column("ServiceID")]
        public int ServiceId { get; set; }

        [Required]
        [StringLength(20)]
        public string ServiceCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ServiceName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ServiceCategory { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal StandardPrice { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Cost { get; set; }

        public bool IsInsuranceCovered { get; set; } = true;

        public bool RequiresPreAuthorization { get; set; } = false;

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

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("DisplayBoards", Schema = "Clinical_Management")]
    public class DisplayBoard
    {
        [Key]
        [Column("BoardID")]
        public int BoardId { get; set; }

        [Required]
        [StringLength(100)]
        public string BoardName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(20)]
        public string? DisplayType { get; set; }

        [Column("DepartmentID")]
        public int? DepartmentId { get; set; }

        [Column("PhysicianID")]
        public int? PhysicianId { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByStaffId { get; set; }
    }
}

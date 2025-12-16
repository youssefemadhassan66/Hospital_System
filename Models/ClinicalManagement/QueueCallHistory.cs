using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.ClinicalManagement
{
    [Table("QueueCallHistory", Schema = "Clinical_Management")]
    public class QueueCallHistory
    {
        [Key]
        [Column("CallID")]
        public int CallId { get; set; }

        [Required]
        [Column("QueueID")]
        public int QueueId { get; set; }

        [Required]
        public int CallNumber { get; set; }

        [Required]
        public DateTime CalledTime { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("CalledBy")]
        public int CalledByStaffId { get; set; }

        [StringLength(20)]
        public string? ResponseStatus { get; set; }

        [StringLength(200)]
        public string? Notes { get; set; }
    }
}

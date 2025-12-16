using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.OrderManagement
{
    [Table("Orders", Schema = "Order_Management")]
    public class Order
    {
        [Key]
        [Column("OrderID")]
        public int OrderId { get; set; }

        [Required]
        [Column("EncounterID")]
        public int EncounterId { get; set; }

        [Required]
        [Column("OrderingPhysicianID")]
        public int OrderingPhysicianId { get; set; }

        [StringLength(500)]
        public string? OrderDescription { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderType { get; set; } = string.Empty;

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [StringLength(10)]
        public string? Priority { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("CreatedBy")]
        public int? CreatedByUserId { get; set; }
    }
}

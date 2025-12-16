using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.FinanceManagement
{
    [Table("InvoiceLines", Schema = "Finance_Management")]
    public class InvoiceLine
    {
        [Key]
        [Column("LineID")]
        public int LineId { get; set; }

        [Required]
        [Column("InvoiceID")]
        public int InvoiceId { get; set; }

        [Column("ServiceID")]
        public int? ServiceId { get; set; }

        [Column("OrderID")]
        public int? OrderId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(10, 2)")]
        [Required]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal LineDiscountRate { get; set; } = 0;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal LineDiscountAmount { get; set; } = 0;

        [NotMapped]
        public decimal LineCharges
        {
            get { return Quantity * UnitPrice; }
        }

        [NotMapped]
        public decimal LineTotal
        {
            get { return LineCharges - LineDiscountAmount; }
        }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}

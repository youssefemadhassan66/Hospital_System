
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.CoreSystem
{
    [Table("Specializations", Schema = "Core_system")]
    public class Specialization
    {
        [Key]
        public int SpecializationID { get; set; }

        [Required]
        [StringLength(100)]
        public string SpecializationName { get; set; }

        [StringLength(20)]
        public string SpecializationCode { get; set; }

        [StringLength(100)]
        public string Degree { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<Staff> Staff { get; set; }

    }
}

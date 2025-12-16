using HIS_V3.Models.CoreSystem;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace HIS_V3.Models.Identity
{
    public class ApplicationUser : IdentityUser<int>
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? LastLoginAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int? RoleId { get; set; }

        // Navigation properties
        public virtual ApplicationRole Role { get; set; }
        public virtual Staff Staff { get; set; }
    }

}

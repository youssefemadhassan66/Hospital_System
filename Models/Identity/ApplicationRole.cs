
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace HIS_V3.Models.Identity
{
    public class ApplicationRole : IdentityRole<int>
    {
        [StringLength(255)]
        public string Description { get; set; }

        public string Permissions { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Navigation property - one role can have many users
        public virtual ICollection<ApplicationUser> Users { get; set; }
    }
}

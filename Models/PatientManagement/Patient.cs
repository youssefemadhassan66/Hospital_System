using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIS_V3.Models.PatientManagement
{

    [Table("Patient", Schema = "Patient_Management")]
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        [Required]
        [StringLength(50)]
        public string MRN { get; set; }

        [StringLength(20)]
        public string NationalID { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [StringLength(50)]
        public string MiddleName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        // Computed column
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int? Age { get; private set; }

        [Required]
        [StringLength(20)]
        public string Gender { get; set; }

        [StringLength(15)]
        public string BloodType { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(20)]
        public string MobileNumber { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        [StringLength(100)]
        public string EmergencyContactName { get; set; }

        [StringLength(20)]
        public string EmergencyContactPhone { get; set; }

        [StringLength(500)]
        public string Allergies { get; set; }

        [StringLength(20)]
        public string MaritalStatus { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public int? CreatedBy { get; set; }
    }
}

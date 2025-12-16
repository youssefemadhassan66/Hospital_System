// ViewModels/SpecializationViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace HIS_V3.ViewModels
{
    public class SpecializationViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }

    public class SpecializationListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DoctorCount { get; set; }
    }
}
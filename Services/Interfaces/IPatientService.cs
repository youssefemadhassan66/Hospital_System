using HIS_V3.Data.DTOs;

namespace HIS_V3.Services.Interfaces
{
    public interface IPatientService
    {
        // CRUD Operations
        Task<PatientResponseDto> GetByIdAsync(int id);
        Task<PatientResponseDto> GetByMRNAsync(string mrn);
        Task<IEnumerable<PatientResponseDto>> GetAllAsync(bool? isActive = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<int> CreateAsync(CreatePatientDto dto);
        Task<bool> UpdateAsync(UpdatePatientDto dto);
        Task<bool> DeleteAsync(int id);
        
        // Search
        Task<IEnumerable<PatientSearchResultDto>> SearchAsync(string searchTerm);
        
        // Utilities
        Task<bool> ExistsByNationalIDAsync(string nationalId, int? excludePatientId = null);
        Task<bool> ExistsByEmailAsync(string email, int? excludePatientId = null);
        Task<string> GenerateCsvDataAsync();
        Task<IEnumerable<PatientResponseDto>> GetActivePatientAsync();
        
        // Statistics
        Task<int> GetTotalPatientsCountAsync();
        Task<int> GetActivePatientsCountAsync();
        Task<Dictionary<string, int>> GetPatientsByGenderAsync();
        Task<Dictionary<string, int>> GetPatientsByBloodTypeAsync();
    }
}
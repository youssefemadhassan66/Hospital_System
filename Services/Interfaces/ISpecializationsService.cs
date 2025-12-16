// Services/Interfaces/ISpecializationService.cs
using HIS_V3.Data.DTOs;

namespace HIS_V3.Services.Interfaces
{
    public interface ISpecializationService
    {
        // CRUD Operations
        Task<SpecializationResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<SpecializationResponseDto>> GetAllAsync();
        Task<int> CreateAsync(CreateSpecializationDto dto);
        Task<bool> UpdateAsync(UpdateSpecializationDto dto);
        Task<bool> DeleteAsync(int id);
        
        // Search
        Task<IEnumerable<SpecializationSearchResultDto>> SearchAsync(string searchTerm);
        
        // Utilities
        Task<bool> ExistsAsync(string name, string code);
        Task<int> GetStaffCountAsync(int specializationId);
        Task<string> GenerateCsvDataAsync();
        
    }
}
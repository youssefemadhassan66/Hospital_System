using HIS_V3.Data.DTOs;

namespace HIS_V3.Services.Interfaces
{
    public interface IDepartmentService
    {
        // CRUD Operations
        Task<DepartmentResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<DepartmentResponseDto>> GetAllAsync();
        Task<int> CreateAsync(CreateDepartmentDto dto);
        Task<bool> UpdateAsync(UpdateDepartmentDto dto);
        Task<bool> DeleteAsync(int id);
        
        // Search
        Task<IEnumerable<DepartmentSearchResultDto>> SearchAsync(string searchTerm);
        
        // Utilities
        Task<bool> ExistsAsync(string name, string code);
        Task<int> GetStaffCountAsync(int departmentId);
        Task<int> GetWardCountAsync(int departmentId);
        Task<string> GenerateCsvDataAsync();
        
        // Additional methods specific to Department
        Task<bool> AssignManagerAsync(int departmentId, int managerId);
        Task<bool> RemoveManagerAsync(int departmentId);
        Task<IEnumerable<DepartmentResponseDto>> GetActiveDepartmentsAsync();
    }
}
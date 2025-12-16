using HIS_V3.Data.DTOs;

namespace HIS_V3.Services.Interfaces
{
    public interface IStaffService
    {
        Task<int> CreateAsync(CreateStaffDto dto);
        Task<StaffResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<StaffResponseDto>> GetAllAsync(bool isActive = true);
        Task<bool> UpdateAsync(UpdateStaffDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<StaffSearchResultDto>> SearchAsync(
            string? searchTerm = null,
            int? departmentId = null,
            int? specializationId = null,
            int? roleId = null,
            bool isActive = true);
        Task<IEnumerable<StaffResponseDto>> GetByDepartmentAsync(int departmentId);
        Task<IEnumerable<StaffResponseDto>> GetBySpecializationAsync(int specializationId);
        Task<IEnumerable<DoctorStaffDto>> GetDoctorsAsync(
            int? departmentId = null,
            int? specializationId = null);
        Task<bool> ExistsAsync(int userId);
        Task<string> GenerateCsvDataAsync();
    }
}
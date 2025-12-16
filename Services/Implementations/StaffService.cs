using System.Text;
using HIS_V3.Data;
using HIS_V3.Data.DTOs;
using HIS_V3.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HIS_V3.Services.Implementations
{
    public class StaffService : IStaffService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StaffService> _logger;

        public StaffService(ApplicationDbContext context, ILogger<StaffService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CreateAsync(CreateStaffDto dto)
        {
            _logger.LogInformation("Creating staff: {FirstName} {LastName}", 
                dto.FirstName, dto.LastName);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@FirstName", dto.FirstName),
                    new SqlParameter("@MiddleName", dto.MiddleName ?? (object)DBNull.Value),
                    new SqlParameter("@LastName", dto.LastName),
                    new SqlParameter("@Gender", dto.Gender),
                    new SqlParameter("@MobileNumber", dto.MobileNumber ?? (object)DBNull.Value),
                    new SqlParameter("@UserID", dto.UserId),
                    new SqlParameter("@PhoneNumber", dto.Phone ?? (object)DBNull.Value),
                    new SqlParameter("@Address", dto.Address ?? (object)DBNull.Value),
                    new SqlParameter("@DepartmentID", dto.DepartmentID),
                    new SqlParameter("@Position", dto.Position),
                    new SqlParameter("@SpecializationID", dto.SpecializationID ?? (object)DBNull.Value),
                    new SqlParameter("@LicenseNumber", dto.LicenseNumber ?? (object)DBNull.Value),
                    new SqlParameter("@HireDate", dto.HireDate),
                    new SqlParameter("@Salary", dto.Salary),
                    new SqlParameter("@IsActive", dto.IsActive)
                };

                await _context.Database.ExecuteSqlRawAsync(
                    @"EXEC Add_Staff @FirstName, @MiddleName, @LastName, @Gender, 
                      @MobileNumber, @UserID, @PhoneNumber, @Address, @DepartmentID, 
                      @Position, @SpecializationID, @LicenseNumber, @HireDate, 
                      @Salary, @IsActive",
                    parameters);

                // Get the newly created staff ID
                var newId = await _context.Staff
                    .Where(s => s.UserId == dto.UserId)
                    .Select(s => s.StaffID)
                    .FirstOrDefaultAsync();

                _logger.LogInformation("Staff created successfully: {FirstName} {LastName} (ID: {Id})",
                    dto.FirstName, dto.LastName, newId);

                return newId;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error creating staff: {FirstName} {LastName} - {Message}",
                    dto.FirstName, dto.LastName, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating staff: {FirstName} {LastName}",
                    dto.FirstName, dto.LastName);
                throw;
            }
        }

        public async Task<StaffResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting staff by ID: {Id}", id);

            try
            {
                var idParam = new SqlParameter("@StaffID", id);
                
                var result = await _context.Set<StaffResponseDto>()
                    .FromSqlRaw("EXEC Get_Staff_ByID @StaffID", idParam)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning("Staff not found with ID: {Id}", id);
                    throw new KeyNotFoundException($"Staff with ID {id} not found");
                }

                _logger.LogDebug("Found staff: {FullName} (ID: {Id})", result.FullName, result.StaffID);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error getting staff by ID: {Id} - {Message}", id, ex.Message);
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff by ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<StaffResponseDto>> GetAllAsync(bool isActive = true)
        {
            _logger.LogDebug("Getting all staff (IsActive: {IsActive})", isActive);

            try
            {
                var isActiveParam = new SqlParameter("@IsActive", isActive);
                
                var result = await _context.Set<StaffResponseDto>()
                    .FromSqlRaw("EXEC Get_All_Staff @IsActive", isActiveParam)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} staff members", result.Count);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error getting all staff: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all staff");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(UpdateStaffDto dto)
        {
            _logger.LogInformation("Updating staff ID: {Id}", dto.StaffID);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@StaffID", dto.StaffID),
                    new SqlParameter("@FirstName", dto.FirstName ?? (object)DBNull.Value),
                    new SqlParameter("@MiddleName", dto.MiddleName ?? (object)DBNull.Value),
                    new SqlParameter("@LastName", dto.LastName ?? (object)DBNull.Value),
                    new SqlParameter("@Gender", dto.Gender ?? (object)DBNull.Value),
                    new SqlParameter("@MobileNumber", dto.MobileNumber ?? (object)DBNull.Value),
                    new SqlParameter("@UserID", dto.UserId ?? (object)DBNull.Value),
                    new SqlParameter("@PhoneNumber", dto.Phone ?? (object)DBNull.Value),
                    new SqlParameter("@Address", dto.Address ?? (object)DBNull.Value),
                    new SqlParameter("@DepartmentID", dto.DepartmentID ?? (object)DBNull.Value),
                    new SqlParameter("@Position", dto.Position ?? (object)DBNull.Value),
                    new SqlParameter("@SpecializationID", dto.SpecializationID ?? (object)DBNull.Value),
                    new SqlParameter("@LicenseNumber", dto.LicenseNumber ?? (object)DBNull.Value),
                    new SqlParameter("@HireDate", dto.HireDate ?? (object)DBNull.Value),
                    new SqlParameter("@Salary", dto.Salary ?? (object)DBNull.Value),
                    new SqlParameter("@IsActive", dto.IsActive ?? (object)DBNull.Value)
                };

                var result = await _context.Database.ExecuteSqlRawAsync(
                    @"EXEC Update_Staff @StaffID, @FirstName, @MiddleName, @LastName, 
                      @Gender, @MobileNumber, @UserID, @PhoneNumber, @Address, 
                      @DepartmentID, @Position, @SpecializationID, @LicenseNumber, 
                      @HireDate, @Salary, @IsActive",
                    parameters);

                _logger.LogInformation("Staff update completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error updating staff ID {Id}: {Message}",
                    dto.StaffID, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating staff ID {Id}", dto.StaffID);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting staff ID: {Id}", id);

            try
            {
                var parameter = new SqlParameter("@StaffID", id);

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Delete_Staff @StaffID",
                    parameter);

                _logger.LogInformation("Delete operation completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                _logger.LogWarning(ex, "Staff not found: ID {Id}", id);
                throw new KeyNotFoundException($"Staff with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error deleting staff ID {Id}: {Message}",
                    id, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting staff ID {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<StaffSearchResultDto>> SearchAsync(
            string? searchTerm = null,
            int? departmentId = null,
            int? specializationId = null,
            int? roleId = null,
            bool isActive = true)
        {
            _logger.LogInformation("Searching staff with term: {Term}", searchTerm);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@SearchTerm", searchTerm ?? (object)DBNull.Value),
                    new SqlParameter("@DepartmentID", departmentId ?? (object)DBNull.Value),
                    new SqlParameter("@SpecializationID", specializationId ?? (object)DBNull.Value),
                    new SqlParameter("@RoleID", roleId ?? (object)DBNull.Value),
                    new SqlParameter("@IsActive", isActive)
                };

                var result = await _context.Set<StaffSearchResultDto>()
                    .FromSqlRaw(@"EXEC Search_Staff @SearchTerm, @DepartmentID, 
                                  @SpecializationID, @RoleID, @IsActive", parameters)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogInformation("Found {Count} staff for search", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching staff");
                throw;
            }
        }

        public async Task<IEnumerable<StaffResponseDto>> GetByDepartmentAsync(int departmentId)
        {
            _logger.LogDebug("Getting staff for department ID: {Id}", departmentId);

            try
            {
                var parameter = new SqlParameter("@DepartmentID", departmentId);

                var result = await _context.Set<StaffResponseDto>()
                    .FromSqlRaw("EXEC Get_Staff_ByDepartment @DepartmentID", parameter)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} staff for department {Id}",
                    result.Count, departmentId);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error getting staff by department: {Id}", departmentId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff by department: {Id}", departmentId);
                throw;
            }
        }

        public async Task<IEnumerable<StaffResponseDto>> GetBySpecializationAsync(int specializationId)
        {
            _logger.LogDebug("Getting staff for specialization ID: {Id}", specializationId);

            try
            {
                var parameter = new SqlParameter("@SpecializationID", specializationId);

                var result = await _context.Set<StaffResponseDto>()
                    .FromSqlRaw("EXEC Get_Staff_BySpecialization @SpecializationID", parameter)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} staff for specialization {Id}",
                    result.Count, specializationId);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error getting staff by specialization: {Id}", specializationId);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff by specialization: {Id}", specializationId);
                throw;
            }
        }

        public async Task<IEnumerable<DoctorStaffDto>> GetDoctorsAsync(
            int? departmentId = null,
            int? specializationId = null)
        {
            _logger.LogDebug("Getting doctors staff");

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@DepartmentID", departmentId ?? (object)DBNull.Value),
                    new SqlParameter("@SpecializationID", specializationId ?? (object)DBNull.Value)
                };

                var result = await _context.Set<DoctorStaffDto>()
                    .FromSqlRaw("EXEC Get_Doctors_Staff @DepartmentID, @SpecializationID", parameters)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} doctors", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctors staff");
                throw;
            }
        }

        public async Task<bool> ExistsAsync(int userId)
        {
            _logger.LogDebug("Checking if staff exists for user ID: {UserId}", userId);

            try
            {
                var exists = await _context.Staff
                    .AnyAsync(s => s.UserId == userId);

                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if staff exists for user ID: {UserId}", userId);
                throw;
            }
        }

        public async Task<string> GenerateCsvDataAsync()
        {
            var staff = await _context.Staff
                .AsNoTracking()
                .Include(s => s.Department)
                .Include(s => s.Specialization)
                .Include(s => s.User)
                .OrderBy(s => s.FullName)
                .ToListAsync();

            var csvBuilder = new StringBuilder();

            // Add headers
            csvBuilder.AppendLine("ID,FullName,Position,Department,Specialization,Email,Phone,Mobile,HireDate,Salary,Status");

            // Add data rows
            foreach (var s in staff)
            {
                var fullName = s.FullName?.Replace("\"", "\"\"") ?? "N/A";
                var position = s.Position?.Replace("\"", "\"\"") ?? "N/A";
                var deptName = s.Department?.DepartmentName?.Replace("\"", "\"\"") ?? "N/A";
                var specName = s.Specialization?.SpecializationName?.Replace("\"", "\"\"") ?? "N/A";

                csvBuilder.AppendLine(
                    $"{s.StaffID}," +
                    $"\"{fullName}\"," +
                    $"\"{position}\"," +
                    $"\"{deptName}\"," +
                    $"\"{specName}\"," +
                    $"\"{s.Email}\"," +
                    $"\"{s.Phone ?? "N/A"}\"," +
                    $"\"{s.MobileNumber ?? "N/A"}\"," +
                    $"\"{s.HireDate:yyyy-MM-dd}\"," +
                    $"\"{s.Salary?.ToString("N2") ?? "N/A"}\"," +
                    $"\"{(s.IsActive ? "Active" : "Inactive")}\""
                );
            }

            return csvBuilder.ToString();
        }
    }
}
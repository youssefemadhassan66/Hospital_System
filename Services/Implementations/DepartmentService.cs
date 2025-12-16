using System.Text;
using HIS_V3.Data;
using HIS_V3.Data.DTOs;
using HIS_V3.Models.CoreSystem;
using HIS_V3.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HIS_V3.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DepartmentService> _logger;

        public DepartmentService(ApplicationDbContext context, ILogger<DepartmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CreateAsync(CreateDepartmentDto dto)
        {
            _logger.LogInformation("Creating department: {Name} ({Code})", dto.DepartmentName, dto.DepartmentCode);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@DepartmentName", dto.DepartmentName),
                    new SqlParameter("@DepartmentCode", dto.DepartmentCode),
                    new SqlParameter("@ManagerID", dto.ManagerID ?? (object)DBNull.Value),
                    new SqlParameter("@IsActive", dto.IsActive)
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Add_Department @DepartmentName, @DepartmentCode, @ManagerID, @IsActive", 
                    parameters);

                // Get the newly created department ID
                var newId = await _context.Departments
                    .Where(d => d.DepartmentCode == dto.DepartmentCode)
                    .Select(d => d.DepartmentID)
                    .FirstOrDefaultAsync();

                _logger.LogInformation("Department created successfully: {Name} (ID: {Id})", 
                    dto.DepartmentName, newId);

                return newId;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error creating department: {Name} - {Message}", 
                    dto.DepartmentName, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating department: {Name}", 
                    dto.DepartmentName);
                throw;
            }
        }

   public async Task<DepartmentResponseDto> GetByIdAsync(int id)
{
    _logger.LogDebug("Getting department by ID: {Id}", id);

    try
    {
        // Get department with manager - calculate StaffCount in subquery
        var department = await _context.Departments
            .AsNoTracking()
            .Include(d => d.Manager)
            .Where(d => d.DepartmentID == id)
            .Select(d => new DepartmentResponseDto
            {
                DepartmentID = d.DepartmentID,
                DepartmentName = d.DepartmentName,
                DepartmentCode = d.DepartmentCode,
                ManagerID = d.ManagerID,
                ManagerName = d.Manager != null ? d.Manager.FullName : null,
                CreatedAt = d.CreatedAt,
                IsActive = d.IsActive,
                StaffCount = _context.Staff
                    .Where(s => s.DepartmentID == d.DepartmentID && s.IsActive)
                    .Count()
            })
            .FirstOrDefaultAsync();

        if (department == null)
        {
            _logger.LogWarning("Department not found with ID: {Id}", id);
            throw new KeyNotFoundException($"Department with ID {id} not found");
        }

        _logger.LogDebug("Found department: {Name} (ID: {Id})", 
            department.DepartmentName, department.DepartmentID);
        
        return department;
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "SQL Error getting department by ID: {Id} - {Message}", id, ex.Message);
        throw;
    }
    catch (KeyNotFoundException)
    {
        throw; 
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting department by ID: {Id} - {Message}", id, ex.Message);
        throw;
    }
}

        public async Task<IEnumerable<DepartmentResponseDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all departments");

            try
            {
                var result = await _context.Departments
                    .AsNoTracking()
                    .Include(d => d.Manager)
                    .OrderBy(d => d.DepartmentName)
                    .Select(d => new DepartmentResponseDto
                    {
                        DepartmentID = d.DepartmentID,
                        DepartmentName = d.DepartmentName,
                        DepartmentCode = d.DepartmentCode,
                        ManagerID = d.ManagerID,
                        ManagerName = d.Manager != null ? d.Manager.FullName : null,
                        CreatedAt = d.CreatedAt,
                        IsActive = d.IsActive,
                        StaffCount = d.Staff != null ? d.Staff.Count(s => s.IsActive) : 0
                    })
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} departments", result.Count);
                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error getting all departments: {Message}", ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all departments: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(UpdateDepartmentDto dto)
        {
            _logger.LogInformation("Updating department ID: {Id}", dto.DepartmentID);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@DepartmentID", dto.DepartmentID),
                    new SqlParameter("@DepartmentName", 
                        string.IsNullOrEmpty(dto.DepartmentName) ? 
                        (object)DBNull.Value : dto.DepartmentName),
                    new SqlParameter("@DepartmentCode", 
                        string.IsNullOrEmpty(dto.DepartmentCode) ? 
                        (object)DBNull.Value : dto.DepartmentCode),
                    new SqlParameter("@ManagerID", 
                        dto.ManagerID.HasValue ? dto.ManagerID.Value : (object)DBNull.Value),
                     new SqlParameter("@IsActive", dto.IsActive)
                };

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Update_Department @DepartmentID, @DepartmentName, @DepartmentCode, @ManagerID, @IsActive", 
                    parameters);

                _logger.LogInformation("Department update completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error updating department ID {Id}: {Message}", 
                    dto.DepartmentID, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating department ID {Id}", 
                    dto.DepartmentID);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting department ID: {Id}", id);

            try
            {
                var parameter = new SqlParameter("@DepartmentID", id);
                
                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Delete_Department @DepartmentID", 
                    parameter);

                _logger.LogInformation("Delete operation completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (SqlException ex) when (ex.Number == 50002) // Custom error for staff/wards assignment
            {
                _logger.LogWarning(ex, "Cannot delete department ID {Id}: Has active staff or wards assigned", id);
                throw new InvalidOperationException(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 50003) // Custom error for not found
            {
                _logger.LogWarning(ex, "Department not found: ID {Id}", id);
                throw new KeyNotFoundException($"Department with ID {id} not found.");
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL Error deleting department ID {Id}: {Message}", 
                    id, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting department ID {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<DepartmentSearchResultDto>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                _logger.LogWarning("Search attempted with empty term");
                return new List<DepartmentSearchResultDto>();
            }

            _logger.LogInformation("Searching departments with term: {Term}", searchTerm);

            try
            {
                // Since you don't have a Search_Departments stored procedure,
                // we'll implement it with LINQ
                var normalizedTerm = searchTerm.Trim().ToLower();
                
                var results = await _context.Departments
                    .AsNoTracking()
                    .Include(d => d.Manager)
                    .Where(d => 
                        d.DepartmentName.ToLower().Contains(normalizedTerm) ||
                        d.DepartmentCode.ToLower().Contains(normalizedTerm) ||
                        (d.Manager != null && d.Manager.FullName.ToLower().Contains(normalizedTerm)))
                    .OrderBy(d => d.DepartmentName)
                    .Select(d => new DepartmentSearchResultDto
                    {
                        DepartmentID = d.DepartmentID,
                        DepartmentName = d.DepartmentName,
                        DepartmentCode = d.DepartmentCode,
                        ManagerName = d.Manager != null ? d.Manager.FullName : null
                    })
                    .ToListAsync();

                _logger.LogInformation("Found {Count} departments for search term: {Term}", 
                    results.Count, searchTerm);
                
                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching departments with term: {Term}", searchTerm);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(string name, string code)
        {
            _logger.LogDebug("Checking if department exists: Name={Name}, Code={Code}", name, code);

            try
            {
                var exists = await _context.Departments
                    .AnyAsync(d => 
                        (d.DepartmentName == name && !string.IsNullOrEmpty(name)) ||
                        (d.DepartmentCode == code && !string.IsNullOrEmpty(code)));

                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if department exists");
                throw;
            }
        }

        public async Task<int> GetStaffCountAsync(int departmentId)
        {
            _logger.LogDebug("Getting staff count for department ID: {Id}", departmentId);

            try
            {
                var count = await _context.Staff
                    .Where(s => s.DepartmentID == departmentId && s.IsActive)
                    .CountAsync();

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff count for department ID: {Id}", departmentId);
                throw;
            }
        }

        public async Task<int> GetWardCountAsync(int departmentId)
        {
            _logger.LogDebug("Getting ward count for department ID: {Id}", departmentId);

            try
            {
                // Assuming you have a Wards table in your context
                var count = await _context.Wards
                    .Where(w => w.DepartmentId == departmentId)
                    .CountAsync();

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ward count for department ID: {Id}", departmentId);
                throw;
            }
        }

        public async Task<string> GenerateCsvDataAsync()
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Manager)
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            var csvBuilder = new StringBuilder();
            
            // Add headers
            csvBuilder.AppendLine("ID,Code,Name,Manager,ManagerID,StaffCount,Status,CreatedAt");
            
            // Add data rows
            foreach (var dept in departments)
            {
                var managerName = dept.Manager?.FullName?.Replace("\"", "\"\"") ?? "N/A";
                
                csvBuilder.AppendLine(
                    $"{dept.DepartmentID}," +
                    $"\"{dept.DepartmentCode}\"," +
                    $"\"{dept.DepartmentName}\"," +
                    $"\"{managerName}\"," +
                    $"\"{dept.ManagerID?.ToString() ?? "N/A"}\"," +
                    $"\"{dept.Staff?.Count(s => s.IsActive) ?? 0}\"," +
                    $"\"{(dept.IsActive ? "Active" : "Inactive")}\"," +
                    $"\"{dept.CreatedAt:yyyy-MM-dd HH:mm:ss}\""
                );
            }
            
            return csvBuilder.ToString();
        }

        public async Task<bool> AssignManagerAsync(int departmentId, int managerId)
        {
            _logger.LogInformation("Assigning manager {ManagerId} to department {DepartmentId}", 
                managerId, departmentId);

            try
            {
                var department = await _context.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentID == departmentId);

                if (department == null)
                {
                    throw new KeyNotFoundException($"Department with ID {departmentId} not found");
                }

                var manager = await _context.Staff
                    .FirstOrDefaultAsync(s => s.StaffID == managerId);

                if (manager == null)
                {
                    throw new KeyNotFoundException($"Staff member with ID {managerId} not found");
                }

                department.ManagerID = managerId;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Manager {ManagerName} assigned to department {DepartmentName}",
                    manager.FullName, department.DepartmentName);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning manager to department");
                throw;
            }
        }

        public async Task<bool> RemoveManagerAsync(int departmentId)
        {
            _logger.LogInformation("Removing manager from department {DepartmentId}", departmentId);

            try
            {
                var department = await _context.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentID == departmentId);

                if (department == null)
                {
                    throw new KeyNotFoundException($"Department with ID {departmentId} not found");
                }

                department.ManagerID = null;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Manager removed from department {DepartmentName}",
                    department.DepartmentName);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing manager from department");
                throw;
            }
        }

        public async Task<IEnumerable<DepartmentResponseDto>> GetActiveDepartmentsAsync()
        {
            _logger.LogDebug("Getting active departments");

            try
            {
                var result = await _context.Departments
                    .AsNoTracking()
                    .Include(d => d.Manager)
                    .Where(d => d.IsActive)
                    .OrderBy(d => d.DepartmentName)
                    .Select(d => new DepartmentResponseDto
                    {
                        DepartmentID = d.DepartmentID,
                        DepartmentName = d.DepartmentName,
                        DepartmentCode = d.DepartmentCode,
                        ManagerID = d.ManagerID,
                        ManagerName = d.Manager != null ? d.Manager.FullName : null,
                        CreatedAt = d.CreatedAt,
                        IsActive = d.IsActive,
                        StaffCount = d.Staff != null ? d.Staff.Count(s => s.IsActive) : 0
                    })
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} active departments", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active departments");
                throw;
            }
        }
    }
}
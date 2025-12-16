// Services/Implementations/SpecializationService.cs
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
    public class SpecializationService : ISpecializationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpecializationService> _logger;

        public SpecializationService(ApplicationDbContext context, ILogger<SpecializationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        
        public async Task<int> CreateAsync(CreateSpecializationDto dto)
        {
            _logger.LogInformation("Creating specialization: {Name}", dto.SpecializationName);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@SpeciName", dto.SpecializationName),
                    new SqlParameter("@speciCode", dto.SpecializationCode),
                    new SqlParameter("@SpeciDesc", string.IsNullOrEmpty(dto.Description) ?  (object)DBNull.Value : dto.Description)
                    
                };

                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Add_Specialization @SpeciName, @speciCode, @SpeciDesc", 
                    parameters);

              
                var newId = await _context.Specializations
                    .Where(s => s.SpecializationCode == dto.SpecializationCode)
                    .Select(s => s.SpecializationID)
                    .FirstOrDefaultAsync();

                _logger.LogInformation("Specialization created successfully: {Name} (ID: {Id})", 
                    dto.SpecializationName, newId);

                return newId;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error creating specialization: {Name} - {Message}", 
                    dto.SpecializationName, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating specialization: {Name}", 
                    dto.SpecializationName);
                throw;
            }
        }

        
        public async Task<SpecializationResponseDto> GetByIdAsync(int id)
{
    _logger.LogDebug("Getting specialization by ID: {Id}", id);

    try
    {
        // Option 1: Use stored procedure with manual mapping
        var parameter = new SqlParameter("@SpeciID", id);
        
        // Execute stored procedure and materialize results first
        var results = await _context.Specializations
            .FromSqlRaw("EXEC GetByID_Specializations @SpeciID", parameter)
            .AsNoTracking()
            .ToListAsync(); 

        var specializationEntity = results.FirstOrDefault();
        
        if (specializationEntity == null)
        {
            _logger.LogWarning("Specialization not found with ID: {Id}", id);
            throw new KeyNotFoundException($"Specialization with ID {id} not found");
        }

        
        var specialization = new SpecializationResponseDto
        {
            SpecializationID = specializationEntity.SpecializationID,
            SpecializationName = specializationEntity.SpecializationName,
            SpecializationCode = specializationEntity.SpecializationCode,
            Description = specializationEntity.Description,
            Degree = specializationEntity.Degree,
            CreatedAt = specializationEntity.CreatedAt,
            IsActive = specializationEntity.IsActive
        };

        _logger.LogDebug("Found specialization: {Name} (ID: {Id})", 
            specialization.SpecializationName, specialization.SpecializationID);
        
        return specialization;
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "SQL Error getting specialization by ID: {Id} - {Message}", id, ex.Message);
        throw;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting specialization by ID: {Id} - {Message}", id, ex.Message);
        throw;
    }
}


 public async Task<IEnumerable<SpecializationResponseDto>> GetAllAsync()
{
    _logger.LogDebug("Getting all specializations");

    try
    {
       
        _logger.LogDebug("Executing optimized query");
        
        var result = await _context.Specializations
            .AsNoTracking()  // Important: disable change tracking for read-only operations
            .OrderBy(s => s.SpecializationName)
            .Select(s => new SpecializationResponseDto
            {
                SpecializationID = s.SpecializationID,
                SpecializationName = s.SpecializationName,
                SpecializationCode = s.SpecializationCode,
                Description = s.Description,
                Degree = s.Degree,
                CreatedAt = s.CreatedAt,
                IsActive = s.IsActive
            })
            .ToListAsync();

        _logger.LogDebug("Retrieved {Count} specializations", result.Count);
        return result;
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "SQL Error getting all specializations: {Message}", ex.Message);
        throw;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting all specializations: {Message}", ex.Message);
        throw;
    }
} 
        public async Task<bool> UpdateAsync(UpdateSpecializationDto dto)
        {
            _logger.LogInformation("Updating specialization ID: {Id}", dto.SpecializationID);

            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@SpeciID", dto.SpecializationID),
                    new SqlParameter("@SpeciName", 
                        string.IsNullOrEmpty(dto.SpecializationName) ? 
                        (object)DBNull.Value : dto.SpecializationName),
                    new SqlParameter("@speciCode", 
                        string.IsNullOrEmpty(dto.SpecializationCode) ? 
                        (object)DBNull.Value : dto.SpecializationCode),
                    new SqlParameter("@SpeciDesc", 
                        string.IsNullOrEmpty(dto.Description) ? 
                        (object)DBNull.Value : dto.Description)
                };

                var result = await _context.Database.ExecuteSqlRawAsync(
                    "EXEC Update_Specialization @SpeciID, @SpeciName, @speciCode, @SpeciDesc", 
                    parameters);

                _logger.LogInformation("Specialization updated successfully: ID {Id}", 
                    dto.SpecializationID);

                return result > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error updating specialization ID {Id}: {Message}", 
                    dto.SpecializationID, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating specialization ID {Id}", 
                    dto.SpecializationID);
                throw;
            }
        }

     
public async Task<bool> DeleteAsync(int id)
{
    _logger.LogInformation("Deleting specialization ID: {Id}", id);

    try
    {
        var parameter = new SqlParameter("@SpeciID", id);
        
        // Execute the stored procedure
        var result = await _context.Database.ExecuteSqlRawAsync(
            "EXEC Delete_Specialization @SpeciID", 
            parameter);

        _logger.LogInformation("Delete operation completed. Rows affected: {Result}", result);
        
        // Check if deletion was successful by verifying the record no longer exists
        var stillExists = await _context.Specializations
            .AnyAsync(s => s.SpecializationID == id);
        
        // Return true if the record was deleted (no longer exists)
        return !stillExists;
    }
    catch (SqlException ex) when (ex.Number == 50003) // Custom error for staff assignment
    {
        _logger.LogWarning(ex, "Cannot delete specialization ID {Id}: Has active staff assigned", id);
        throw new InvalidOperationException($"Cannot delete specialization. It has active staff assigned.");
    }
    catch (SqlException ex) when (ex.Number == 50002) // Custom error for not found
    {
        _logger.LogWarning(ex, "Specialization not found: ID {Id}", id);
        throw new KeyNotFoundException($"Specialization with ID {id} not found.");
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "SQL Error deleting specialization ID {Id}: {Message}", 
            id, ex.Message);
        throw;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Unexpected error deleting specialization ID {Id}", id);
        throw;
    }
}

      
   // Fixed SearchAsync method for SpecializationService.cs
public async Task<IEnumerable<SpecializationSearchResultDto>> SearchAsync(string searchTerm)
{
    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        _logger.LogWarning("Search attempted with empty term");
        return new List<SpecializationSearchResultDto>();
    }

    _logger.LogInformation("Searching specializations with term: {Term}", searchTerm);

    try
    {
        var parameter = new SqlParameter("@SearchTerm", searchTerm.Trim());
        
        // Execute stored procedure and get results
        var results = await _context.Specializations
            .FromSqlRaw("EXEC Search_Specializations @SearchTerm", parameter)
            .AsNoTracking()
            .Select(s => new SpecializationSearchResultDto
            {
                SpecializationID = s.SpecializationID,
                SpecializationName = s.SpecializationName,
                SpecializationCode = s.SpecializationCode
            })
            .ToListAsync();

        _logger.LogInformation("Found {Count} specializations for search term: {Term}", 
            results.Count, searchTerm);
        
        return results;
    }
    catch (SqlException ex) when (ex.Number == 50004)
    {
        _logger.LogWarning(ex, "Invalid search term: {Term}", searchTerm);
        throw new ArgumentException(ex.Message);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error searching specializations with term: {Term}", searchTerm);
        throw;
    }
}



        // EXISTS - Implements interface method
        public async Task<bool> ExistsAsync(string name, string code)
        {
            _logger.LogDebug("Checking if specialization exists: Name={Name}, Code={Code}", name, code);

            try
            {
                var exists = await _context.Specializations
                    .AnyAsync(s => 
                        (s.SpecializationName == name && !string.IsNullOrEmpty(name)) ||
                        (s.SpecializationCode == code && !string.IsNullOrEmpty(code)));

                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if specialization exists");
                throw;
            }
        }

      
        public async Task<int> GetStaffCountAsync(int specializationId)
        {
            _logger.LogDebug("Getting staff count for specialization ID: {Id}", specializationId);

            try
            {
                var count = await _context.Staff
                    .Where(s => s.SpecializationID == specializationId && s.IsActive)
                    .CountAsync();

                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting staff count for specialization ID: {Id}", specializationId);
                throw;
            }
        }
    public async Task<string> GenerateCsvDataAsync()
{
    var specializations = await _context.Specializations
        .AsNoTracking()
        .OrderBy(s => s.SpecializationName)
        .ToListAsync();

    // Create CSV content
    var csvBuilder = new StringBuilder();
    
    // Add headers
    csvBuilder.AppendLine("ID,Code,Name,Description,Degree,Status,CreatedAt");
    
    // Add data rows
    foreach (var spec in specializations)
    {
        var description = spec.Description?.Replace("\"", "\"\"") ?? "";
        var degree = spec.Degree?.Replace("\"", "\"\"") ?? "";
        
        csvBuilder.AppendLine(
            $"{spec.SpecializationID}," +
            $"\"{spec.SpecializationCode}\"," +
            $"\"{spec.SpecializationName}\"," +
            $"\"{description}\"," +
            $"\"{degree}\"," +
            $"\"{(spec.IsActive ? "Active" : "Inactive")}\"," +
            $"\"{spec.CreatedAt:yyyy-MM-dd HH:mm:ss}\""
        );
    }
    
    return csvBuilder.ToString();
}

        Task<IEnumerable<SpecializationSearchResultDto>> ISpecializationService.SearchAsync(string searchTerm)
        {
            throw new NotImplementedException();
        }
    }
}
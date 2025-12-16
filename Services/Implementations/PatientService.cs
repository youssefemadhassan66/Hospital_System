using System.Text;
using HIS_V3.Data;
using HIS_V3.Data.DTOs;
using HIS_V3.Models.PatientManagement;
using HIS_V3.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HIS_V3.Services.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PatientService> _logger;

        public PatientService(ApplicationDbContext context, ILogger<PatientService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CreateAsync(CreatePatientDto dto)
        {
            _logger.LogInformation("Creating patient: {FirstName} {LastName} ({NationalID})", 
                dto.FirstName, dto.LastName, dto.NationalID);

            try
            {
                
                var mrn = $"MRN-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper()}";

                var patient = new Patient
                {
                    MRN = mrn,
                    NationalID = dto.NationalID,
                    FirstName = dto.FirstName,
                    MiddleName = dto.MiddleName,
                    LastName = dto.LastName,
                    Gender = dto.Gender,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                    DateOfBirth = dto.DateOfBirth,
                    BloodType = dto.BloodType,
                    MobileNumber = dto.MobileNumber,
                    Address = dto.Address,
                    City = dto.City,
                    Country = dto.Country,
                    EmergencyContactName = dto.EmergencyContactName,
                    EmergencyContactPhone = dto.EmergencyContactPhone,
                    Allergies = dto.Allergies,
                    MaritalStatus = dto.MaritalStatus,
                    IsActive = dto.IsActive,
                    CreatedAt = DateTime.Now
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Patient created successfully: {FirstName} {LastName} (ID: {Id})",
                    dto.FirstName, dto.LastName, patient.PatientID);

                return patient.PatientID;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error creating patient: {FirstName} {LastName} - {Message}",
                    dto.FirstName, dto.LastName, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating patient: {FirstName} {LastName}",
                    dto.FirstName, dto.LastName);
                throw;
            }
        }

        public async Task<PatientResponseDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting patient by ID: {Id}", id);

            try
            {
                var patient = await _context.Patients
                    .AsNoTracking()
                    .Where(p => p.PatientID == id)
                    .Select(p => new PatientResponseDto
                    {
                        PatientID = p.PatientID,
                        MRN = p.MRN,
                        NationalID = p.NationalID,
                        FirstName = p.FirstName,
                        MiddleName = p.MiddleName,
                        LastName = p.LastName,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        BloodType = p.BloodType,
                        PhoneNumber = p.PhoneNumber,
                        MobileNumber = p.MobileNumber,
                        Email = p.Email,
                        Address = p.Address,
                        City = p.City,
                        Country = p.Country,
                        EmergencyContactName = p.EmergencyContactName,
                        EmergencyContactPhone = p.EmergencyContactPhone,
                        Allergies = p.Allergies,
                        MaritalStatus = p.MaritalStatus,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt ?? DateTime.Now
                    })
                    .FirstOrDefaultAsync();

                if (patient == null)
                {
                    _logger.LogWarning("Patient not found with ID: {Id}", id);
                    throw new KeyNotFoundException($"Patient with ID {id} not found");
                }

                _logger.LogDebug("Found patient: {FullName} (ID: {Id})",
                    patient.FullName, patient.PatientID);

                return patient;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patient by ID: {Id} - {Message}", id, ex.Message);
                throw;
            }
        }

        public async Task<PatientResponseDto> GetByMRNAsync(string mrn)
        {
            _logger.LogDebug("Getting patient by MRN: {MRN}", mrn);

            try
            {
                var patient = await _context.Patients
                    .AsNoTracking()
                    .Where(p => p.MRN == mrn)
                    .Select(p => new PatientResponseDto
                    {
                        PatientID = p.PatientID,
                        MRN = p.MRN,
                        NationalID = p.NationalID,
                        FirstName = p.FirstName,
                        MiddleName = p.MiddleName,
                        LastName = p.LastName,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        BloodType = p.BloodType,
                        PhoneNumber = p.PhoneNumber,
                        MobileNumber = p.MobileNumber,
                        Email = p.Email,
                        Address = p.Address,
                        City = p.City,
                        Country = p.Country,
                        EmergencyContactName = p.EmergencyContactName,
                        EmergencyContactPhone = p.EmergencyContactPhone,
                        Allergies = p.Allergies,
                        MaritalStatus = p.MaritalStatus,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt ?? DateTime.Now
                    })
                    .FirstOrDefaultAsync();

                if (patient == null)
                {
                    _logger.LogWarning("Patient not found with MRN: {MRN}", mrn);
                    throw new KeyNotFoundException($"Patient with MRN {mrn} not found");
                }

                return patient;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patient by MRN: {MRN} - {Message}", mrn, ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<PatientResponseDto>> GetAllAsync(bool? isActive = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            _logger.LogDebug("Getting all patients - Active: {IsActive}, StartDate: {StartDate}, EndDate: {EndDate}",
                isActive, startDate, endDate);

            try
            {
                var query = _context.Patients.AsNoTracking();

                // Apply IsActive filter
                if (isActive.HasValue)
                {
                    query = query.Where(p => p.IsActive == isActive.Value);
                }

                // Apply date range filter on CreatedAt
                if (startDate.HasValue)
                {
                    query = query.Where(p => p.CreatedAt >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(p => p.CreatedAt <= endDate.Value);
                }

                var result = await query
                    .Select(p => new PatientResponseDto
                    {
                        PatientID = p.PatientID,
                        MRN = p.MRN,
                        NationalID = p.NationalID,
                        FirstName = p.FirstName,
                        MiddleName = p.MiddleName,
                        LastName = p.LastName,
                        DateOfBirth = p.DateOfBirth,
                        Gender = p.Gender,
                        BloodType = p.BloodType,
                        PhoneNumber = p.PhoneNumber,
                        MobileNumber = p.MobileNumber,
                        Email = p.Email,
                        Address = p.Address,
                        City = p.City,
                        Country = p.Country,
                        EmergencyContactName = p.EmergencyContactName,
                        EmergencyContactPhone = p.EmergencyContactPhone,
                        Allergies = p.Allergies,
                        MaritalStatus = p.MaritalStatus,
                        IsActive = p.IsActive,
                        CreatedAt = p.CreatedAt ?? DateTime.Now
                    })
                    .ToListAsync();

                _logger.LogDebug("Retrieved {Count} patients", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all patients: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> UpdateAsync(UpdatePatientDto dto)
        {
            _logger.LogInformation("Updating patient ID: {Id}", dto.PatientID);

            try
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.PatientID == dto.PatientID);

                if (patient == null)
                {
                    _logger.LogWarning("Patient not found for update: {Id}", dto.PatientID);
                    return false;
                }

                // Update only provided fields
                if (dto.NationalID != null) patient.NationalID = dto.NationalID;
                if (dto.FirstName != null) patient.FirstName = dto.FirstName;
                if (dto.MiddleName != null) patient.MiddleName = dto.MiddleName;
                if (dto.LastName != null) patient.LastName = dto.LastName;
                if (dto.Gender != null) patient.Gender = dto.Gender;
                if (dto.PhoneNumber != null) patient.PhoneNumber = dto.PhoneNumber;
                if (dto.Email != null) patient.Email = dto.Email;
                if (dto.DateOfBirth.HasValue) patient.DateOfBirth = dto.DateOfBirth.Value;
                if (dto.BloodType != null) patient.BloodType = dto.BloodType;
                if (dto.MobileNumber != null) patient.MobileNumber = dto.MobileNumber;
                if (dto.Address != null) patient.Address = dto.Address;
                if (dto.City != null) patient.City = dto.City;
                if (dto.Country != null) patient.Country = dto.Country;
                if (dto.EmergencyContactName != null) patient.EmergencyContactName = dto.EmergencyContactName;
                if (dto.EmergencyContactPhone != null) patient.EmergencyContactPhone = dto.EmergencyContactPhone;
                if (dto.Allergies != null) patient.Allergies = dto.Allergies;
                if (dto.MaritalStatus != null) patient.MaritalStatus = dto.MaritalStatus;
                if (dto.IsActive.HasValue) patient.IsActive = dto.IsActive.Value;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Patient update completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error updating patient ID {Id}: {Message}",
                    dto.PatientID, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating patient ID {Id}",
                    dto.PatientID);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting patient ID: {Id}", id);

            try
            {
                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.PatientID == id);

                if (patient == null)
                {
                    _logger.LogWarning("Patient not found for deletion: {Id}", id);
                    return false;
                }

                // Soft delete - set IsActive to false
                patient.IsActive = false;

                var result = await _context.SaveChangesAsync();

                _logger.LogInformation("Delete operation completed. Rows affected: {Result}", result);
                return result > 0;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error deleting patient ID {Id}: {Message}",
                    id, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting patient ID {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<PatientSearchResultDto>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                _logger.LogWarning("Search attempted with empty term");
                return new List<PatientSearchResultDto>();
            }

            _logger.LogInformation("Searching patients with term: {Term}", searchTerm);

            try
            {
                var searchLower = searchTerm.ToLower();

                var result = await _context.Patients
                    .AsNoTracking()
                    .Where(p => 
                        p.FirstName.ToLower().Contains(searchLower) ||
                        p.MiddleName != null && p.MiddleName.ToLower().Contains(searchLower) ||
                        p.LastName.ToLower().Contains(searchLower) ||
                        p.NationalID != null && p.NationalID.Contains(searchTerm) ||
                        p.MRN != null && p.MRN.Contains(searchTerm) ||
                        p.Email != null && p.Email.ToLower().Contains(searchLower) ||
                        p.PhoneNumber != null && p.PhoneNumber.Contains(searchTerm) ||
                        p.MobileNumber != null && p.MobileNumber.Contains(searchTerm))
                    .Select(p => new PatientSearchResultDto
                    {
                        PatientID = p.PatientID,
                        MRN = p.MRN,
                        NationalID = p.NationalID,
                        FullName = (p.FirstName + " " + (p.MiddleName ?? "") + " " + p.LastName).Replace("  ", " ").Trim(),
                        PhoneNumber = p.PhoneNumber,
                        Email = p.Email,
                        DateOfBirth = p.DateOfBirth,
                        Age = DateTime.Now.Year - p.DateOfBirth.Year,
                        Gender = p.Gender,
                        BloodType = p.BloodType
                    })
                    .ToListAsync();

                _logger.LogInformation("Found {Count} patients for search term: {Term}",
                    result.Count, searchTerm);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching patients with term: {Term}", searchTerm);
                throw;
            }
        }

        public async Task<bool> ExistsByNationalIDAsync(string nationalId, int? excludePatientId = null)
        {
            _logger.LogDebug("Checking if patient exists with National ID: {NationalID}", nationalId);

            try
            {
                var query = _context.Patients.Where(p => p.NationalID == nationalId);

                if (excludePatientId.HasValue)
                {
                    query = query.Where(p => p.PatientID != excludePatientId.Value);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if patient exists by National ID");
                throw;
            }
        }

        public async Task<bool> ExistsByEmailAsync(string email, int? excludePatientId = null)
        {
            _logger.LogDebug("Checking if patient exists with Email: {Email}", email);

            try
            {
                var query = _context.Patients.Where(p => p.Email == email);

                if (excludePatientId.HasValue)
                {
                    query = query.Where(p => p.PatientID != excludePatientId.Value);
                }

                return await query.AnyAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if patient exists by Email");
                throw;
            }
        }

        public async Task<string> GenerateCsvDataAsync()
        {
            var patients = await _context.Patients
                .AsNoTracking()
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();

            var csvBuilder = new StringBuilder();

            // Add headers
            csvBuilder.AppendLine("PatientID,MRN,NationalID,FirstName,MiddleName,LastName,DateOfBirth,Age,Gender,BloodType," +
                                 "PhoneNumber,MobileNumber,Email,Address,City,Country,EmergencyContact,EmergencyPhone," +
                                 "Allergies,MaritalStatus,Status,CreatedAt");

            // Add data rows
            foreach (var patient in patients)
            {
                var age = DateTime.Now.Year - patient.DateOfBirth.Year;
                var middleName = patient.MiddleName?.Replace("\"", "\"\"") ?? "";
                var emergencyContact = patient.EmergencyContactName?.Replace("\"", "\"\"") ?? "N/A";
                var emergencyPhone = patient.EmergencyContactPhone?.Replace("\"", "\"\"") ?? "N/A";
                var allergies = patient.Allergies?.Replace("\"", "\"\"") ?? "None";
                var maritalStatus = patient.MaritalStatus?.Replace("\"", "\"\"") ?? "N/A";

                csvBuilder.AppendLine(
                    $"{patient.PatientID}," +
                    $"\"{patient.MRN}\"," +
                    $"\"{patient.NationalID}\"," +
                    $"\"{patient.FirstName}\"," +
                    $"\"{middleName}\"," +
                    $"\"{patient.LastName}\"," +
                    $"\"{patient.DateOfBirth:yyyy-MM-dd}\"," +
                    $"\"{age}\"," +
                    $"\"{patient.Gender}\"," +
                    $"\"{patient.BloodType}\"," +
                    $"\"{patient.PhoneNumber}\"," +
                    $"\"{patient.MobileNumber}\"," +
                    $"\"{patient.Email}\"," +
                    $"\"{patient.Address.Replace("\"", "\"\"")}\"," +
                    $"\"{patient.City}\"," +
                    $"\"{patient.Country}\"," +
                    $"\"{emergencyContact}\"," +
                    $"\"{emergencyPhone}\"," +
                    $"\"{allergies}\"," +
                    $"\"{maritalStatus}\"," +
                    $"\"{(patient.IsActive ? "Active" : "Inactive")}\"," +
                    $"\"{patient.CreatedAt:yyyy-MM-dd HH:mm:ss}\""
                );
            }

            return csvBuilder.ToString();
        }

        public async Task<IEnumerable<PatientResponseDto>> GetActivePatientAsync()
        {
            _logger.LogDebug("Getting active patients");

            try
            {
                return await GetAllAsync(isActive: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active patients");
                throw;
            }
        }

        public async Task<int> GetTotalPatientsCountAsync()
        {
            try
            {
                return await _context.Patients.CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting total patients count");
                throw;
            }
        }

        public async Task<int> GetActivePatientsCountAsync()
        {
            try
            {
                return await _context.Patients.Where(p => p.IsActive).CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active patients count");
                throw;
            }
        }

        public async Task<Dictionary<string, int>> GetPatientsByGenderAsync()
        {
            try
            {
                return await _context.Patients
                    .GroupBy(p => p.Gender)
                    .Select(g => new { Gender = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Gender, x => x.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patients by gender");
                throw;
            }
        }

        public async Task<Dictionary<string, int>> GetPatientsByBloodTypeAsync()
        {
            try
            {
                return await _context.Patients
                    .GroupBy(p => p.BloodType)
                    .Select(g => new { BloodType = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.BloodType, x => x.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patients by blood type");
                throw;
            }
        }
    }
}
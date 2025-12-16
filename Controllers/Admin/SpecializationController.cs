using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using HIS_V3.Services.Interfaces;
using HIS_V3.Data.DTOs;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System;
using Microsoft.Data.SqlClient;
using System.Text;

namespace HIS_V3.Controllers.Admin
{
    [Authorize(Roles = "Administrator")]
    public class SpecializationController : Controller
    {
        private readonly ISpecializationService _specializationService;
        private readonly ILogger<SpecializationController> _logger;

        public SpecializationController(
            ISpecializationService specializationService, 
            ILogger<SpecializationController> logger)
        {
            _specializationService = specializationService;
            _logger = logger;
        }

 public async Task<IActionResult> Index()
{
    try
    {
        _logger.LogInformation("Loading specializations page");
        var specializations = await _specializationService.GetAllAsync();
        _logger.LogInformation("Loaded {Count} specializations", specializations.Count());
        
        return View("~/Views/Admin/Specialization/Index.cshtml", specializations);
    }
    catch (SqlException ex)
    {
        _logger.LogError(ex, "Database error getting specializations: {Message}", ex.Message);
        TempData["ErrorMessage"] = $"Database error: {ex.Message}";
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting specializations: {Message}", ex.Message);
        TempData["ErrorMessage"] = $"Error loading specializations: {ex.Message}";
    }
    
    return View("~/Views/Admin/Specialization/Index.cshtml", new List<SpecializationResponseDto>());
}

    [HttpGet]
     public async Task<IActionResult> ExportCsv(){
    try
    {
        var csvData = await _specializationService.GenerateCsvDataAsync();
        var fileName = $"specializations_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
        
        return File(
            Encoding.UTF8.GetBytes(csvData),
            "text/csv",
            fileName
        );
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error exporting specializations to CSV");
        TempData["ErrorMessage"] = "Error exporting data. Please try again.";
        return RedirectToAction(nameof(Index));
    }
}

        public IActionResult Create()
        {
            // FIXED: Changed Admin_Specialization to Admin/Specialization
            return View("~/Views/Admin/Specialization/Create.cshtml", new CreateSpecializationDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSpecializationDto dto)
        {
            if (!ModelState.IsValid)
            {
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Create.cshtml", dto);
            }

            try
            {
                var exists = await _specializationService.ExistsAsync(dto.SpecializationName, dto.SpecializationCode);
                
                if (exists)
                {
                    ModelState.AddModelError("", "Specialization with this name or code already exists.");
                    // FIXED: Changed Admin_Specialization to Admin/Specialization
                    return View("~/Views/Admin/Specialization/Create.cshtml", dto);
                }

                var id = await _specializationService.CreateAsync(dto);
                
                if (id > 0)
                {
                    TempData["SuccessMessage"] = $"Specialization '{dto.SpecializationName}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                ModelState.AddModelError("", "Failed to create specialization.");
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Create.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating specialization: {Name}", dto.SpecializationName);
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Create.cshtml", dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var specialization = await _specializationService.GetByIdAsync(id);
                
                if (specialization == null)
                {
                    TempData["ErrorMessage"] = "Specialization not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdateSpecializationDto
                {
                    SpecializationID = specialization.SpecializationID,
                    SpecializationName = specialization.SpecializationName,
                    SpecializationCode = specialization.SpecializationCode,
                    Description = specialization.Description
                };

                ViewBag.CurrentSpecialization = specialization;
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Edit.cshtml", dto);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Specialization not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting specialization: {Id}", id);
                TempData["ErrorMessage"] = "Error loading specialization.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSpecializationDto dto)
        {
            if (id != dto.SpecializationID)
            {
                TempData["ErrorMessage"] = "Invalid specialization ID.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    var specialization = await _specializationService.GetByIdAsync(id);
                    ViewBag.CurrentSpecialization = specialization;
                }
                catch { }
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Edit.cshtml", dto);
            }

            try
            {
                var result = await _specializationService.UpdateAsync(dto);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "Specialization updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["ErrorMessage"] = "Failed to update specialization.";
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Edit.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating specialization: {Id}", id);
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                
                try
                {
                    var specialization = await _specializationService.GetByIdAsync(id);
                    ViewBag.CurrentSpecialization = specialization;
                }
                catch { }
                
                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Edit.cshtml", dto);
            }
        }

      [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    try
    {
        var specialization = await _specializationService.GetByIdAsync(id);
        if (specialization == null)
        {
            TempData["ErrorMessage"] = "Specialization not found.";
            return RedirectToAction(nameof(Index));
        }

        // Note: The staff count check is now done inside DeleteAsync
        var result = await _specializationService.DeleteAsync(id);
        
        if (result)
        {
            TempData["SuccessMessage"] = $"Specialization '{specialization.SpecializationName}' deleted successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = "Specialization could not be deleted.";
        }
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("staff assigned"))
    {
        _logger.LogWarning(ex, "Cannot delete specialization with staff assigned: {Id}", id);
        TempData["ErrorMessage"] = ex.Message;
    }
    catch (KeyNotFoundException ex)
    {
        _logger.LogWarning(ex, "Specialization not found for deletion: {Id}", id);
        TempData["ErrorMessage"] = ex.Message;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error deleting specialization: {Id}", id);
        TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
    }
    
    return RedirectToAction(nameof(Index));
}

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var specialization = await _specializationService.GetByIdAsync(id);
                
                if (specialization == null)
                {
                    TempData["ErrorMessage"] = "Specialization not found.";
                    return RedirectToAction(nameof(Index));
                }

                // FIXED: Changed Admin_Specialization to Admin/Specialization
                return View("~/Views/Admin/Specialization/Details.cshtml", specialization);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting specialization details: {Id}", id);
                TempData["ErrorMessage"] = "Error loading specialization details.";
                return RedirectToAction(nameof(Index));
            }
        }
public async Task<IActionResult> Search(string searchTerm)
{
    if (string.IsNullOrWhiteSpace(searchTerm))
    {
        return RedirectToAction(nameof(Index));
    }

    try
    {
        _logger.LogInformation("Searching specializations with term: {Term}", searchTerm);
        
        // Call the search service
        var searchResults = await _specializationService.SearchAsync(searchTerm);
        
        // Convert search results to full SpecializationResponseDto
        var results = new List<SpecializationResponseDto>();
        
        foreach (var searchResult in searchResults)
        {
            try
            {
                // Get full specialization details for each search result
                var fullSpecialization = await _specializationService.GetByIdAsync(searchResult.SpecializationID);
                if (fullSpecialization != null)
                {
                    results.Add(fullSpecialization);
                }
            }
            catch (Exception ex)
            {
                // Log warning but continue processing other results
                _logger.LogWarning(ex, "Error getting full details for specialization ID: {Id}", 
                    searchResult.SpecializationID);
                // Continue to next result instead of failing entire search
            }
        }
        
        ViewBag.SearchTerm = searchTerm;
        _logger.LogInformation("Found {Count} specializations for search term: {Term}", 
            results.Count, searchTerm);
        
        return View("~/Views/Admin/Specialization/Index.cshtml", results);
    }
    catch (ArgumentException ex)
    {
        // Handle validation errors from stored procedure
        _logger.LogWarning(ex, "Invalid search term: {Term}", searchTerm);
        TempData["ErrorMessage"] = ex.Message;
        return RedirectToAction(nameof(Index));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error searching specializations: {Term} - {Message}", searchTerm, ex.Message);
        TempData["ErrorMessage"] = "Error searching specializations. Please try again.";
        return RedirectToAction(nameof(Index));
    }
}
    }
}
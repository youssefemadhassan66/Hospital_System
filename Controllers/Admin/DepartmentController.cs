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
    [Route("Admin/[controller]")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(
            IDepartmentService departmentService, 
            ILogger<DepartmentController> logger)
        {
            _departmentService = departmentService;
            _logger = logger;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Loading departments page");
                var departments = await _departmentService.GetAllAsync();
                _logger.LogInformation("Loaded {Count} departments", departments.Count());
                
                return View("~/Views/Admin/Department/Index.cshtml", departments);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error getting departments: {Message}", ex.Message);
                TempData["ErrorMessage"] = $"Database error: {ex.Message}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting departments: {Message}", ex.Message);
                TempData["ErrorMessage"] = $"Error loading departments: {ex.Message}";
            }
            
            return View("~/Views/Admin/Department/Index.cshtml", new List<DepartmentResponseDto>());
        }

        [HttpGet]
        [Route("ExportCsv")]
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var csvData = await _departmentService.GenerateCsvDataAsync();
                var fileName = $"departments_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                
                return File(
                    Encoding.UTF8.GetBytes(csvData),
                    "text/csv",
                    fileName
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting departments to CSV");
                TempData["ErrorMessage"] = "Error exporting data. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Department/Create.cshtml", new CreateDepartmentDto());
        }

        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDepartmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Department/Create.cshtml", dto);
            }

            try
            {
                var exists = await _departmentService.ExistsAsync(dto.DepartmentName, dto.DepartmentCode);
                
                if (exists)
                {
                    ModelState.AddModelError("", "Department with this name or code already exists.");
                    return View("~/Views/Admin/Department/Create.cshtml", dto);
                }

                var id = await _departmentService.CreateAsync(dto);
                
                if (id > 0)
                {
                    TempData["SuccessMessage"] = $"Department '{dto.DepartmentName}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                ModelState.AddModelError("", "Failed to create department.");
                return View("~/Views/Admin/Department/Create.cshtml", dto);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error creating department: {Name}", dto.DepartmentName);
                ModelState.AddModelError("", $"Database error: {ex.Message}");
                return View("~/Views/Admin/Department/Create.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department: {Name}", dto.DepartmentName);
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                return View("~/Views/Admin/Department/Create.cshtml", dto);
            }
        }

        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var department = await _departmentService.GetByIdAsync(id);
                
                if (department == null)
                {
                    TempData["ErrorMessage"] = "Department not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdateDepartmentDto
                {
                    DepartmentID = department.DepartmentID,
                    DepartmentName = department.DepartmentName,
                    DepartmentCode = department.DepartmentCode,
                    ManagerID = department.ManagerID,
                    IsActive = department.IsActive
                };

                ViewBag.CurrentDepartment = department;
                return View("~/Views/Admin/Department/Edit.cshtml", dto);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting department: {Id}", id);
                TempData["ErrorMessage"] = "Error loading department.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateDepartmentDto dto)
        {
            if (id != dto.DepartmentID)
            {
                TempData["ErrorMessage"] = "Invalid department ID.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    var department = await _departmentService.GetByIdAsync(id);
                    ViewBag.CurrentDepartment = department;
                }
                catch { }
                return View("~/Views/Admin/Department/Edit.cshtml", dto);
            }

            try
            {
                var result = await _departmentService.UpdateAsync(dto);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "Department updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                
                TempData["ErrorMessage"] = "Failed to update department.";
                return View("~/Views/Admin/Department/Edit.cshtml", dto);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error updating department: {Id}", id);
                ModelState.AddModelError("", $"Database error: {ex.Message}");
                
                try
                {
                    var department = await _departmentService.GetByIdAsync(id);
                    ViewBag.CurrentDepartment = department;
                }
                catch { }
                
                return View("~/Views/Admin/Department/Edit.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department: {Id}", id);
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                
                try
                {
                    var department = await _departmentService.GetByIdAsync(id);
                    ViewBag.CurrentDepartment = department;
                }
                catch { }
                
                return View("~/Views/Admin/Department/Edit.cshtml", dto);
            }
        }

        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var department = await _departmentService.GetByIdAsync(id);
                if (department == null)
                {
                    TempData["ErrorMessage"] = "Department not found.";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _departmentService.DeleteAsync(id);
                
                if (result)
                {
                    TempData["SuccessMessage"] = $"Department '{department.DepartmentName}' deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Department could not be deleted.";
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("staff members") || ex.Message.Contains("wards"))
            {
                _logger.LogWarning(ex, "Cannot delete department with dependencies: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Department not found for deletion: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (SqlException ex) when (ex.Number == 50002)
            {
                _logger.LogWarning(ex, "Cannot delete department with dependencies: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                _logger.LogWarning(ex, "Department not found: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department: {Id}", id);
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
[Route("Details/{id}")]
public async Task<IActionResult> Details(int id)
{
    try
    {
        var department = await _departmentService.GetByIdAsync(id);
        
        if (department == null)
        {
            TempData["ErrorMessage"] = "Department not found.";
            return RedirectToAction(nameof(Index));
        }

        // Get additional statistics with error handling
        try
        {
            ViewBag.StaffCount = await _departmentService.GetStaffCountAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error getting staff count for department {Id}", id);
            ViewBag.StaffCount = department.StaffCount; // Use count from DTO
        }

        try
        {
            ViewBag.WardCount = await _departmentService.GetWardCountAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error getting ward count for department {Id}", id);
            ViewBag.WardCount = 0; // Default to 0 if error
        }

        return View("~/Views/Admin/Department/Details.cshtml", department);
    }
    catch (KeyNotFoundException)
    {
        TempData["ErrorMessage"] = "Department not found.";
        return RedirectToAction(nameof(Index));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting department details: {Id} - {Message}", id, ex.Message);
        TempData["ErrorMessage"] = $"Error loading department details: {ex.Message}";
        return RedirectToAction(nameof(Index));
    }
}


        [HttpGet]
        [Route("Search")]
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _logger.LogInformation("Searching departments with term: {Term}", searchTerm);
                
                var searchResults = await _departmentService.SearchAsync(searchTerm);
                var results = new List<DepartmentResponseDto>();
                
                foreach (var searchResult in searchResults)
                {
                    try
                    {
                        var fullDepartment = await _departmentService.GetByIdAsync(searchResult.DepartmentID);
                        if (fullDepartment != null)
                        {
                            results.Add(fullDepartment);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error getting full details for department ID: {Id}", 
                            searchResult.DepartmentID);
                    }
                }
                
                ViewBag.SearchTerm = searchTerm;
                _logger.LogInformation("Found {Count} departments for search term: {Term}", 
                    results.Count, searchTerm);
                
                return View("~/Views/Admin/Department/Index.cshtml", results);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid search term: {Term}", searchTerm);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching departments: {Term}", searchTerm);
                TempData["ErrorMessage"] = "Error searching departments. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("AssignManager/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignManager(int id, int managerId)
        {
            try
            {
                var result = await _departmentService.AssignManagerAsync(id, managerId);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "Manager assigned successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to assign manager.";
                }
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Department or manager not found");
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning manager to department: {Id}", id);
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [Route("RemoveManager/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveManager(int id)
        {
            try
            {
                var result = await _departmentService.RemoveManagerAsync(id);
                
                if (result)
                {
                    TempData["SuccessMessage"] = "Manager removed successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to remove manager.";
                }
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Department not found: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing manager from department: {Id}", id);
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Route("ActiveDepartments")]
        public async Task<IActionResult> ActiveDepartments()
        {
            try
            {
                var activeDepartments = await _departmentService.GetActiveDepartmentsAsync();
                ViewBag.IsActiveView = true;
                
                return View("~/Views/Admin/Department/Index.cshtml", activeDepartments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active departments");
                TempData["ErrorMessage"] = "Error loading active departments.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("ToggleStatus/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            try
            {
                var department = await _departmentService.GetByIdAsync(id);
                if (department == null)
                {
                    TempData["ErrorMessage"] = "Department not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdateDepartmentDto
                {
                    DepartmentID = department.DepartmentID,
                    DepartmentName = department.DepartmentName,
                    DepartmentCode = department.DepartmentCode,
                    ManagerID = department.ManagerID,
                    IsActive = !department.IsActive
                };

                var result = await _departmentService.UpdateAsync(dto);
                
                if (result)
                {
                    var status = dto.IsActive ? "activated" : "deactivated";
                    TempData["SuccessMessage"] = $"Department '{department.DepartmentName}' {status} successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update department status.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling department status: {Id}", id);
                TempData["ErrorMessage"] = $"Error updating status: {ex.Message}";
            }
            
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
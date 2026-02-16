using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using HIS_V3.Services.Interfaces;
using HIS_V3.Data.DTOs;
using System.Collections.Generic;
using System;
using Microsoft.Data.SqlClient;
using System.Text;

namespace HIS_V3.Controllers.Admin
{
    [Authorize(Roles = "Administrator,HR Manager")]
    [Route("Admin/[controller]")]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;
        private readonly IDepartmentService _departmentService;

        public StaffController(
            IStaffService staffService,
            IDepartmentService departmentService)
        {
            _staffService = staffService;
            _departmentService = departmentService;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var staff = await _staffService.GetAllAsync();
                
                // Get departments for filter dropdown
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                
                return View("~/Views/Admin/Staff/Index.cshtml", staff);
            }
            catch (SqlException ex)
            {
                TempData["ErrorMessage"] = $"Database error: {ex.Message}";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading staff: {ex.Message}";
            }

            return View("~/Views/Admin/Staff/Index.cshtml", new List<StaffResponseDto>());
        }

        [HttpGet]
        [Route("ExportCsv")]
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var csvData = await _staffService.GenerateCsvDataAsync();
                var fileName = $"staff_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                return File(
                    Encoding.UTF8.GetBytes(csvData),
                    "text/csv",
                    fileName
                );
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create()
        {
            try
            {
                // Get departments and specializations for dropdowns
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                
                return View("~/Views/Admin/Staff/Create.cshtml", new CreateStaffDto());
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading form data.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffDto dto)
        {
            if (!ModelState.IsValid)
            {
                try
                {
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }
                return View("~/Views/Admin/Staff/Create.cshtml", dto);
            }

            try
            {
                // Check if user already has a staff profile
                var exists = await _staffService.ExistsAsync(dto.UserId);
                if (exists)
                {
                    ModelState.AddModelError("UserId", "This user already has a staff profile.");
                    try
                    {
                        ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                    }
                    catch { }
                    return View("~/Views/Admin/Staff/Create.cshtml", dto);
                }

                var id = await _staffService.CreateAsync(dto);

                if (id > 0)
                {
                    TempData["SuccessMessage"] = $"Staff member '{dto.FirstName} {dto.LastName}' created successfully!";
                    return RedirectToAction(nameof(Details), new { id });
                }

                ModelState.AddModelError("", "Failed to create staff member.");
                try
                {
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }
                return View("~/Views/Admin/Staff/Create.cshtml", dto);
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError("", $"Database error: {ex.Message}");
                try
                {
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }
                return View("~/Views/Admin/Staff/Create.cshtml", dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                try
                {
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }
                return View("~/Views/Admin/Staff/Create.cshtml", dto);
            }
        }

        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var staff = await _staffService.GetByIdAsync(id);

                if (staff == null)
                {
                    TempData["ErrorMessage"] = "Staff member not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdateStaffDto
                {
                    StaffID = staff.StaffID,
                    FirstName = staff.FirstName,
                    MiddleName = staff.MiddleName,
                    LastName = staff.LastName,
                    Gender = staff.Gender,
                    Phone = staff.Phone,
                    MobileNumber = staff.MobileNumber,
                    Address = staff.Address,
                    DepartmentID = staff.DepartmentID,
                    SpecializationID = staff.SpecializationID,
                    Position = staff.Position,
                    LicenseNumber = staff.LicenseNumber,
                    HireDate = staff.HireDate,
                    Salary = staff.Salary,
                    IsActive = staff.IsActive,
                    UserId = staff.UserId
                };

                ViewBag.CurrentStaff = staff;
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                
                return View("~/Views/Admin/Staff/Edit.cshtml", dto);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Staff member not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading staff member.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateStaffDto dto)
        {
            if (id != dto.StaffID)
            {
                TempData["ErrorMessage"] = "Invalid staff ID.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    var staff = await _staffService.GetByIdAsync(id);
                    ViewBag.CurrentStaff = staff;
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }
                return View("~/Views/Admin/Staff/Edit.cshtml", dto);
            }

            try
            {
                var result = await _staffService.UpdateAsync(dto);

                if (result)
                {
                    TempData["SuccessMessage"] = "Staff member updated successfully!";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["ErrorMessage"] = "Failed to update staff member.";
                return View("~/Views/Admin/Staff/Edit.cshtml", dto);
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError("", $"Database error: {ex.Message}");

                try
                {
                    var staff = await _staffService.GetByIdAsync(id);
                    ViewBag.CurrentStaff = staff;
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }

                return View("~/Views/Admin/Staff/Edit.cshtml", dto);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");

                try
                {
                    var staff = await _staffService.GetByIdAsync(id);
                    ViewBag.CurrentStaff = staff;
                    ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                }
                catch { }

                return View("~/Views/Admin/Staff/Edit.cshtml", dto);
            }
        }

        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var staff = await _staffService.GetByIdAsync(id);
                if (staff == null)
                {
                    TempData["ErrorMessage"] = "Staff member not found.";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _staffService.DeleteAsync(id);

                if (result)
                {
                    TempData["SuccessMessage"] = $"Staff member '{staff.FullName}' has been deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Staff member could not be deleted.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (SqlException ex) when (ex.Number == 50003)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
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
                var staff = await _staffService.GetByIdAsync(id);

                if (staff == null)
                {
                    TempData["ErrorMessage"] = "Staff member not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Admin/Staff/Details.cshtml", staff);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Staff member not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading staff member details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("Search")]
        public async Task<IActionResult> Search(
            string searchTerm = null, 
            int? departmentId = null, 
            int? specializationId = null,
            int? roleId = null)
        {
            try
            {
                var searchResults = await _staffService.SearchAsync(
                    searchTerm, 
                    departmentId, 
                    specializationId, 
                    roleId);

                var results = new List<StaffResponseDto>();

                foreach (var searchResult in searchResults)
                {
                    try
                    {
                        var fullStaff = await _staffService.GetByIdAsync(searchResult.StaffID);
                        if (fullStaff != null)
                        {
                            results.Add(fullStaff);
                        }
                    }
                    catch (Exception)
                    {
                        // Skip this staff member if error occurs
                    }
                }

                ViewBag.SearchTerm = searchTerm;
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();

                return View("~/Views/Admin/Staff/Index.cshtml", results);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error searching staff. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("ByDepartment/{departmentId}")]
        public async Task<IActionResult> ByDepartment(int departmentId)
        {
            try
            {
                var staff = await _staffService.GetByDepartmentAsync(departmentId);
                var department = await _departmentService.GetByIdAsync(departmentId);
                
                ViewBag.DepartmentName = department.DepartmentName;
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();

                return View("~/Views/Admin/Staff/Index.cshtml", staff);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading staff by department.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("BySpecialization/{specializationId}")]
        public async Task<IActionResult> BySpecialization(int specializationId)
        {
            try
            {
                var staff = await _staffService.GetBySpecializationAsync(specializationId);
                
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();

                return View("~/Views/Admin/Staff/Index.cshtml", staff);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading staff by specialization.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("Doctors")]
        public async Task<IActionResult> Doctors(int? departmentId = null, int? specializationId = null)
        {
            try
            {
                var doctors = await _staffService.GetDoctorsAsync(departmentId, specializationId);
                
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();
                ViewBag.IsDoctorsView = true;

                return View("~/Views/Admin/Staff/Doctors.cshtml", doctors);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading doctors.";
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
                var staff = await _staffService.GetByIdAsync(id);
                if (staff == null)
                {
                    TempData["ErrorMessage"] = "Staff member not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdateStaffDto
                {
                    StaffID = staff.StaffID,
                    IsActive = !staff.IsActive
                };

                var result = await _staffService.UpdateAsync(dto);

                if (result)
                {
                    var status = dto.IsActive.Value ? "activated" : "deactivated";
                    TempData["SuccessMessage"] = $"Staff member '{staff.FullName}' {status} successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update staff status.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating status: {ex.Message}";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Route("ActiveStaff")]
        public async Task<IActionResult> ActiveStaff()
        {
            try
            {
                var activeStaff = await _staffService.GetAllAsync(isActive: true);
                
                ViewBag.IsActiveView = true;
                ViewBag.Departments = await _departmentService.GetActiveDepartmentsAsync();

                return View("~/Views/Admin/Staff/Index.cshtml", activeStaff);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading active staff.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}   
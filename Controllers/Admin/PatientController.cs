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
    [Authorize(Roles = "Administrator,Receptionist,Doctor,Nurse")]
    [Route("Admin/[controller]")]
    public class PatientController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly ILogger<PatientController> _logger;

        public PatientController(
            IPatientService patientService,
            ILogger<PatientController> logger)
        {
            _patientService = patientService;
            _logger = logger;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                _logger.LogInformation("Loading patients page");
                var patients = await _patientService.GetAllAsync();
                _logger.LogInformation("Loaded {Count} patients", patients.Count());

                // Get statistics for dashboard
                ViewBag.TotalPatients = await _patientService.GetTotalPatientsCountAsync();
                ViewBag.ActivePatients = await _patientService.GetActivePatientsCountAsync();

                return View("~/Views/Admin/Patient/Index.cshtml", patients);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error getting patients: {Message}", ex.Message);
                TempData["ErrorMessage"] = $"Database error: {ex.Message}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patients: {Message}", ex.Message);
                TempData["ErrorMessage"] = $"Error loading patients: {ex.Message}";
            }

            return View("~/Views/Admin/Patient/Index.cshtml", new List<PatientResponseDto>());
        }

        [HttpGet]
        [Route("ExportCsv")]
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var csvData = await _patientService.GenerateCsvDataAsync();
                var fileName = $"patients_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                return File(
                    Encoding.UTF8.GetBytes(csvData),
                    "text/csv",
                    fileName
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting patients to CSV");
                TempData["ErrorMessage"] = "Error exporting data. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Patient/Create.cshtml", new CreatePatientDto());
        }

        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePatientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Patient/Create.cshtml", dto);
            }

            try
            {
                // Check if patient with same National ID exists
                var existsByNationalId = await _patientService.ExistsByNationalIDAsync(dto.NationalID);
                if (existsByNationalId)
                {
                    ModelState.AddModelError("NationalID", "Patient with this National ID already exists.");
                    return View("~/Views/Admin/Patient/Create.cshtml", dto);
                }

                // Check if patient with same Email exists
                var existsByEmail = await _patientService.ExistsByEmailAsync(dto.Email);
                if (existsByEmail)
                {
                    ModelState.AddModelError("Email", "Patient with this email already exists.");
                    return View("~/Views/Admin/Patient/Create.cshtml", dto);
                }

                var id = await _patientService.CreateAsync(dto);

                if (id > 0)
                {
                    TempData["SuccessMessage"] = $"Patient '{dto.FirstName} {dto.LastName}' created successfully!";
                    return RedirectToAction(nameof(Details), new { id });
                }

                ModelState.AddModelError("", "Failed to create patient.");
                return View("~/Views/Admin/Patient/Create.cshtml", dto);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error creating patient: {Name}", $"{dto.FirstName} {dto.LastName}");
                ModelState.AddModelError("", $"Database error: {ex.Message}");
                return View("~/Views/Admin/Patient/Create.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating patient: {Name}", $"{dto.FirstName} {dto.LastName}");
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                return View("~/Views/Admin/Patient/Create.cshtml", dto);
            }
        }

        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var patient = await _patientService.GetByIdAsync(id);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdatePatientDto
                {
                    PatientID = patient.PatientID,
                    NationalID = patient.NationalID,
                    FirstName = patient.FirstName,
                    MiddleName = patient.MiddleName,
                    LastName = patient.LastName,
                    Gender = patient.Gender,
                    PhoneNumber = patient.PhoneNumber,
                    Email = patient.Email,
                    DateOfBirth = patient.DateOfBirth,
                    BloodType = patient.BloodType,
                    MobileNumber = patient.MobileNumber,
                    Address = patient.Address,
                    City = patient.City,
                    Country = patient.Country,
                    EmergencyContactName = patient.EmergencyContactName,
                    EmergencyContactPhone = patient.EmergencyContactPhone,
                    Allergies = patient.Allergies,
                    MaritalStatus = patient.MaritalStatus,
                    IsActive = patient.IsActive
                };

                ViewBag.CurrentPatient = patient;
                return View("~/Views/Admin/Patient/Edit.cshtml", dto);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patient: {Id}", id);
                TempData["ErrorMessage"] = "Error loading patient.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePatientDto dto)
        {
            if (id != dto.PatientID)
            {
                TempData["ErrorMessage"] = "Invalid patient ID.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    var patient = await _patientService.GetByIdAsync(id);
                    ViewBag.CurrentPatient = patient;
                }
                catch { }
                return View("~/Views/Admin/Patient/Edit.cshtml", dto);
            }

            try
            {
                // Check if National ID is being changed and if it already exists
                if (!string.IsNullOrEmpty(dto.NationalID))
                {
                    var existsByNationalId = await _patientService.ExistsByNationalIDAsync(dto.NationalID, id);
                    if (existsByNationalId)
                    {
                        ModelState.AddModelError("NationalID", "Another patient with this National ID already exists.");
                        try
                        {
                            var patient = await _patientService.GetByIdAsync(id);
                            ViewBag.CurrentPatient = patient;
                        }
                        catch { }
                        return View("~/Views/Admin/Patient/Edit.cshtml", dto);
                    }
                }

                // Check if Email is being changed and if it already exists
                if (!string.IsNullOrEmpty(dto.Email))
                {
                    var existsByEmail = await _patientService.ExistsByEmailAsync(dto.Email, id);
                    if (existsByEmail)
                    {
                        ModelState.AddModelError("Email", "Another patient with this email already exists.");
                        try
                        {
                            var patient = await _patientService.GetByIdAsync(id);
                            ViewBag.CurrentPatient = patient;
                        }
                        catch { }
                        return View("~/Views/Admin/Patient/Edit.cshtml", dto);
                    }
                }

                var result = await _patientService.UpdateAsync(dto);

                if (result)
                {
                    TempData["SuccessMessage"] = "Patient updated successfully!";
                    return RedirectToAction(nameof(Details), new { id });
                }

                TempData["ErrorMessage"] = "Failed to update patient.";
                return View("~/Views/Admin/Patient/Edit.cshtml", dto);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "SQL error updating patient: {Id}", id);
                ModelState.AddModelError("", $"Database error: {ex.Message}");

                try
                {
                    var patient = await _patientService.GetByIdAsync(id);
                    ViewBag.CurrentPatient = patient;
                }
                catch { }

                return View("~/Views/Admin/Patient/Edit.cshtml", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating patient: {Id}", id);
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");

                try
                {
                    var patient = await _patientService.GetByIdAsync(id);
                    ViewBag.CurrentPatient = patient;
                }
                catch { }

                return View("~/Views/Admin/Patient/Edit.cshtml", dto);
            }
        }

        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var patient = await _patientService.GetByIdAsync(id);
                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return RedirectToAction(nameof(Index));
                }

                var result = await _patientService.DeleteAsync(id);

                if (result)
                {
                    TempData["SuccessMessage"] = $"Patient '{patient.FullName}' has been deactivated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Patient could not be deleted.";
                }
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Cannot delete patient with dependencies: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Patient not found for deletion: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (SqlException ex) when (ex.Number == 50002 || ex.Number == 50003 || ex.Number == 50004 || ex.Number == 50005)
            {
                _logger.LogWarning(ex, "Cannot delete patient with dependencies: {Id}", id);
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting patient: {Id}", id);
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
                var patient = await _patientService.GetByIdAsync(id);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View("~/Views/Admin/Patient/Details.cshtml", patient);
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patient details: {Id} - {Message}", id, ex.Message);
                TempData["ErrorMessage"] = $"Error loading patient details: {ex.Message}";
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
                _logger.LogInformation("Searching patients with term: {Term}", searchTerm);

                var searchResults = await _patientService.SearchAsync(searchTerm);
                var results = new List<PatientResponseDto>();

                foreach (var searchResult in searchResults)
                {
                    try
                    {
                        var fullPatient = await _patientService.GetByIdAsync(searchResult.PatientID);
                        if (fullPatient != null)
                        {
                            results.Add(fullPatient);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error getting full details for patient ID: {Id}",
                            searchResult.PatientID);
                    }
                }

                ViewBag.SearchTerm = searchTerm;
                _logger.LogInformation("Found {Count} patients for search term: {Term}",
                    results.Count, searchTerm);

                return View("~/Views/Admin/Patient/Index.cshtml", results);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid search term: {Term}", searchTerm);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching patients: {Term}", searchTerm);
                TempData["ErrorMessage"] = "Error searching patients. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("ActivePatients")]
        public async Task<IActionResult> ActivePatients()
        {
            try
            {
                var activePatients = await _patientService.GetActivePatientAsync();
                ViewBag.IsActiveView = true;

                return View("~/Views/Admin/Patient/Index.cshtml", activePatients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active patients");
                TempData["ErrorMessage"] = "Error loading active patients.";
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
                var patient = await _patientService.GetByIdAsync(id);
                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new UpdatePatientDto
                {
                    PatientID = patient.PatientID,
                    IsActive = !patient.IsActive
                };

                var result = await _patientService.UpdateAsync(dto);

                if (result)
                {
                    var status = dto.IsActive.Value ? "activated" : "deactivated";
                    TempData["SuccessMessage"] = $"Patient '{patient.FullName}' {status} successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update patient status.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling patient status: {Id}", id);
                TempData["ErrorMessage"] = $"Error updating status: {ex.Message}";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        [Route("Statistics")]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                ViewBag.TotalPatients = await _patientService.GetTotalPatientsCountAsync();
                ViewBag.ActivePatients = await _patientService.GetActivePatientsCountAsync();
                ViewBag.PatientsByGender = await _patientService.GetPatientsByGenderAsync();
                ViewBag.PatientsByBloodType = await _patientService.GetPatientsByBloodTypeAsync();

                return View("~/Views/Admin/Patient/Statistics.cshtml");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading patient statistics");
                TempData["ErrorMessage"] = "Error loading statistics.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        [Route("GetByMRN/{mrn}")]
        public async Task<IActionResult> GetByMRN(string mrn)
        {
            try
            {
                var patient = await _patientService.GetByMRNAsync(mrn);
                return RedirectToAction(nameof(Details), new { id = patient.PatientID });
            }
            catch (KeyNotFoundException)
            {
                TempData["ErrorMessage"] = $"Patient with MRN '{mrn}' not found.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting patient by MRN: {MRN}", mrn);
                TempData["ErrorMessage"] = "Error finding patient.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
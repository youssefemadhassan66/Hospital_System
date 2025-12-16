#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using HIS_V3.Data;
using HIS_V3.Models.CoreSystem;
using HIS_V3.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HIS_V3.Areas.Identity.Pages.Account
{
    public class RegisterStaffDetailsModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RegisterStaffDetailsModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public RegisterStaffDetailsModel(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<RegisterStaffDetailsModel> logger,
            IEmailSender emailSender,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
            _emailSender = emailSender;
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public int UserId { get; set; }

        public List<Department> Departments { get; set; } = new();
        public List<Specialization> Specializations { get; set; } = new();

        public class InputModel
        {
            [Required]
            [StringLength(30, ErrorMessage = "The {0} must be at most {1} characters long.")]
            [Display(Name = "First Name")]
            public string FirstName { get; set; }

            [StringLength(50)]
            [Display(Name = "Middle Name")]
            public string MiddleName { get; set; }

            [Required]
            [StringLength(50, ErrorMessage = "The {0} must be at most {1} characters long.")]
            [Display(Name = "Last Name")]
            public string LastName { get; set; }

            [Required]
            [StringLength(10)]
            [Display(Name = "Gender")]
            public string Gender { get; set; }

            [StringLength(20)]
            [Display(Name = "Phone")]
            public string Phone { get; set; }

            [StringLength(20)]
            [Display(Name = "Mobile Number")]
            public string MobileNumber { get; set; }

            [Display(Name = "Department")]
            public int? DepartmentID { get; set; }

            [Display(Name = "Specialization")]
            public int? SpecializationID { get; set; }

            [Display(Name = "Staff Role")]
            public string StaffRole { get; set; }

            [StringLength(500)]
            [Display(Name = "Address")]
            public string Address { get; set; }
        }

        public async Task OnGetAsync(int userId)
        {
            UserId = userId;
            Departments = await _context.Departments.Where(d => d.IsActive).ToListAsync();
            Specializations = await _context.Specializations.Where(s => s.IsActive).ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync(int userId, string returnUrl = null)
        {
            UserId = userId;
            Departments = await _context.Departments.Where(d => d.IsActive).ToListAsync();
            Specializations = await _context.Specializations.Where(s => s.IsActive).ToListAsync();

            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                // Get the user
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null)
                {
                    return NotFound($"Unable to find user with ID '{userId}'.");
                }

                try
                {
                    // Create staff record
              var staff = new Staff
{
                    UserId = userId,
                    FirstName = Input.FirstName,
                    MiddleName = Input.MiddleName ?? string.Empty,
                    LastName = Input.LastName,
                    // FIX: Add FullName calculation
                    FullName = $"{Input.FirstName} {Input.MiddleName} {Input.LastName}".Trim(),
                    Gender = Input.Gender,
                    Phone = Input.Phone ?? string.Empty,
                    MobileNumber = Input.MobileNumber ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    Address = Input.Address ?? string.Empty,
                    DepartmentID = Input.DepartmentID,
                    SpecializationID = Input.SpecializationID,
                    Position = string.Empty,
                    LicenseNumber = string.Empty,
                    Certification = string.Empty,
                    Bio = string.Empty,
                    HireDate = DateTime.Now,
                    IsActive = true
                };
                    _context.Staff.Add(staff);
                    _logger.LogInformation("Saving staff: {@Staff}", new { staff.FirstName, staff.LastName, staff.Email, staff.UserId, staff.HireDate });
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Staff saved successfully for user {UserId}", userId);

                    // Assign staff role based on StaffRole selection
                    if (!string.IsNullOrEmpty(Input.StaffRole))
                    {
                        var roleResult = await _userManager.AddToRoleAsync(user, Input.StaffRole);
                        if (!roleResult.Succeeded)
                        {
                            foreach (var error in roleResult.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                            return Page();
                        }
                    }

                    _logger.LogInformation("User {UserId} completed staff registration with role {StaffRole}", userId, Input.StaffRole);

                    // Send confirmation email
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    var emailBody = $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.";
                    await _emailSender.SendEmailAsync(user.Email ?? string.Empty, "Confirm your email", emailBody);

                    // Sign in the user
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    return RedirectToPage("RegisterConfirmation", new { email = user.Email, returnUrl = returnUrl });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating staff record for user {UserId}. Details: {Message}", userId, ex.Message);
                    
                    // Log inner exception details
                    if (ex.InnerException != null)
                    {
                        _logger.LogError("Inner Exception: {InnerMessage}", ex.InnerException.Message);
                    }
                    
                    foreach (var kv in ModelState)
                    {
                        if (kv.Value.Errors.Any())
                        {
                            _logger.LogError("ModelState error for {Key}: {Errors}", kv.Key, string.Join(", ", kv.Value.Errors.Select(e => e.ErrorMessage)));
                        }
                    }
                    
                    string errorMessage = ex.InnerException?.Message ?? ex.Message;
                    ModelState.AddModelError(string.Empty, $"An error occurred while saving: {errorMessage}");
                    return Page();
                }
            }

            return Page();
        }
    }
}

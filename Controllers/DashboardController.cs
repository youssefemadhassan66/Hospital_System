using HIS_V3.Data;
using HIS_V3.Models.Identity;
using HIS_V3.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HIS_V3.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            ILogger<DashboardController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
            
            // Increase timeout for all queries in this controller
            _context.Database.SetCommandTimeout(300); // 5 minutes
        }

        // Main dashboard - redirects based on role
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault();

            return role switch
            {
                "Administrator" => RedirectToAction(nameof(AdminDashboard)),
                "Doctor" => RedirectToAction(nameof(DoctorDashboard)),
                "Nurse" => RedirectToAction(nameof(NurseDashboard)),
                "Receptionist" => RedirectToAction(nameof(ReceptionistDashboard)),
                _ => RedirectToAction(nameof(DefaultDashboard))
            };
        }

        // Administrator Dashboard - OPTIMIZED VERSION
        [Authorize(Roles = "Administrator")]
        [Route("Dashboard/Admin/Dashboard")]
        public async Task<IActionResult> AdminDashboard()
        { 
            try
            {
                var stopwatch = Stopwatch.StartNew();
                _logger.LogInformation("AdminDashboard started at {Time}", DateTime.Now);

                // Execute all COUNT queries in PARALLEL for better performance
                var totalUsersTask = _context.Users.CountAsync();
                var activeStaffTask = _context.Staff.CountAsync(s => s.IsActive);
                var totalPatientsTask = _context.Patients.CountAsync(p => p.IsActive);
                var totalSpecializationsTask = _context.Specializations.CountAsync(s => s.IsActive);
                
                // Wait for all parallel queries to complete
                await Task.WhenAll(totalUsersTask, activeStaffTask, totalPatientsTask, totalSpecializationsTask);

                _logger.LogInformation("Database queries completed in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);

                var viewModel = new AdminDashboardViewModel
                {
                    UserName = User.Identity?.Name ?? "Administrator",
                    Role = "Administrator",
                    TotalUsers = await totalUsersTask,
                    ActiveStaff = await activeStaffTask,
                    TotalPatients = await totalPatientsTask,
                    TodayAppointments = 0, // Placeholder - implement if needed
                    MonthlyRevenue = 0, // Placeholder - implement if needed
                    BedOccupancyRate = 0, // Placeholder - implement if needed
                    TotalSpecializations = await totalSpecializationsTask,
                    
                    RecentActivities = new List<ActivityLogViewModel>
                    {
                        new ActivityLogViewModel { 
                            Activity = "logged in", 
                            User = "Admin", 
                            Timestamp = DateTime.Now.AddMinutes(-5), 
                            Type = "Success" 
                        },
                        new ActivityLogViewModel { 
                            Activity = "accessed dashboard", 
                            User = User.Identity?.Name ?? "Admin", 
                            Timestamp = DateTime.Now.AddMinutes(-1), 
                            Type = "Success" 
                        }
                    },
                    
                    QuickActions = new List<QuickActionViewModel>
                    {
                        new QuickActionViewModel { 
                            Title = "Manage Specializations", 
                            Description = "Add/Edit medical specializations",
                            ActionUrl = "/Specialization/Index",
                            Icon = "fas fa-stethoscope",
                            Color = "primary"
                        },
                        new QuickActionViewModel { 
                            Title = "Add New User", 
                            Description = "Create new system user",
                            ActionUrl = "#", 
                            Icon = "fas fa-user-plus",
                            Color = "success"
                        },
                        new QuickActionViewModel { 
                            Title = "Add Staff Member", 
                            Description = "Register new hospital staff",
                            ActionUrl = "#", 
                            Icon = "fas fa-user-md",
                            Color = "info"
                        },
                        new QuickActionViewModel { 
                            Title = "View Reports", 
                            Description = "View system analytics",
                            ActionUrl = "#", 
                            Icon = "fas fa-chart-bar",
                            Color = "warning"
                        },
                        new QuickActionViewModel { 
                            Title = "System Settings", 
                            Description = "Configure system preferences",
                            ActionUrl = "#", 
                            Icon = "fas fa-cogs",
                            Color = "danger"
                        },
                        new QuickActionViewModel { 
                            Title = "Manage Roles", 
                            Description = "Configure user roles",
                            ActionUrl = "#", 
                            Icon = "fas fa-user-shield",
                            Color = "secondary"
                        }
                    }
                };

                stopwatch.Stop();
                _logger.LogInformation("AdminDashboard completed in {TotalMs}ms", stopwatch.ElapsedMilliseconds);

                return View("Admin/Dashboard", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading AdminDashboard");
                
                // Fallback: Return default dashboard instead of non-existent DashboardError
                return RedirectToAction("DefaultDashboard");
                
                // OR return a simple error message
                // return View("Error", new ErrorViewModel { 
                //     Message = "Dashboard is currently loading. Please try again in a moment.",
                //     RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier 
                // });
            }
        }

        // Administrator Dashboard - SIMPLIFIED VERSION (if parallel queries still timeout)
        [Authorize(Roles = "Administrator")]
        [Route("dashboard/admin/simple")]
        public async Task<IActionResult> AdminDashboardSimple()
        { 
            try
            {
                // Simplified version - only load essential data
                var viewModel = new AdminDashboardViewModel
                {
                    UserName = User.Identity?.Name ?? "Administrator",
                    Role = "Administrator",
                    TotalUsers = 0, // Skip loading for now
                    ActiveStaff = 0,
                    TotalPatients = 0,
                    TodayAppointments = 0,
                    MonthlyRevenue = 0,
                    BedOccupancyRate = 0,
                    TotalSpecializations = 0,
                    
                    RecentActivities = new List<ActivityLogViewModel>
                    {
                        new ActivityLogViewModel { 
                            Activity = "Dashboard loaded in simplified mode", 
                            User = "System", 
                            Timestamp = DateTime.Now, 
                            Type = "Info" 
                        }
                    },
                    
                    QuickActions = new List<QuickActionViewModel>
                    {
                        new QuickActionViewModel { 
                            Title = "Manage Specializations", 
                            Description = "Add/Edit medical specializations",
                            ActionUrl = "/Specialization/Index",
                            Icon = "fas fa-stethoscope",
                            Color = "primary"
                        },
                        new QuickActionViewModel { 
                            Title = "Load Full Dashboard", 
                            Description = "Try loading complete dashboard",
                            ActionUrl = Url.Action("AdminDashboard"), 
                            Icon = "fas fa-redo",
                            Color = "warning"
                        }
                    }
                };
                
                return View("Admin/Dashboard", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading simplified AdminDashboard");
                return RedirectToAction("DefaultDashboard");
            }
        }

        // Helper methods for cached counts (Optional - implement if needed)
        private async Task<int> GetCachedUserCount()
        {
            try
            {
                // Quick count with timeout
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                return await _context.Users.CountAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("User count query timed out");
                return 0;
            }
        }

        private async Task<int> GetCachedActiveStaffCount()
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                return await _context.Staff.CountAsync(s => s.IsActive, cts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Staff count query timed out");
                return 0;
            }
        }

        private async Task<int> GetCachedPatientCount()
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                return await _context.Patients.CountAsync(p => p.IsActive, cts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Patient count query timed out");
                return 0;
            }
        }

        private async Task<int> GetCachedSpecializationCount()
        {
            try
            {
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
                return await _context.Specializations.CountAsync(s => s.IsActive, cts.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Specialization count query timed out");
                return 0;
            }
        }

        // Doctor Dashboard - OPTIMIZED
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> DoctorDashboard()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var viewModel = new DoctorDashboardViewModel
                {
                    UserName = user?.UserName ?? "Doctor",
                    Role = "Doctor",
                    DoctorName = user?.UserName ?? "Doctor",
                    TodayAppointments = 0, 
                    NextAppointmentTime = DateTime.Now.AddHours(2),
                    PatientsThisWeek = 0,
                    PendingPrescriptions = 0,
                    TodaySchedule = new List<AppointmentSummaryViewModel>()
                };

                return View("Dashboard/Doctor/Dashboard", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading DoctorDashboard");
                return RedirectToAction("DefaultDashboard");
            }
        }

        // Nurse Dashboard - OPTIMIZED
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> NurseDashboard()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var viewModel = new NurseDashboardViewModel
                {
                    UserName = user?.UserName ?? "Nurse",
                    Role = "Nurse",
                    NurseName = user?.UserName ?? "Nurse",
                    PatientsUnderCare = 0,
                    CriticalPatients = 0,
                    TasksPending = 0,
                    TasksCompletedToday = 0,
                    PendingNursingTasks = new List<NursingTaskViewModel>()
                };

                return View("Nurse/Dashboard", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading NurseDashboard");
                return RedirectToAction("DefaultDashboard");
            }
        }

        // Receptionist Dashboard - OPTIMIZED
        [Authorize(Roles = "Receptionist")]
        public async Task<IActionResult> ReceptionistDashboard()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var viewModel = new ReceptionistDashboardViewModel
                {
                    UserName = user?.UserName ?? "Receptionist",
                    Role = "Receptionist",
                    ReceptionistName = user?.UserName ?? "Receptionist",
                    TodayAppointments = 0,
                    CheckInsToday = 0,
                    WaitingPatients = 0,
                    PendingCalls = 0,
                    Appointments = new List<AppointmentSummaryViewModel>()
                };

                return View("Receptionist/Dashboard", viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading ReceptionistDashboard");
                return RedirectToAction("DefaultDashboard");
            }
        }

        // Default Dashboard
        public IActionResult DefaultDashboard()
        {
            ViewBag.Message = "Welcome! Your role doesn't have a specific dashboard yet.";
            
            return View();
        }

        // API endpoint for loading dashboard stats separately (AJAX)
        [HttpGet]
        [Route("api/dashboard/stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                // Use individual try-catch for each count
                var tasks = new List<Task>();
                int totalUsers = 0, activeStaff = 0, totalPatients = 0, totalSpecializations = 0;

                var userTask = Task.Run(async () => 
                {
                    try 
                    { 
                        totalUsers = await _context.Users.CountAsync(); 
                    } 
                    catch { totalUsers = -1; }
                });
                
                var staffTask = Task.Run(async () => 
                {
                    try 
                    { 
                        activeStaff = await _context.Staff.CountAsync(s => s.IsActive); 
                    } 
                    catch { activeStaff = -1; }
                });
                
                var patientTask = Task.Run(async () => 
                {
                    try 
                    { 
                        totalPatients = await _context.Patients.CountAsync(p => p.IsActive); 
                    } 
                    catch { totalPatients = -1; }
                });
                
                var specTask = Task.Run(async () => 
                {
                    try 
                    { 
                        totalSpecializations = await _context.Specializations.CountAsync(s => s.IsActive); 
                    } 
                    catch { totalSpecializations = -1; }
                });

                await Task.WhenAll(userTask, staffTask, patientTask, specTask);

                var stats = new
                {
                    TotalUsers = totalUsers,
                    ActiveStaff = activeStaff,
                    TotalPatients = totalPatients,
                    TotalSpecializations = totalSpecializations,
                    Timestamp = DateTime.Now,
                    Status = "success"
                };
                
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return StatusCode(500, new { 
                    error = "Could not load dashboard statistics",
                    status = "error"
                });
            }
        }

        // Health check for dashboard
        [HttpGet]
        [Route("api/dashboard/health")]
        public async Task<IActionResult> DashboardHealth()
        {
            try
            {
                // Quick test query with timeout
                var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var testResult = await _context.Users.Take(1).AnyAsync(cts.Token);
                
                return Ok(new 
                { 
                    status = "healthy", 
                    database = testResult ? "connected" : "error",
                    timestamp = DateTime.Now 
                });
            }
            catch (OperationCanceledException)
            {
                return StatusCode(503, new { 
                    status = "unhealthy", 
                    database = "timeout",
                    timestamp = DateTime.Now 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard health check failed");
                return StatusCode(503, new { 
                    status = "unhealthy", 
                    error = ex.Message,
                    timestamp = DateTime.Now 
                });
            }
        }
        
        // Load stats individually (for AJAX loading)
        [HttpGet]
        [Route("api/dashboard/count/users")]
        public async Task<IActionResult> GetUserCount()
        {
            try
            {
                var count = await _context.Users.CountAsync();
                return Ok(new { count, status = "success" });
            }
            catch
            {
                return Ok(new { count = 0, status = "error" });
            }
        }
    }
}
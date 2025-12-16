using HIS_V3.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace HIS_V3.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Roles
            await SeedRolesAsync(roleManager);

            // Seed Admin User
            await SeedAdminUserAsync(userManager, roleManager);
            // Seed default departments (if none exist)
            await SeedDepartmentsAsync(context);
            // Seed default specializations (if none exist)
            await SeedSpecializationsAsync(context);
        }

        private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            var roles = new Dictionary<string, (string Description, string Permissions)>
            {
                { "Administrator", ("Full system access", "all") },
                { "Doctor", ("Medical staff", "view_patients,edit_records,prescribe") },
                { "Nurse", ("Nursing staff", "view_patients,record_vitals,assist_doctor") },
                { "Receptionist", ("Front desk staff", "view_appointments,manage_appointments") },
                { "Pharmacist", ("Pharmacy staff", "manage_medications,fill_prescriptions") },
                { "Lab Technician", ("Laboratory staff", "manage_tests,record_results") }
            };

            foreach (var roleEntry in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleEntry.Key))
                {
                    var role = new ApplicationRole
                    {
                        Name = roleEntry.Key,
                        Description = roleEntry.Value.Description,
                        Permissions = roleEntry.Value.Permissions,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    };
                    await roleManager.CreateAsync(role);
                }
            }
        }

        private static async Task SeedAdminUserAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager)
        {
            var adminEmail = "admin@hospital.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var adminRole = await roleManager.FindByNameAsync("Administrator");

                var user = new ApplicationUser
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    BirthDate = new DateTime(1990, 1, 1),
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                    RoleId = adminRole?.Id
                };

                var result = await userManager.CreateAsync(user, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Administrator");
                    Console.WriteLine("Admin user created successfully with email: admin@hospital.com and password: Admin@123");
                }
                else
                {
                    Console.WriteLine(" Failed to create admin user:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"  - {error.Code}: {error.Description}");
                    }
                }
            }
            else
            {
                Console.WriteLine("✓ Admin user already exists");
            }
        }

        private static async Task SeedDepartmentsAsync(ApplicationDbContext context)
        {
            // Only add defaults when there are no active departments
            if (await context.Departments.AnyAsync(d => d.IsActive)) return;

            var departments = new[]
            {
                new HIS_V3.Models.CoreSystem.Department
                {
                    DepartmentName = "Emergency",
                    DepartmentCode = "ER",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new HIS_V3.Models.CoreSystem.Department
                {
                    DepartmentName = "General Medicine",
                    DepartmentCode = "GM",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();
        }

        private static async Task SeedSpecializationsAsync(ApplicationDbContext context)
        {
            // Only add defaults when there are no active specializations
            if (await context.Specializations.AnyAsync(s => s.IsActive)) return;

            var specs = new[]
            {
                new HIS_V3.Models.CoreSystem.Specialization
                {
                    SpecializationName = "General Practitioner",
                    SpecializationCode = "GP",
                    Degree = "MD",
                    Description = "General medical practitioner",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new HIS_V3.Models.CoreSystem.Specialization
                {
                    SpecializationName = "Cardiology",
                    SpecializationCode = "CD",
                    Degree = "MD",
                    Description = "Heart and cardiovascular specialist",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new HIS_V3.Models.CoreSystem.Specialization
                {
                    SpecializationName = "Pediatrics",
                    SpecializationCode = "PD",
                    Degree = "MD",
                    Description = "Children's health specialist",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new HIS_V3.Models.CoreSystem.Specialization
                {
                    SpecializationName = "Orthopedics",
                    SpecializationCode = "OD",
                    Degree = "MD",
                    Description = "Bone and joint specialist",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                },
                new HIS_V3.Models.CoreSystem.Specialization
                {
                    SpecializationName = "Neurology",
                    SpecializationCode = "NR",
                    Degree = "MD",
                    Description = "Brain and nervous system specialist",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            };

            context.Specializations.AddRange(specs);
            await context.SaveChangesAsync();
        }
    }
}

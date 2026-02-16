using HIS_V3.Models;
using HIS_V3.Models.CoreSystem;
using HIS_V3.Data.DTOs;
using HIS_V3.Models.Identity;
using HIS_V3.Models.PatientManagement;
using HIS_V3.Models.Scheduling;
using HIS_V3.Models.ClinicalManagement;
using HIS_V3.Models.MedicationManagement;
using HIS_V3.Models.OrderManagement;
using HIS_V3.Models.InpatientManagement;
using HIS_V3.Models.FinanceManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HIS_V3.Data
{
    public class ApplicationDbContext : IdentityDbContext<
       ApplicationUser,        
       ApplicationRole,        
       int,                   
       IdentityUserClaim<int>,
       IdentityUserRole<int>,
       IdentityUserLogin<int>,
       IdentityRoleClaim<int>,
       IdentityUserToken<int>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ========================================
        // CORE SYSTEM
        // ========================================
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<Department> Departments { get; set; }

        // ========================================
        // PATIENT MANAGEMENT
        // ========================================
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientInsurance> PatientInsurances { get; set; }

        // ========================================
        // SCHEDULING
        // ========================================
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // ========================================
        // CLINICAL MANAGEMENT
        // ========================================
        public DbSet<PatientQueue> PatientQueues { get; set; }
        public DbSet<QueueConfiguration> QueueConfigurations { get; set; }
        public DbSet<QueueCallHistory> QueueCallHistories { get; set; }
        public DbSet<DisplayBoard> DisplayBoards { get; set; }
        public DbSet<Encounter> Encounters { get; set; }
        public DbSet<VitalSign> VitalSigns { get; set; }
        public DbSet<Diagnosis> Diagnoses { get; set; }
        public DbSet<NursingTask> NursingTasks { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        // ========================================
        // MEDICATION MANAGEMENT
        // ========================================
        public DbSet<Medication> Medications { get; set; }

        // ========================================
        // ORDER MANAGEMENT
        // ========================================
        public DbSet<Order> Orders { get; set; }

        // ========================================
        // INPATIENT MANAGEMENT
        // ========================================
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<BedTransfer> BedTransfers { get; set; }

        // ========================================
        // FINANCE MANAGEMENT
        // ========================================
        public DbSet<InsuranceCompany> InsuranceCompanies { get; set; }
        public DbSet<InsurancePlan> InsurancePlans { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<InsuranceVerificationLog> InsuranceVerificationLogs { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceLine> InvoiceLines { get; set; }
        public DbSet<InsuranceClaim> InsuranceClaims { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<InsurancePayment> InsurancePayments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ========================================
            // CONFIGURE IDENTITY TABLES
            // ========================================

            // Users table - goes to Core_system.Users
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("Users", "Core_system");

                // Single role relationship
                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Roles table - goes to Core_system.Roles
            builder.Entity<ApplicationRole>(entity =>
            {
                entity.ToTable("Roles", "Core_system");
            });


            builder.Entity<IdentityUserClaim<int>>(entity =>
            {
                entity.ToTable("UserClaims", "Core_system");
            });

            builder.Entity<IdentityUserLogin<int>>(entity =>
            {
                entity.ToTable("UserLogins", "Core_system");
            });

            builder.Entity<IdentityUserToken<int>>(entity =>
            {
                entity.ToTable("UserTokens", "Core_system");
            });

            builder.Entity<IdentityRoleClaim<int>>(entity =>
            {
                entity.ToTable("RoleClaims", "Core_system");
            });

            builder.Entity<IdentityUserRole<int>>(entity =>
            {
                entity.ToTable("UserRoles", "Core_system");
            });

            // ========================================
            // CONFIGURE STAFF TABLE
            // ========================================
            builder.Entity<Staff>(entity =>
            {
                // One-to-one relationship with ApplicationUser
                entity.HasOne(s => s.User)
                    .WithOne(u => u.Staff)
                    .HasForeignKey<Staff>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Department
                entity.HasOne(s => s.Department)
                    .WithMany(d => d.Staff)
                    .HasForeignKey(s => s.DepartmentID)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Specialization
                entity.HasOne(s => s.Specialization)
                    .WithMany(sp => sp.Staff)
                    .HasForeignKey(s => s.SpecializationID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Department>(entity =>
            {
                // Self-referencing relationship for Manager
                entity.HasOne(d => d.Manager)
                    .WithMany()
                    .HasForeignKey(d => d.ManagerID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            builder.Entity<Patient>(entity =>
            {
                // Ignore Age property when mapping from raw SQL (stored procedures)
                // Age is computed and will be calculated in DTOs
                entity.Ignore(p => p.Age);
            });  
                // ========================================
    // CONFIGURE DTOs AS KEYLESS ENTITIES
    // ========================================
    
    // Department DTOs
    builder.Entity<DepartmentResponseDto>().HasNoKey().ToView(null);
    builder.Entity<DepartmentSearchResultDto>().HasNoKey().ToView(null);
    
    // Staff DTOs
    builder.Entity<StaffResponseDto>(entity =>
    {
        entity.HasNoKey();
        entity.ToView(null);
        entity.Ignore(e => e.CreatedAt);
        entity.Ignore(e => e.LicenseNumber);
        entity.Ignore(e => e.RoleDescription);
        entity.Ignore(e => e.RoleName);
        entity.Ignore(e => e.SpecializationID);
        entity.Ignore(e => e.SpecializationName);
        entity.Ignore(e => e.UserId);
        entity.Ignore(e => e.YearsOfService);
    });
    builder.Entity<StaffSearchResultDto>().HasNoKey().ToView(null);
    builder.Entity<DoctorStaffDto>().HasNoKey().ToView(null); 
        }
    }
    
}

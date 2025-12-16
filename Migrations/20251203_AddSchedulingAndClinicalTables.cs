using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HIS_V3.Migrations
{
    /// <inheritdoc />
    public partial class AddSchedulingAndClinicalTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create schemas
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Scheduling') CREATE SCHEMA Scheduling;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Clinical_Management') CREATE SCHEMA Clinical_Management;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Medication_Management') CREATE SCHEMA Medication_Management;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Order_Management') CREATE SCHEMA Order_Management;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Inpatient_Management') CREATE SCHEMA Inpatient_Management;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Finance_Management') CREATE SCHEMA Finance_Management;");
            migrationBuilder.Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Patient_Management') CREATE SCHEMA Patient_Management;");

            // =============================================
            // SCHEDULING TABLES
            // =============================================

            migrationBuilder.CreateTable(
                name: "DoctorsSchedules",
                schema: "Scheduling",
                columns: table => new
                {
                    ScheduleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorID = table.Column<int>(type: "int", nullable: false),
                    DayOfTheWeek = table.Column<byte>(type: "tinyint", nullable: true),
                    SpecificDate = table.Column<DateOnly>(type: "date", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    SlotDuration = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    MaxAppointments = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsRecurring = table.Column<bool>(type: "bit", nullable: false),
                    EffectiveStart = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveEnd = table.Column<DateOnly>(type: "date", nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorsSchedules", x => x.ScheduleID);
                    table.ForeignKey(
                        name: "FK_DoctorsSchedules_DoctorID",
                        column: x => x.DoctorID,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_DoctorsSchedules_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.CheckConstraint("CK_DayOfWeek", "[DayOfTheWeek] BETWEEN 1 AND 7 OR [DayOfTheWeek] IS NULL");
                    table.CheckConstraint("CK_SlotDuration", "[SlotDuration] >= 15");
                    table.CheckConstraint("CK_MaxAppointments", "[MaxAppointments] >= 1");
                    table.CheckConstraint("CK_EndTime", "[EndTime] > [StartTime]");
                    table.CheckConstraint("CK_DateOrDay", "[DayOfTheWeek] IS NOT NULL OR [SpecificDate] IS NOT NULL");
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                schema: "Scheduling",
                columns: table => new
                {
                    AppointmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    PhysicianID = table.Column<int>(type: "int", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: true),
                    AppointmentDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Scheduled"),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Normal"),
                    VisitType = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    ReminderSent = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Complaint = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentID);
                    table.ForeignKey(
                        name: "FK_Appointments_Patient",
                        column: x => x.PatientID,
                        principalSchema: "Patient_Management",
                        principalTable: "Patient",
                        principalColumn: "PatientID");
                    table.ForeignKey(
                        name: "FK_Appointments_Physician",
                        column: x => x.PhysicianID,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Appointments_Department",
                        column: x => x.DepartmentID,
                        principalSchema: "Core_system",
                        principalTable: "Departments",
                        principalColumn: "DepartmentID");
                    table.ForeignKey(
                        name: "FK_Appointments_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "Core_system",
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.CheckConstraint("CK_Status", "[Status] IN ('Scheduled', 'Confirmed', 'In Progress', 'Completed', 'Cancelled', 'No Show', 'Rescheduled')");
                    table.CheckConstraint("CK_Duration", "[Duration] > 0");
                    table.CheckConstraint("CK_Priority", "[Priority] IN ('Low', 'Normal', 'High', 'Urgent')");
                    table.CheckConstraint("CK_VisitType", "[VisitType] IS NULL OR [VisitType] IN ('New Patient', 'Follow-up', 'Consultation', 'Procedure', 'Screening', 'Annual Checkup', 'Emergency', 'Walk-in')");
                });

            // =============================================
            // CLINICAL MANAGEMENT TABLES
            // =============================================

            migrationBuilder.CreateTable(
                name: "PatientQueue",
                schema: "Clinical_Management",
                columns: table => new
                {
                    QueueID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueueNumber = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    QueueDate = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CAST(GETDATE() AS DATE)"),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    AppointmentID = table.Column<int>(type: "int", nullable: true),
                    PhysicianID = table.Column<int>(type: "int", nullable: false),
                    DepartmentID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Waiting"),
                    Priority = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Normal"),
                    VisitType = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Walk-in"),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    EstimatedWaitTime = table.Column<int>(type: "int", nullable: true),
                    CalledTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConsultationStartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConsultationEndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SequenceNumber = table.Column<int>(type: "int", nullable: false),
                    CurrentPosition = table.Column<int>(type: "int", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    ArrivalMethod = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    WaitingTime = table.Column<int>(type: "int", nullable: true),
                    CheckInCounter = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    CheckInBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientQueue", x => x.QueueID);
                    table.UniqueConstraint("UQ_QueueNumber", x => x.QueueNumber);
                    table.ForeignKey(
                        name: "FK_Queue_Patient",
                        column: x => x.PatientID,
                        principalSchema: "Patient_Management",
                        principalTable: "Patient",
                        principalColumn: "PatientID");
                    table.ForeignKey(
                        name: "FK_Queue_Appointment",
                        column: x => x.AppointmentID,
                        principalSchema: "Scheduling",
                        principalTable: "Appointments",
                        principalColumn: "AppointmentID");
                    table.ForeignKey(
                        name: "FK_Queue_Physician",
                        column: x => x.PhysicianID,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Queue_Department",
                        column: x => x.DepartmentID,
                        principalSchema: "Core_system",
                        principalTable: "Departments",
                        principalColumn: "DepartmentID");
                    table.ForeignKey(
                        name: "FK_Queue_CheckInBy",
                        column: x => x.CheckInBy,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Queue_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "Core_system",
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Encounters",
                schema: "Clinical_Management",
                columns: table => new
                {
                    EncounterID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncounterNumber = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    PhysicianID = table.Column<int>(type: "int", nullable: false),
                    EncounterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EncounterType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    VisitType = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    ReviewOfSystems = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Active"),
                    FollowUpInstructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    CreatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Encounters", x => x.EncounterID);
                    table.UniqueConstraint("UQ_EncounterNumber", x => x.EncounterNumber);
                    table.ForeignKey(
                        name: "FK_Encounters_Patient",
                        column: x => x.PatientID,
                        principalSchema: "Patient_Management",
                        principalTable: "Patient",
                        principalColumn: "PatientID");
                    table.ForeignKey(
                        name: "FK_Encounters_Physician",
                        column: x => x.PhysicianID,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.ForeignKey(
                        name: "FK_Encounters_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "Core_system",
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.CheckConstraint("CK_EncounterType", "[EncounterType] IN ('Outpatient', 'Inpatient', 'Emergency', 'Day Surgery', 'Telemedicine')");
                    table.CheckConstraint("CK_Status", "[Status] IN ('Active', 'Completed', 'Cancelled')");
                });

            migrationBuilder.CreateTable(
                name: "VitalSigns",
                schema: "Clinical_Management",
                columns: table => new
                {
                    VitalSignID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncounterID = table.Column<int>(type: "int", nullable: false),
                    Temperature = table.Column<decimal>(type: "decimal(4,2)", nullable: true),
                    BloodPressure = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    HeartRate = table.Column<int>(type: "int", nullable: true),
                    RespiratoryRate = table.Column<int>(type: "int", nullable: true),
                    OxygenSaturation = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Height = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    BloodGlucose = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    PainScore = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    RecordedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VitalSigns", x => x.VitalSignID);
                    table.ForeignKey(
                        name: "FK_VitalSigns_Encounter",
                        column: x => x.EncounterID,
                        principalSchema: "Clinical_Management",
                        principalTable: "Encounters",
                        principalColumn: "EncounterID");
                    table.ForeignKey(
                        name: "FK_VitalSigns_RecordedBy",
                        column: x => x.RecordedBy,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                });

            migrationBuilder.CreateTable(
                name: "Diagnoses",
                schema: "Clinical_Management",
                columns: table => new
                {
                    DiagnosisID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EncounterID = table.Column<int>(type: "int", nullable: false),
                    PatientID = table.Column<int>(type: "int", nullable: false),
                    DiagnosisCode = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    DiagnosisDescription = table.Column<string>(type: "nvarchar(500)", nullable: false),
                    DiagnosisType = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Primary"),
                    Status = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValue: "Active"),
                    DiagnosisDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DiagnosedBy = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diagnoses", x => x.DiagnosisID);
                    table.ForeignKey(
                        name: "FK_Diagnoses_Encounter",
                        column: x => x.EncounterID,
                        principalSchema: "Clinical_Management",
                        principalTable: "Encounters",
                        principalColumn: "EncounterID");
                    table.ForeignKey(
                        name: "FK_Diagnoses_Patient",
                        column: x => x.PatientID,
                        principalSchema: "Patient_Management",
                        principalTable: "Patient",
                        principalColumn: "PatientID");
                    table.ForeignKey(
                        name: "FK_Diagnoses_Staff",
                        column: x => x.DiagnosedBy,
                        principalSchema: "Core_system",
                        principalTable: "Staff",
                        principalColumn: "StaffID");
                    table.CheckConstraint("CK_DiagnosisType", "[DiagnosisType] IN ('Primary', 'Secondary', 'Differential')");
                    table.CheckConstraint("CK_Status", "[Status] IN ('Active', 'Resolved', 'Chronic', 'RuledOut')");
                });

            // Add indexes
            migrationBuilder.CreateIndex(
                name: "IX_DoctorsSchedules_DoctorID",
                schema: "Scheduling",
                table: "DoctorsSchedules",
                column: "DoctorID");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientID",
                schema: "Scheduling",
                table: "Appointments",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PhysicianID",
                schema: "Scheduling",
                table: "Appointments",
                column: "PhysicianID");

            migrationBuilder.CreateIndex(
                name: "IX_PatientQueue_PatientID",
                schema: "Clinical_Management",
                table: "PatientQueue",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_PatientID",
                schema: "Clinical_Management",
                table: "Encounters",
                column: "PatientID");

            migrationBuilder.CreateIndex(
                name: "IX_Encounters_PhysicianID",
                schema: "Clinical_Management",
                table: "Encounters",
                column: "PhysicianID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Diagnoses",
                schema: "Clinical_Management");

            migrationBuilder.DropTable(
                name: "VitalSigns",
                schema: "Clinical_Management");

            migrationBuilder.DropTable(
                name: "PatientQueue",
                schema: "Clinical_Management");

            migrationBuilder.DropTable(
                name: "Encounters",
                schema: "Clinical_Management");

            migrationBuilder.DropTable(
                name: "Appointments",
                schema: "Scheduling");

            migrationBuilder.DropTable(
                name: "DoctorsSchedules",
                schema: "Scheduling");
        }
    }
}

namespace HIS_V3.ViewModels
{
    // Base Dashboard ViewModel
    public class BaseDashboardViewModel
    {
        public string UserName { get; set; }
        public string Role { get; set; }
        public DateTime CurrentDate { get; set; } = DateTime.Now;
    }

    // Administrator Dashboard ViewModel
    public class AdminDashboardViewModel : BaseDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveStaff { get; set; }
        public int TotalPatients { get; set; }
        public int TodayAppointments { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal BedOccupancyRate { get; set; }
        public List<ActivityLogViewModel> RecentActivities { get; set; } = new();
        public int TotalSpecializations { get; set; }
        public List<QuickActionViewModel> QuickActions { get; set; } = new();
    }

    // Doctor Dashboard ViewModel
    public class DoctorDashboardViewModel : BaseDashboardViewModel
    {
        public string DoctorName { get; set; }
        public int TodayAppointments { get; set; }
        public DateTime? NextAppointmentTime { get; set; }
        public int PatientsThisWeek { get; set; }
        public int PendingPrescriptions { get; set; }
        public List<AppointmentSummaryViewModel> TodaySchedule { get; set; } = new();
    }

    // Nurse Dashboard ViewModel
    public class NurseDashboardViewModel : BaseDashboardViewModel
    {
        public string NurseName { get; set; }
        public int PatientsUnderCare { get; set; }
        public int CriticalPatients { get; set; }
        public int TasksPending { get; set; }
        public int TasksCompletedToday { get; set; }
        public List<NursingTaskViewModel> PendingNursingTasks { get; set; } = new();
    }

    // Receptionist Dashboard ViewModel
    public class ReceptionistDashboardViewModel : BaseDashboardViewModel
    {
        public string ReceptionistName { get; set; }
        public int TodayAppointments { get; set; }
        public int CheckInsToday { get; set; }
        public int WaitingPatients { get; set; }
        public int PendingCalls { get; set; }
        public List<AppointmentSummaryViewModel> Appointments { get; set; } = new();
    }

    // Supporting ViewModels
    public class ActivityLogViewModel
    {
        public string Activity { get; set; }
        public string User { get; set; }
        public DateTime Timestamp { get; set; }
        public string Type { get; set; }
    }

    public class QuickActionViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ActionUrl { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
    }

    public class AppointmentSummaryViewModel
    {
        public int AppointmentID { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }
        public DateTime AppointmentTime { get; set; }
        public string Status { get; set; }
        public string VisitType { get; set; }
    }

    public class NursingTaskViewModel
    {
        public int TaskID { get; set; }
        public string TaskDescription { get; set; }
        public string PatientName { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string Priority { get; set; }
    }
}

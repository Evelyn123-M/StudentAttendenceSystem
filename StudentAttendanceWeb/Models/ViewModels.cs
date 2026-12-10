using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceWeb.Models;

public class LoginViewModel
{
    [Required]
    public string Username { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class AttendanceEntryViewModel
{
    public string StudentId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Status { get; set; } = "Absent";
}

public class AttendanceFormViewModel
{
    [Required]
    [Display(Name = "Class")]
    public string ClassName { get; set; } = "";

    [Required, DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime AttDate { get; set; } = DateTime.Today;

    public List<AttendanceEntryViewModel> Students { get; set; } = [];
}

public class ReportViewModel
{
    [DataType(DataType.Date)]
    public DateTime? Date { get; set; }
    public string? ClassName { get; set; }
    public bool Summary { get; set; } = true;
    public List<StudentSummaryViewModel> SummaryRows { get; set; } = [];
    public List<AttendanceRecord> Records { get; set; } = [];
}

public class StudentSummaryViewModel
{
    public string StudentId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string ClassName { get; set; } = "";
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
}

public class DashboardViewModel
{
    public int StudentCount { get; set; }
    public int ClassCount { get; set; }
}

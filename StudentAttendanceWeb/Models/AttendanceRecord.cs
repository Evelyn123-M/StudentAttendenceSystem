namespace StudentAttendanceWeb.Models;

public class AttendanceRecord
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public string FullName { get; set; } = "";
    public string ClassName { get; set; } = "";
    public DateTime AttDate { get; set; }
    public string Status { get; set; } = "";
}

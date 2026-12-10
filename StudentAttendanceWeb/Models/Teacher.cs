namespace StudentAttendanceWeb.Models;

public class Teacher
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

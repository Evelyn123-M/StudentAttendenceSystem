using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceWeb.Models;

public class Student
{
    [Required(ErrorMessage = "Student ID is required.")]
    [StringLength(20, ErrorMessage = "Student ID cannot exceed 20 characters.")]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Use only letters, numbers, and dashes.")]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = "";

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Class name is required.")]
    [StringLength(50, ErrorMessage = "Class name cannot exceed 50 characters.")]
    [Display(Name = "Class")]
    public string ClassName { get; set; } = "";
}

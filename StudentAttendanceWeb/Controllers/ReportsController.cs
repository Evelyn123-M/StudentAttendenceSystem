using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceWeb.Data;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Controllers;

[Authorize]
public class ReportsController(StudentRepository students, AttendanceRepository attendance) : Controller
{
    public async Task<IActionResult> Index(string? className, DateTime? date, string? mode)
    {
        var model = new ReportViewModel { ClassName = className, Date = date, Summary = mode != "date" };
        ViewBag.Classes = await students.GetClasses();
        var selectedClass = string.IsNullOrWhiteSpace(className) ? "All" : className;
        if (model.Summary) model.SummaryRows = await attendance.GetSummary(selectedClass);
        else if (date.HasValue) model.Records = await attendance.GetDay(selectedClass, date.Value);
        return View(model);
    }
}

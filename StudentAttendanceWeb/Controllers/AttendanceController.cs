using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceWeb.Data;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Controllers;

[Authorize]
public class AttendanceController(StudentRepository students, AttendanceRepository attendance) : Controller
{
    [HttpGet]
    public Task<IActionResult> Take(string? className, DateTime? attDate) => Index(className, attDate);

    [HttpGet]
    public async Task<IActionResult> Index(string? className, DateTime? attDate)
    {
        var model = new AttendanceFormViewModel { ClassName = className ?? "", AttDate = attDate?.Date ?? DateTime.Today };
        ViewBag.Classes = await students.GetClasses();
        if (!string.IsNullOrWhiteSpace(className))
        {
            model.Students = await attendance.GetRows(className, model.AttDate);
            ViewBag.HasExisting = await attendance.IsTaken(className, model.AttDate);
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AttendanceFormViewModel model)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.ClassName) || model.Students.Count == 0)
        {
            if (model.Students.Count == 0) ModelState.AddModelError("ClassName", "Choose a class and load its students first.");
            ViewBag.Classes = await students.GetClasses();
            return View("Index", model);
        }
        await attendance.Save(model.AttDate, model.Students);
        TempData["Success"] = "Attendance saved. Existing records were updated where necessary.";
        return RedirectToAction(nameof(Index), new { className = model.ClassName, attDate = model.AttDate.ToString("yyyy-MM-dd") });
    }
}

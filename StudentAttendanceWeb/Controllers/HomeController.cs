using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceWeb.Data;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Controllers;

[Authorize]
public class HomeController(StudentRepository students) : Controller
{
    public async Task<IActionResult> Index()
    {
        var allStudents = await students.GetAll(null);
        var classes = await students.GetClasses();
        return View(new DashboardViewModel { StudentCount = allStudents.Count, ClassCount = classes.Count });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
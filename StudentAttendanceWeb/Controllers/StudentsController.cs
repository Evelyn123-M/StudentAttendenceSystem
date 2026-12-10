using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAttendanceWeb.Data;
using StudentAttendanceWeb.Models;

namespace StudentAttendanceWeb.Controllers;

[Authorize]
public class StudentsController(StudentRepository students) : Controller
{
    public async Task<IActionResult> Index(string? search) => View(await students.GetAll(search));

    [HttpGet]
    public IActionResult Create() => View(new Student());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (await students.Exists(student.StudentId.Trim())) ModelState.AddModelError(nameof(student.StudentId), "This student ID already exists.");
        if (!ModelState.IsValid) return View(student);
        student.StudentId = student.StudentId.Trim();
        await students.Add(student);
        TempData["Success"] = "Student added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var student = await students.Get(id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Student student)
    {
        if (id != student.StudentId) return BadRequest();
        if (!ModelState.IsValid) return View(student);
        if (!await students.Update(student)) TempData["Error"] = "No student was updated.";
        else TempData["Success"] = "Student updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await students.Delete(id);
        TempData["Success"] = "Student deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}

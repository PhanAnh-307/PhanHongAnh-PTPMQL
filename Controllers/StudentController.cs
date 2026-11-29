using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DemoMVC.Models;
using DemoMVC.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace DemoMVC.Controllers;

[Authorize]
public class StudentController : Controller {
    private readonly ApplicationDbContext _context;

    public StudentController(ApplicationDbContext context) {
        _context = context;
    }

    [Authorize(Policy = Permissions.Student.View)]
    public IActionResult Index(string searchString, int? pageNumber){
        var query = _context.Students.Include(s => s.Faculty).AsQueryable();

        if (!string.IsNullOrEmpty(searchString)) {
            query = query.Where(s => s.FullName.Contains(searchString) || s.StudentId.Contains(searchString));
        }

        int pageSize = 5;
        int page = pageNumber ?? 1;
        int totalItems = query.Count();
        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        ViewBag.SearchString = searchString;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;

        var students = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return View(students);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Student.View)]
    public IActionResult Index(Student std){
        var data = $"Xin chào: {std.FullName}, sinh ngày {std.Birthday},đến từ: {std.Address}";
        TempData["Data"] = data;
        return RedirectToAction("Index");
    }

    [Authorize(Policy = Permissions.Student.Create)]
    public IActionResult Create(){
        ViewBag.FacultyList = new SelectList(_context.Faculties, "FacultyId", "FacultyName");
        return PartialView();
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Student.Create)]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student std)
    {
        ModelState.Remove("StudentId");

        if (ModelState.IsValid) {
            std.StudentId = GenerateStudentId(std.EnrollmentYear, std.TrainingType, std.FacultyId);
            _context.Add(std);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        ViewBag.FacultyList = new SelectList(_context.Faculties, "FacultyId", "FacultyName", std.FacultyId);
        return PartialView(std);
    }

    [Authorize(Policy = Permissions.Student.Edit)]
    public IActionResult Edit(string? id){
        if (id == null) return NotFound();

        var student = _context.Students.Find(id);
        if (student == null) return NotFound();
        ViewBag.FacultyList = new SelectList(_context.Faculties, "FacultyId", "FacultyName", student.FacultyId);

        return PartialView(student);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.Student.Edit)]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string? id, Student std){
        if (id != std.StudentId) return NotFound();

        if (ModelState.IsValid){
            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null) return NotFound();

            existingStudent.FullName = std.FullName;
            existingStudent.Address = std.Address;
            existingStudent.Birthday = std.Birthday;
            existingStudent.FacultyId = std.FacultyId;
            _context.SaveChanges();
            return Json(new { success = true });
        }
        ViewBag.FacultyList = new SelectList(_context.Faculties, "FacultyId", "FacultyName", std.FacultyId);
        return PartialView(std);
    }

    [Authorize(Policy = Permissions.Student.Delete)]
    public IActionResult Delete(string? id){
        if (id == null) return NotFound();

        var student = _context.Students
                              .Include(s => s.Faculty)
                              .FirstOrDefault(s => s.StudentId == id);
        if (student == null) return NotFound();

        return PartialView(student);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Policy = Permissions.Student.Delete)]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirm(string id){
        var student = _context.Students.Find(id);
        if (student != null){
            _context.Students.Remove(student);
            _context.SaveChanges();
        }
        return Json(new { success = true });
    }

    private string GenerateStudentId(int enrollmentYear, string trainingType, string facultyId){
        string yearPrefix = (enrollmentYear % 100).ToString("D2");
        string prefix = $"{yearPrefix}{trainingType}{facultyId}";

        var lastStudent = _context.Students.Where(s => s.StudentId.StartsWith(prefix))
                                            .OrderByDescending(s => s.StudentId)
                                            .FirstOrDefault();
        int nextSequence = 1;

        if (lastStudent != null && lastStudent.StudentId.Length >= 10) {
            string lastSequenceStr = lastStudent.StudentId.Substring(6, 4);

            if (int.TryParse(lastSequenceStr, out int currentSequence)) {
                nextSequence = currentSequence + 1;
            }
        }
        return $"{prefix}{nextSequence:D4}";
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class EnrollmentsController : Controller
{
    private readonly AppDbContext _context;

    public EnrollmentsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ThenInclude(c => c!.Department)
            .ToListAsync();
        return View(enrollments);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropDowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Enrollment enrollment)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropDowns(enrollment.StudentId, enrollment.CourseId);
            return View(enrollment);
        }

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment == null) return NotFound();

        await PopulateDropDowns(enrollment.StudentId, enrollment.CourseId);
        return View(enrollment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Enrollment enrollment)
    {
        if (id != enrollment.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await PopulateDropDowns(enrollment.StudentId, enrollment.CourseId);
            return View(enrollment);
        }

        _context.Update(enrollment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ThenInclude(c => c!.Department)
            .FirstOrDefaultAsync(e => e.Id == id);
        return enrollment == null ? NotFound() : View(enrollment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment == null) return NotFound();

        _context.Enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropDowns(int? studentId = null, int? courseId = null)
    {
        ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "Name", studentId);
        ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title", courseId);
    }
}

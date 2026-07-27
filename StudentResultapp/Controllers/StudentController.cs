
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResultapp.Models;
using StudentResultapp.Data;
using StudentResultapp.Entities;

public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;

    public StudentController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()    
    {
        return View(await _context.Students.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var studentviewmodel = await _context.Students
            .FirstOrDefaultAsync(m => m.StudentId == id);

        if (studentviewmodel == null)
        {
            return NotFound();
        }

        return View(studentviewmodel);
    }

    public IActionResult Create()
    {
        var students = new StudentViewModel();
        return View(students);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create( StudentViewModel studentviewmodel)
    {
        if (ModelState.IsValid)
        {
            var student = new Student
            {
                StudentId = studentviewmodel.StudentId,
                StudentName = studentviewmodel.StudentName,
                StudentEmail = studentviewmodel.StudentEmail,
                EnrollmentDate = studentviewmodel.EnrollmentDate,
                DepartmentId=studentviewmodel.DepartmentId,

            };
            
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(studentviewmodel);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == id);

        if (student == null)
        {
            return NotFound();
        }

        var studentViewModel = new StudentViewModel
        {
            StudentId = student.StudentId,
            StudentName = student.StudentName,
            StudentEmail = student.StudentEmail,
            EnrollmentDate = student.EnrollmentDate,
            DepartmentId = student.DepartmentId
        };

        return View(studentViewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentViewModel studentviewmodel)
    {
         var data = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == studentviewmodel.StudentId);
        if (data == null)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                data.StudentId = studentviewmodel.StudentId;
                data.StudentEmail = studentviewmodel.StudentEmail;
                data.StudentName = studentviewmodel.StudentName;
                data.EnrollmentDate = studentviewmodel.EnrollmentDate;
                data.DepartmentId = studentviewmodel.DepartmentId;

                _context.Students.Update(data);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentViewModelExists(studentviewmodel.StudentId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(studentviewmodel);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var studentviewmodel = await _context.Students
            .FirstOrDefaultAsync(m => m.StudentId == id);
        if (studentviewmodel == null)
        {
            return NotFound();
        }

        return View(studentviewmodel);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var studentviewmodel = await _context.Students.FindAsync(id);
        if (studentviewmodel != null)
        {
            _context.Students.Remove(studentviewmodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool StudentViewModelExists(int? id)
    {
        return _context.Students.Any(e => e.StudentId == id);
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentResultapp.Data;
using StudentResultapp.Models;

namespace StudentResultapp.Controllers
{
    public class ResultController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResultController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Result List
        public async Task<IActionResult> Index()
        {
            var results = await _context.Results.Include(x => x.Student).ToListAsync();

            return View(results);
        }

        // Create GET
        public async Task<IActionResult> Create()
        {
            var result = new ResultViewModel();

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "StudentId", "StudentName");

            return View(result);
        }

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ResultViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = new Entities.Result()
                {
                    subject = model.Subject,
                    Marks = model.Marks,
                    StudentId = model.StudentId
                };

                _context.Results.Add(result);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(_context.Students, "StudentId", "StudentName", model.StudentId);

            return View(model);
        }


        public async Task<IActionResult> Details(int id)
        {
            var result = await _context.Results
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.ResultId == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await _context.Results.FirstOrDefaultAsync(s => s.ResultId == id);

            if (result == null)
            {
                return NotFound();
            }

            ResultViewModel model = new()
            {
                ResultId = result.ResultId,
                Subject = result.subject,
                Marks = result.Marks,
                StudentId = result.StudentId
            };

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(),
                                              "StudentId",
                                              "StudentName",
                                              model.StudentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ResultViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _context.Results.FirstOrDefaultAsync(r => r.ResultId == model.ResultId);

                if (result == null)
                {
                    return NotFound();
                }

                result.subject = model.Subject;
                result.Marks = model.Marks;
                result.StudentId = model.StudentId;

                _context.Results.Update(result);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(),
                                              "StudentId",
                                              "StudentName",
                                              model.StudentId);

            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await _context.Results
                .Include(r => r.Student)
                .FirstOrDefaultAsync(r => r.ResultId == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Entities.Result res)
        {
            var result = await _context.Results.FirstOrDefaultAsync(r => r.ResultId == res.ResultId);

            if (result != null)
            {
                _context.Results.Remove(result);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
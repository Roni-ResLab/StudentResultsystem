using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentResultapp.Data;
using StudentResultapp.Entities;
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
        public async Task <IActionResult> Index()
        {
            var results = _context.Results
                .Include(r => r.Student)
                .Select(r => new ResultViewModel
                {
                    ResultId = r.ResultId,
                    Subject = r.subject,
                    Marks = r.Marks,
                    StudentId = r.StudentId
                }).ToList();

            return View(await _context.Results.ToListAsync());
        }

        // Create GET
        public IActionResult Create()
        {
            ViewBag.Students = new SelectList(_context.Students, "StudentId", "StudentName");

            return View();
        }

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ResultViewModel model)
        {
            if (ModelState.IsValid)
            {
                Result result = new Result()
                {
                    subject = model.Subject,
                    Marks = model.Marks,
                    StudentId = model.StudentId
                };

                _context.Results.Add(result);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(_context.Students, "StudentId", "StudentName");

            return View(model);
        }


        public IActionResult Details(int id)
        {
            var result = _context.Results
                .Include(r => r.Student)
                .FirstOrDefault(r => r.ResultId == id);

            if (result == null)
            {
                return NotFound();
            }

            ResultViewModel model = new ResultViewModel
            {
                ResultId = result.ResultId,
                Subject = result.subject,
                Marks = result.Marks,
                StudentId = result.StudentId
            };

            ViewBag.StudentName = result.Student.StudentName;

            return View(model);
        }
        public IActionResult Edit(int id)
        {
            var result = _context.Results.Find(id);

            if (result == null)
            {
                return NotFound();
            }

            ResultViewModel model = new ResultViewModel
            {
                ResultId = result.ResultId,
                Subject = result.subject,
                Marks = result.Marks,
                StudentId = result.StudentId
            };

            ViewBag.Students = new SelectList(_context.Students,
                                              "StudentId",
                                              "StudentName",
                                              model.StudentId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ResultViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = _context.Results.Find(model.ResultId);

                if (result == null)
                {
                    return NotFound();
                }

                result.subject = model.Subject;
                result.Marks = model.Marks;
                result.StudentId = model.StudentId;

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = new SelectList(_context.Students,
                                              "StudentId",
                                              "StudentName",
                                              model.StudentId);

            return View(model);
        }
        public IActionResult Delete(int id)
        {
            var result = _context.Results
                .Include(r => r.Student)
                .FirstOrDefault(r => r.ResultId == id);

            if (result == null)
            {
                return NotFound();
            }

            return View(result);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _context.Results.Find(id);

            if (result != null)
            {
                _context.Results.Remove(result);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
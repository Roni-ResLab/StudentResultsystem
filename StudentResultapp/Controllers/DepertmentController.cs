using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentResultapp.Data;
using StudentResultapp.Entities;
using StudentResultapp.Models;

namespace StudentResultapp.Controllers
{
    public class DepertmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DepertmentController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {

            return View(await _context.Depertments.ToListAsync());
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var depertmentviewmodel = await _context.Depertments
                .FirstOrDefaultAsync(m => m.DepertmentId == id);

            if (depertmentviewmodel == null)
            {
                return NotFound();
            }

            return View(depertmentviewmodel);
        }

        public IActionResult Create()
        {
            var depertment = new DepertmentViewModel();
            return View(depertment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepertmentViewModel depertmentviewmodel)
        {
            if (ModelState.IsValid)
            {
                var depertment = new Depertment
                {
                    DepertmentName = depertmentviewmodel.DepertmentName,
                    DepertmentHead = depertmentviewmodel.DepertmentHead,
                };

                _context.Depertments.Add(depertment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(depertmentviewmodel);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var depertmentviewmodel = new DepertmentViewModel();
            return View(depertmentviewmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, DepertmentViewModel depertmentviewmodel)
        {
            if (id != depertmentviewmodel.DepertmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(depertmentviewmodel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepertmentViewModelExists(depertmentviewmodel.DepertmentId))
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
            return View(depertmentviewmodel);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var depertmentviewmodel = await _context.Students
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (depertmentviewmodel == null)
            {
                return NotFound();
            }

            return View(depertmentviewmodel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Depertment dept)
        {
            var depertmentviewmodel = await _context.Depertments.FirstOrDefaultAsync(d => d.DepertmentId == dept.DepertmentId);

            if (depertmentviewmodel != null)
            {
                _context.Depertments.Remove(depertmentviewmodel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DepertmentViewModelExists(int? id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }

}


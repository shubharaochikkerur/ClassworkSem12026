using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApplyingTriggers.Models;
using ApplyingTriggers.ViewModels;
using ApplyingTriggers.Interfaces;
using ApplyingTriggers.Services;
using Microsoft.AspNetCore.Authorization;

namespace ApplyingTriggers.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            return View(await _context.Students.ToListAsync());
        }

        public IActionResult NotifyFeePendingE(int id)
        {
            IFeeNotifier notifier = new EmailNotifier(_context);//invoking the derived class constructor 
            string result = notifier.NotifyFees(id);
            ViewBag.AlertMessage = result;
            return View("NotifyFeesEmail");
        }
        public IActionResult NotifyFeePendings(int id)
        {
            IFeeNotifier notifier = new SmsNotifier(_context);//invoking the derived class constructor 
            string result = notifier.NotifyFees(id);
            ViewBag.AlertMessage = result;
            return View("NotifyFeesSms");
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
        [Authorize(Roles ="Admin")]
        // GET: Students/Create
        public IActionResult Create()
        {
            //uses viewmodel to pass list of courses the view
            //it is better than using view data because it is strongly typed and it is easier to maintain
            var model = new StudentCreateViewModel
            {
                Courses = _context.CourseDetails.Select(c => new SelectListItem
                {
                    Value = c.CourseCode,
                    Text = c.CourseName
                }).ToList()
            };
            return View(model);

            //refactoring for using ViewModel
            //ViewData["CourseCode"] = new SelectList(_context.CourseDetails, "CourseCode", "CourseCode");
            //return View();
        }
        //this uses the data model - so we shall comment this out, as we want to use the view model
        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("StudentId,FirstName,LastName,CourseCode,Email,Phone,FeePending")] Student student)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(student);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(student);
        //}
        [Authorize]
        //Post: Student/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Courses = _context.CourseDetails
                   .Select(c => new SelectListItem
                   {
                       Value = c.CourseCode,
                       Text = c.CourseName
                   }).ToList();

                return View(model);
            }
            //if is valid
            var courseFee = await _context.CourseDetails
                .Where(c => c.CourseCode == model.CourseCode)
                .Select(c => c.Price)
                .FirstOrDefaultAsync();

            var student = new Student
            {
                StudentId = model.StudentId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                CourseCode = model.CourseCode,
                Email = model.Email,
                Phone = model.Phone,
                FeePending = courseFee
            };

            _context.Add(student);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult GetCourseFee(string courseCode)
        {
            var price = _context.CourseDetails
                .Where(c => c.CourseCode == courseCode)
                .Select(c => c.Price)
                .FirstOrDefault();
            return Json(price);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var model = new StudentEditView
            {
                Courses = _context.CourseDetails.Select(c => new SelectListItem
                {
                    Value = c.CourseCode,
                    Text = c.CourseName
                }).ToList()
            };
            return View(model);

            //ViewData["CourseCode"] = new SelectList(_context.CourseDetails, "CourseCode", "CourseCode");
            //return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StudentId,FirstName,LastName,CourseCode,Email,Phone,FeePending")] Student student)
        {
            if (id != student.StudentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId))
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
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }
}

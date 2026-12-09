using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;

namespace AjaxSergeyRazor.Pages
{
    public class EditResumeModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditResumeModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Student Resume { get; set; } = new();

        public IActionResult OnGet(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            Resume = student;
            return Page();
        }

        public IActionResult OnPost()
        {
            var existingResume = _context.Students.FirstOrDefault(s => s.Id == Resume.Id);
            if (existingResume == null)
            {
                return NotFound();
            }

            existingResume.Name = Resume.Name;
            existingResume.Phone = Resume.Phone;
            existingResume.Email = Resume.Email;
            existingResume.Course = Resume.Course;
            existingResume.BirthDate = Resume.BirthDate;
            existingResume.Speciality = Resume.Speciality;
            existingResume.Technologies = Resume.Technologies ?? Array.Empty<string>();

            _context.SaveChanges();

            return RedirectToPage("/Resume", new { id = existingResume.Id });
        }
    }
}
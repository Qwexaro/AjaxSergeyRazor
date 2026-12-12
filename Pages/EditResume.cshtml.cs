using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

[Authorize]
public class EditResumeModel(ApplicationDbContext context) : PageModel
{
    private readonly ApplicationDbContext _context = context;

    [BindProperty]
    public Student Resume { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (student == null)
        {
            return Forbid();
        }

        Resume = student;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var existingResume = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == Resume.Id && s.UserId == userId);

        if (existingResume == null)
        {
            return Forbid();
        }

        existingResume.Name = Resume.Name;
        existingResume.Phone = Resume.Phone;
        existingResume.Email = Resume.Email;
        existingResume.Course = Resume.Course;
        existingResume.BirthDate = Resume.BirthDate;
        existingResume.Speciality = Resume.Speciality;
        existingResume.Technologies = Resume.Technologies ?? Array.Empty<string>();

        await _context.SaveChangesAsync();

        return RedirectToPage("/Resume", new { id = existingResume.Id });
    }
}

using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

public class ResumeModel(ApplicationDbContext context) : PageModel
{
    private readonly ApplicationDbContext _context = context;

    public Student Resume { get; set; } = new();
    public bool IsOwner { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        Resume = student;

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        IsOwner = !string.IsNullOrEmpty(currentUserId) && student.UserId == currentUserId;

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            return new JsonResult(new { success = false, message = "Необходима авторизация" });
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == currentUserId);

        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Резюме не найдено или у вас нет прав на его удаление"
            });
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
}

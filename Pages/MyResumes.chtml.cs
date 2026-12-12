using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

[Authorize]
public class MyResumes(ApplicationDbContext context) : PageModel
{
    public List<Student> Students { get; set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        Students = await context.Students
            .AsNoTracking()
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var student = await context.Students
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Резюме не найдено или у вас нет прав на его удаление"
            });
        }

        context.Students.Remove(student);
        await context.SaveChangesAsync();

        return new JsonResult(new { success = true });
    }
}

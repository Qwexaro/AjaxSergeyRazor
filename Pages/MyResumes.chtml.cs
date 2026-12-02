using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

[Authorize]
public class MyResumes : PageModel
{
    private readonly ApplicationDbContext _context;

    public MyResumes(ApplicationDbContext context) => _context = context;

    public List<Student> Students { get; set; } = [];

    public async Task OnGetAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        Students = await _context.Students.AsNoTracking().Where(s => s.UserId == userId)
            .OrderByDescending(student => student.UserId == userId).ToListAsync();
    }
}
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

public class ResumeModel(ApplicationDbContext context) : PageModel
{
    public Student Resume { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.Id == id);
        if (student == null) 
        {
            return NotFound();
        }
        Resume = student;
        return Page();
    }
    // public Student? Resume { get; set; } = null;
    // public IActionResult OnGet(int id) 
    // {
    //     Resume = CreateResumeModel.Students
    //     .FirstOrDefault(student => student.Id == id);
    //     if (Resume == null) 
    //     {
    //         return NotFound();
    //     }
    //     return Page();
    // }
}
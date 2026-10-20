using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AjaxSergeyRazor.Pages;

public class ResumeModel : PageModel
{
    public Student? Resume { get; set; }

    public IActionResult OnGet(int id)
    {
        Resume = CreateResumeModel.Students.FirstOrDefault(student => student.Id == id);

        if (Resume is null) return NotFound();
        
        return Page();
    }
}
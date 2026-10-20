using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AjaxSergeyRazor.Pages;

public class ResumesModel : PageModel
{
    public List<Student> Students { get; set; } = new();
    public void OnGet()
    {
        Students = CreateResumeModel.Students;
    }
}
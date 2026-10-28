using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AjaxSergeyRazor.Pages;

public class EditResumeModel : PageModel
{
    [BindProperty]
    public Student Resume { get; set; } = new();
    
    [BindProperty]
    public string TechnologiesText { get; set; } = "";

    public IActionResult OnGet(int id)
    {
        var student = CreateResumeModel.Students.FirstOrDefault(student => student.Id == id);

        if (student is null) return NotFound();

        CreateResume(student);

        return Page();
    }

    public IActionResult OnPost()
    {
        var student = CreateStudent(CreateResumeModel.Students.FirstOrDefault(student => student.Id == Resume.Id));
        
        if (student is null) return NotFound();
        
        return RedirectToPage("/Resume", new { id = student.Id });
    }

    private Student? CreateStudent(Student? student)
    {
        student?.Name = Resume.Name;

        student?.Phone = Resume.Phone;

        student?.BirthDate = Resume.BirthDate;

        student?.Course = Resume.Course;
        
        student?.Speciality = Resume.Speciality;

        student?.Technologies =
        [
            .. TechnologiesText
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(tech => tech.Trim())
                .Where(tech => tech.Length > 0)
        ];
        
        return student;
    }

    private Student CreateResume(Student student) => Resume = new Student
    {
        Id = student.Id,

        BirthDate = student.BirthDate,

        Course = student.Course,

        Email = student.Email,

        Name = student.Name,

        Phone = student.Phone,

        Technologies = student.Technologies
    };
    
}
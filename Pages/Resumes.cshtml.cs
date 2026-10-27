using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AjaxSergeyRazor.Pages;

public class ResumesModel : PageModel
{
    public List<Student> Students { get; set; } = [];
    
    public List<string> Specialities { get; set; } = [];
    
    public string Search { get; set; } = "";
    
    public string SpecialityFilter { get; set; } = "";
    
    public void OnGet(string? search, string? specialityFilter) 
    {
        
        var allStudents = CreateResumeModel.Students;
        
        Search = search?.Trim() ?? "";
        
        SpecialityFilter = specialityFilter ?? "";

        Specialities =
        [
            .. allStudents
                .Select(student => student.Speciality)
                .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
        ];
        
        var filteredStudents = allStudents.AsEnumerable();
        
        if (!string.IsNullOrWhiteSpace(Search))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Name
                    .Contains(Search, StringComparison.OrdinalIgnoreCase));
        }
        
        if (!string.IsNullOrWhiteSpace(SpecialityFilter))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Speciality == specialityFilter);
        }
        
        Students = [.. filteredStudents];
    }
    
}
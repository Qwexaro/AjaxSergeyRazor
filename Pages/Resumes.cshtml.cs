using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

public class ResumesModel(ApplicationDbContext context) : PageModel
{
    private readonly ApplicationDbContext _context = context;

    public List<Student> Students { get; set; } = [];
    public List<string> Specialities { get; set; } = [];
    public string Search { get; set; } = "";
    public string SpecialityFilter { get; set; } = "";
    public string SortOrder { get; set; } = "newest";
    public string? CurrentUserId { get; set; }

    public async Task OnGetAsync(
        string? search,
        string? specialityFilter,
        string? sortOrder)
    {
        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var allStudents = await _context.Students
            .AsNoTracking()
            .ToListAsync();

        Search = search?.Trim() ?? "";
        SpecialityFilter = specialityFilter ?? "";
        SortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "newest" : sortOrder;

        Specialities = allStudents
            .Select(student => student.Speciality)
            .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
            .Select(speciality => speciality!)
            .Distinct()
            .OrderBy(speciality => speciality)
            .ToList();

        var filteredStudents = allStudents.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            filteredStudents = filteredStudents
                .Where(student =>
                    (student.Name != null && student.Name.Contains(Search, StringComparison.OrdinalIgnoreCase)) ||
                    (student.Technologies != null && student.Technologies.Any(t => t.Contains(Search, StringComparison.OrdinalIgnoreCase)))
                );
        }

        if (!string.IsNullOrWhiteSpace(SpecialityFilter))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Speciality == SpecialityFilter);
        }

        filteredStudents = SortOrder switch
        {
            "oldest" => filteredStudents.OrderBy(s => s.Id),
            "az" => filteredStudents.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase),
            "za" => filteredStudents.OrderByDescending(s => s.Name, StringComparer.OrdinalIgnoreCase),
            _ => filteredStudents.OrderByDescending(s => s.Id)
        };

        Students = filteredStudents.ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return new JsonResult(new { success = false, message = "Необходима авторизация" });
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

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

// using System.Text.Json;

using System.Security.Claims;
using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

[Authorize]
public class CreateResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public CreateResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }
    [BindProperty]
    public required string Name { get; set; }
    [BindProperty]
    public required string Phone { get; set; }
    [BindProperty]
    public required string Email { get; set; }
    [BindProperty]
    public required string Speciality { get; set; }
    [BindProperty]
    public required string Course { get; set; }
    [BindProperty]
    public required string BirthDate { get; set; }
    [BindProperty]
    public string[] Technologies { get; set; } = Array.Empty<string>();
    [BindProperty]
    public required string City { get; set; }
    [BindProperty]
    public required string MainLang { get; set; }
    [BindProperty]
    public required string StudyForm { get; set; }
    [BindProperty]
    public required string ExtraInfo { get; set; }
    //public static List<Student> Students { get; set; } = new();

    public required string Message { get; set; }

    public void OnGet()
    {
        // Message = "Привет! Сообщение от C#";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = new Student
        {
            Name = Name,
            Phone = Phone,
            Email = Email,
            Speciality = Speciality,
            Course = Course,
            BirthDate = BirthDate,
            Technologies = Technologies,
            City = City,
            MainLang = MainLang,
            StudyForm = StudyForm,
            ExtraInfo = ExtraInfo,
            UserId = userId!
        };
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return new JsonResult(student);
    }
    public async Task<IActionResult> OnGetStudentAsync()
    {
        var students = await _context.Students.AsNoTracking().ToListAsync();
        return new JsonResult(students);
    }
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
        .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Студент не найден или нет прав на удаление"
            });
        }
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return new JsonResult(new
        {
            success = true
        });
    }
}


//     public IActionResult OnPost() {
//         string technologies = Technologies.Length > 0
//             ? string.Join(", ", Technologies)
//             : "Не выбраны";

//         // string message = $"Анкета студента\n\n" +
//         //         $"Имя: {Name}\n" + 
//         //         $"Телефон: {Phone}\n" +
//         //         $"Email: {Email}\n" +
//         //         $"Специальность: {Speciality}\n" +
//         //         $"Курс: {Course}\n" +
//         //         $"Дата рождения: {BirthDate}\n" +
//         //         $"Технологии: {technologies}\n" +
//         //         $"Город: {City}\n" +
//         //         $"Основной язык программирования: {MainLang}\n" +
//         //         $"Режим обучения: {StudyForm}\n" +
//         //         $"Доп. информация: {ExtraInfo}";

//         var student = new Student {
//             Id = Students.Any() ? Students.Max(x => x.Id) + 1 : 1,
//             Name = Name,
//             Phone = Phone,
//             Email = Email,
//             Speciality = Speciality,
//             Course = Course,
//             BirthDate = BirthDate,
//             Technologies = Technologies,
//             City = City,
//             MainLang = MainLang,
//             StudyForm = StudyForm,
//             ExtraInfo = ExtraInfo
//         };

//         Students.Add(student);

//         return new JsonResult(student);
//     }
//     public IActionResult OnGetStudents() {
//         return new JsonResult(Students);
//     }
//     public IActionResult OnPostDelete(int id) {
//         var student = Students.FirstOrDefault(x => x.Id == id);
//         if (student == null) {
//             return new JsonResult(new{
//                 success = false,
//                 message = "Студент не найден"
//             });
//         }
//         Students.Remove(student);
//         return new JsonResult(new{
//             success = true
//         });
//     }
// }
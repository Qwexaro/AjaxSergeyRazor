using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AjaxSergeyRazor.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly ApplicationDbContext _context;

    public ProfileModel(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;

        _context = context;
    }

    public ApplicationUser Account { get; set; } = default;

    public int ResumeCount { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null) return Challenge();

        Account = user;

        ResumeCount = await _context.Students.CountAsync(student => student.UserId == user.Id);

        return Page();
    }
}

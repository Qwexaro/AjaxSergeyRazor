using Microsoft.AspNetCore.Identity;

namespace AjaxSergeyRazor.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
}
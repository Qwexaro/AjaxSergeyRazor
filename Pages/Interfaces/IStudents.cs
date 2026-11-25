using AjaxSergeyRazor.Data;
using AjaxSergeyRazor.Models;

namespace AjaxSergeyRazor.Pages.Interfaces;

public interface IStudents
{
    protected List<Student> Students { get; set; }
}
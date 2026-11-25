using System.Security.Claims;
using AjaxSergeyRazor.Models;

namespace AjaxSergeyRazor.extensions;

public static class StudentsExtensions
{
    extension(Student? student)
    {
        public bool IsNullStudent() => student is null;
        
        public bool IsStudentId(int id) => student?.Id == id;
    }
}
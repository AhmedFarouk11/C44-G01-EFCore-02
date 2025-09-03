using C44_G01_EFCore_02.Contexts;
using C44_G01_EFCore_02.Models;

namespace C44_G01_EFCore_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
           using ItiContext context = new ItiContext();
            var dept = new Department { Id = 1, Name = "CS" };
            context.Departments.Add(dept);
            context.SaveChanges();

            
            var students = context.Students.ToList();

            
            var course = context.Courses.First();
            course.Name = "Updated Course";
            context.SaveChanges();

        
            var instructor = context.Instructors.First();
            context.Instructors.Remove(instructor);
            context.SaveChanges();


        }
    }
}

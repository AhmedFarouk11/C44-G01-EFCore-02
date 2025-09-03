using C44_G01_EFCore_02.Contexts;
using C44_G01_EFCore_02.Models;

namespace C44_G01_EFCore_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ItiContext context = new ItiContext ();

        
            var dept1 = new Department { Name = "IT", HiringDate = DateTime.Now };
            var dept2 = new Department { Name = "HR", HiringDate = DateTime.Now };

            context.Departments.Add(dept1);
            context.Departments.Add(dept2);
            context.SaveChanges();

            Console.WriteLine(" Departments Added.");

            var allDepts = context.Departments.ToList();
            Console.WriteLine(" All Departments:");
            foreach (var d in allDepts)
            {
                Console.WriteLine($"Id={d.Id}, Name={d.Name}, Hiring_Date={d.HiringDate}");
            }

         
            var oneDept = context.Departments.FirstOrDefault(d => d.Name == "HR");
            if (oneDept != null)
            {
                oneDept.Name = "Human Resources";
                context.SaveChanges();
                Console.WriteLine(" Department Updated.");
            }
            else
            {
                Console.WriteLine(" Department not found for update.");
            }

    
            var deleteDept = context.Departments.FirstOrDefault(d => d.Name == "IT");
            if (deleteDept != null)
            {
                context.Departments.Remove(deleteDept);
                context.SaveChanges();
                Console.WriteLine(" Department Deleted.");
            }
            else
            {
                Console.WriteLine(" Department not found for delete.");
            }

       
            var remainingDepts = context.Departments.ToList();
            Console.WriteLine(" Remaining Departments:");
            foreach (var d in remainingDepts)
            {
                Console.WriteLine($"Id={d.Id}, Name={d.Name}, Hiring_Date= {d.HiringDate}");
            }

        }
    }
}

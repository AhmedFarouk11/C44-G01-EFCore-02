using C44_G01_EFCore_02.Configurations;
using C44_G01_EFCore_02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Contexts
{
    public class ItiContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        =>    optionsBuilder.UseSqlServer(@"Server=.;Database=ITI_DB;Trusted_Connection=True;TrustServerCertificate=True;");

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());




        
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
         public DbSet<Department> Departments { get; set; }
        public DbSet<Instractor> Instructors { get; set; }

        public DbSet<Stud_Course> stud_Courses { get; set; }
        public DbSet<Course_Inst> Courses_Inst { get; set; }

        public DbSet<Topic> Topics { get; set; }



        }
}

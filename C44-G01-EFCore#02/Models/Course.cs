using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Models
{
    [Table("Courses")]
    public class Course
    {
        public int Id { get; set; }
        [Column("EmployeeName")]
        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; }
        public int Top_ID { get; set; }
        public Topic Topic { get; set; }
        public ICollection<Stud_Course> stud_Courses { get; set; }
        public ICollection<Course_Inst> Course_Instractors { get; set; }
    }
}

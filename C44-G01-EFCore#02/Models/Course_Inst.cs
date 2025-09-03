using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Models
{
    public class Course_Inst
    {
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public int Instructorid { get; set; }
        public Instractor Instructor { get; set; }
        public string Evaluate { get; set; }
    }
}

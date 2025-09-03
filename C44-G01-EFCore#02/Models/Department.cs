using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Ins_id { get; set; }
        public DateTime HiringDate { get; set; }
        public Instractor Manger { get; set; }
        public ICollection<Student> students { get; set; }
        public ICollection<Instractor> instractors { get; set; }
    }
}

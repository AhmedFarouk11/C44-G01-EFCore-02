using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCore_02.Models
{
    [Table("Instractor")]
    public class Instractor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Bouns { get; set; }
        public decimal Salary {  get; set; }
        public string Adress { get; set; }
        public decimal Hourrate { get; set; }
        public int Dept_id { get; set; }
        public Department Department { get; set; }
        public ICollection<Course_Inst> Course_Inststractors { get; set; }
    }
}

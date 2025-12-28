using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Course_Instructor", Schema = "ITI")]
    internal class Course_Instructor
    {
        public int Course_Id { get; set; }
        public int Inst_Id { get; set; }
        public int Evaluation { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Emp_Qualifications", Schema = "Airline")]
    internal class Emp_Qualifications
    {
        public int Emp_Id { get; set; }

        [MaxLength(100)]
        public string? Qualifications { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Departments", Schema = "ITI")]
    internal class Departments
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        public DateTime Hiring_Date { get; set; }

        public int Ins_Id { get; set; }
    }
}

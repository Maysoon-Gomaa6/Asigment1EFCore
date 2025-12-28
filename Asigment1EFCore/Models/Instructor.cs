using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Instructors", Schema = "ITI")]
    internal class Instructor
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(100)]
        public string? Address { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Bonus { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        public decimal Hour_Rate { get; set; }

        public int Dep_Id { get; set; }
    }
}

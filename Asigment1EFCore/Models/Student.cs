using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Students", Schema = "ITI")]
    internal class Student
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? FName { get; set; }
        [MaxLength(50)]
        public string? LName { get; set; }

        [Range(18,30)]
        public int Age { get; set; }

        [MaxLength(100)]
        public string? Address { get; set; }

        public int Dep_Id { get; set; }

    }
}

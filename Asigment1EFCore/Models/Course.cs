using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Courses", Schema = "ITI")]
    internal class Course
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        public int Duration { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        public int Top_Id { get; set; }

    }
}

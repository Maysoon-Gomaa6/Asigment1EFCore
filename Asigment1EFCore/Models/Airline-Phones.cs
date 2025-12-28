using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Airline_Phones", Schema = "Airline")]
    internal class Airline_Phones
    {
        public int AL_Id { get; set; }

        [MaxLength(20)]
        public string? Phones { get; set; }
    }
}

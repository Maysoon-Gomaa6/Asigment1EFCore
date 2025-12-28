using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Route", Schema = "Airline")]
    internal class Route
    {
        public int Id { get; set; }

        public int Distance { get; set; }

        [MaxLength(50)]
        public string? Destination { get; set; }

        [MaxLength(50)]
        public string? Origin { get; set; }

        [MaxLength(50)]
        public string? Classification { get; set; }
    }
}

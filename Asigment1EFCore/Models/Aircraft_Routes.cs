using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Aircraft_Routes", Schema = "Airline")]
    internal class Aircraft_Routes
    {
        public int AC_Id { get; set; }
        public int Route_Id { get; set; }

        public DateTime Departure { get; set; }

        public int Num_Of_Pass { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public DateTime Arrival { get; set; }
    }
}

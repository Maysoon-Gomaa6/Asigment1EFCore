using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Aircraft", Schema = "Airline")]
    internal class Aircraft
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Model { get; set; }

        public int Capacity { get; set; }

        [MaxLength(50)]
        public string? Maj_Pilot { get; set; }
        [MaxLength(50)]
        public string? Assistant { get; set; }
        [MaxLength(50)]
        public string? Host1 { get; set; }
        [MaxLength(50)]
        public string? Host2 { get; set; }
        
        public int AL_Id { get; set; }
    }
}

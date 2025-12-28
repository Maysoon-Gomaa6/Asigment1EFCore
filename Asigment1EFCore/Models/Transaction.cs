using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asigment1EFCore.Models
{
    [Table("Transaction", Schema = "Airline")]
    internal class Transaction
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public int AL_Id { get; set; }
    }
}

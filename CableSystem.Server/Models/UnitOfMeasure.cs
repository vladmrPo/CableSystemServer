using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("units_of_measure")]
    public class UnitOfMeasure
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("abbreviatation")]
        [MaxLength(10)]
        public string Abbreviatation { get; set; }

        [Column("full_name")]
        [MaxLength(30)]
        public string FullName { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("manufacturers")]
    public class Manufacturer
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("Manufacturers")]
        [MaxLength(255)]
        public string NameManufacturer { get; set; }
    }
}

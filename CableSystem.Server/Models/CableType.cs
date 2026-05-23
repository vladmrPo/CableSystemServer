using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("cable_types")]
    public class CableType
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("cable_type")]
        [MaxLength(64)]
        public string TypeValue { get; set; }
    }
}

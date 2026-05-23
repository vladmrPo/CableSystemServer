using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("conduit_types")]
    public class ConduitType
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("conduit_type")]
        [MaxLength(32)]
        public string TypeValue { get; set; }
    }
}

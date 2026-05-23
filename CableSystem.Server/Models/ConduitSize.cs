using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("conduit_sizes")]
    public class ConduitSize
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("conduit_size")]
        public int SizeValue { get; set; }
    }
}

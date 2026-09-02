using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("cable_properties")]
    public class CableProperties
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("pair_count")]
        public int? PairCount { get; set; }

        [Column("core_count")]
        public int CoreCount { get; set; }

        [Column("cross_section")]
        public double CrossSection {  get; set; }
    }
}

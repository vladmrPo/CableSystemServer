using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("material_registry")]
    public class MaterialRegistry
    {
        [Column ("id")]
        public int Id { get; set; }

        [Column("material_type")]
        [MaxLength(64)]
        public string MaterialType { get; set; }

        [Column("unit")]
        public int Unit { get; set; }
    }
}

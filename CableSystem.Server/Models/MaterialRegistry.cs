using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("materials_registry")]
    public class MaterialRegistry
    {
        [Key]
        [Column ("id")]
        public int Id { get; set; }

        [Column("material_type")]
        [MaxLength(64)]
        public string MaterialType { get; set; }

        [Column("unit")]
        public int Unit { get; set; }

        public CableCatalog? CableCatalog { get; set; }

        public ConduitCatalog ConduitCatalog { get; set; } 

        public FastenerCatalog FastenerCatalog { get; set; }

        public Manufacturer Manufacturer { get; set; } 
    }
}

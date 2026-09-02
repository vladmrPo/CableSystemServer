using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("manufacturers")]
    public class Manufacturer
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("manufacturer")]
        [MaxLength(255)]
        public string NameManufacturer { get; set; }

        public ICollection<CableCatalog> CableCatalogIC { get; set; } = new List<CableCatalog>();

        public ICollection<ConduitCatalog> ConduitCatalogIC { get; set; } = new List<ConduitCatalog>();

        public ICollection<FastenerCatalog> FastenerCatalogIC { get; set; } = new List<FastenerCatalog>(); 
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("fastener_catalog")]
    public class FastenerCatalog
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }

        [Column("min_diameter")]
        public double MinDiameter { get; set; }

        [Column("max_diameter")]
        public double MaxDiameter { get; set; }

        [Column("sku")]
        [MaxLength(64)]
        public string? Sku { get; set; }

        [Column("id_unit")]
        public int UnitId { get; set; }

        [Column("id_registry")]
        public int IdRegistry { get; set; }

        [Column("material_type")]
        [MaxLength(64)]
        public string MaterialType { get; set; }

        [Column("name_material")]
        [MaxLength(256)]
        public string NameMaterial { get; set; }

        [Column("package_quantity")]
        public int PackageQuantity { get; set; }

        [ForeignKey(nameof(ManufacturerId))]
        public Manufacturer? Manufacturer { get; set; }

        [ForeignKey(nameof(UnitId))]
        public UnitOfMeasure? UnitOfMeasure { get; set; }

        [ForeignKey(nameof(IdRegistry))]
        public MaterialRegistry? MaterialRegistry { get; set; }

        [ForeignKey(nameof(MaterialType))]
        public MaterialType? NameMaterialType { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("conduit_catalog")]
    public class ConduitCatalog
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }

        [Column("cable_type_id")]
        public int ConduitTypeId { get; set; }

        [Column("cable_properties_id")]
        public int ConduitSizeId { get; set; }

        [Column("outer_diameter_mm")]
        public double OuterDiameterMm { get; set; }

        [Column("inner_diameter_mm")]
        public double InnerDiameterMm { get; set; }

        [Column("sku")]
        [MaxLength(64)]
        public string Sku { get; set; }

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

        [ForeignKey(nameof(IdRegistry))]
        public MaterialRegistry? MaterialRegistry { get; set; }

        [ForeignKey(nameof(ManufacturerId))]
        public Manufacturer? Manufacturer { get; set; }

        [ForeignKey(nameof(MaterialType))]
        public MaterialType? NameMaterialType { get; set; }
    }
}

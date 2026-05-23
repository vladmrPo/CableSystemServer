using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("cable_catalog")]
    public class CableCatalog
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("manufacturer_id")]
        public int ManufacturerId { get; set; }

        [Column("cable_type_id")]
        public int CableTypeId { get; set; }

        [Column("cable_properties_id")]
        public int CablePropertiesId { get; set; }

        [Column("outer_diameter_mm")]
        public double OuterDiameterMm { get; set; }

        [Column("sku")]
        public string Sku {  get; set; }

        [Column("id_unit")]
        public int UnitId { get; set; }

        [Column("id_registry")]
        public int IdRegistry {  get; set; }

        [Column("material_type")]
        public string MaterialType { get; set; }
    }
}

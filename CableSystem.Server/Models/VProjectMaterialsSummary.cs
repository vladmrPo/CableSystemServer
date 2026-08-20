using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("v_project_materials_summary")]
    public class VProjectMaterialsSummary
    {
        [Column("id_project")]
        public int? IdProject { get; set; }

        [Column("name_material")]
        [MaxLength(256)]
        public string? NameMaterial { get; set; }

        [Column("sku")]
        [MaxLength(64)]
        public string? Sku { get; set; }

        [Column("manufacturer")]
        public string? Manufacturer { get; set; }

        [Column("abbreviation")]
        [MaxLength(10)]
        public string? Abbreviation { get; set; }

        [Column("total_quantity")]
        public double TotalQuantity { get; set; }

    }
}

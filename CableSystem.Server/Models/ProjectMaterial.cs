using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("project_materials")]
    public class ProjectMaterial
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("id_project")]
        public int? ProjectId { get; set; }

        [Column("id_cable")]
        public int? CableId { get; set; }

        [Column("id_cable_segment")]
        public int? CableSegmentId { get; set; }

        [Column("id_materials_registry")]
        public int MaterialRegistryId { get; set; }

        [Column("quantity")]
        public double Quantity { get; set; }

    }
}

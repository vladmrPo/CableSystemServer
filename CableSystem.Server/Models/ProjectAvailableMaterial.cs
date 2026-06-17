using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("project_available_materials")]
    public class ProjectAvailableMaterial
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("id_project")]
        public int? IdProject { get; set; }

        [Column("id_materials_registry")]
        public int IdMaterialsRegistry { get; set; }

        [ForeignKey(nameof(IdProject))]
        public WorkProject? Project { get; set; }

        [ForeignKey(nameof(IdMaterialsRegistry))]
        public MaterialRegistry? MaterialRegistry { get; set; }
    }
}

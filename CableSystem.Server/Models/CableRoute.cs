using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("cable_list")]
    public class CableRoute
    {
        [Key] // Помечаем, что это первичный ключ
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Указываем, что ID генерит БД (serial)
        [Column("id")]
        public int? Id { get; set; }
        [Column("id_project")]
        public int? IdProject { get; set; }

        [Column("cable_tag")]
        public string? CableTag {  get; set; }

        [Column("id_available_material")]
        public int? IdAvailableMaterial { get; set; }

        [Column("id_project_material_cable")]
        public int? IdProjectMaterialCable { get; set; }

        [Column("start_route")]
        public string? StartRoute {  get; set; }

        [Column("end_route")]
        public string? EndRoute { get; set; }

        [Column("cable_length")]
        public decimal? CalculatedLength {  get; set; }

        [Column("cable_reserve_k")]
        public decimal? CableReserveK {  get; set; }

        public List<CableRouteSegment> Segments { get; set; } = new List<CableRouteSegment>();

        [ForeignKey(nameof(IdAvailableMaterial))]
        public ProjectAvailableMaterial ? ProjectAvailableMaterial {  get; set; }

        [ForeignKey(nameof(IdProjectMaterialCable))]
        public ProjectMaterial ? ProjectMaterial { get; set; }

    }
}

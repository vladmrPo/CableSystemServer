using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("cable_segment_list")]
    public class CableRouteSegment
    {
        [Key] // Помечаем, что это первичный ключ
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Указываем, что ID генерит БД (serial)
        [Column("id")]
        public int Id { get; set; } 
        
        [Column("cable_tag_id")]
        public int? IdCableRoute {  get; set; }           
       
        [Column("segment_length")]
        public decimal Length { get; set; }

        [Column("laying_method")]
        public string? LayingMethod { get; set; }

        [Column("index_number")]
        public int? IndexNumber { get; set; }

        [Column("segment_level")]
        public string? SegmentLevel { get; set; }

        [Column("revit_segment_tag")]
        public int? RevitSegmentTag {  get; set; }

        [Column("revit_id")]
        public string? RevitId { get; set; }

        [Column("segment_reserve_k")]
        public decimal? SegmentReserveK { get; set; }

        [Column("route_material_id")]
        public int? RouteMaterialId { get; set; }

        [Column("project_available_route_material_id")]
        public int? ProjectAvailableRouteMaterialId { get; set; }

        [Column("fasteners_route_id")]
        public int? FastenersRouteId { get; set; }

        [Column("project_available_fasteners_route_id")]
        public int? ProjectAvailableFastenersRouteId { get; set; }

        [ForeignKey(nameof(RouteMaterialId))]
        public ProjectMaterial? ProjectMaterialRoute {  get; set; }

        [ForeignKey(nameof(FastenersRouteId))]
        public ProjectMaterial? ProjectMaterialFasteners { get; set; }

        [ForeignKey(nameof(ProjectAvailableRouteMaterialId))]
        public ProjectAvailableMaterial? ProjectAvailableRouteMaterial { get; set; }

        [ForeignKey(nameof(ProjectAvailableFastenersRouteId))]
        public ProjectAvailableMaterial? ProjectAvailableFastenersRoute{ get; set; }

        [ForeignKey(nameof(IdCableRoute))]
        public CableRoute? CableRoute { get; set; }
        
    }
}

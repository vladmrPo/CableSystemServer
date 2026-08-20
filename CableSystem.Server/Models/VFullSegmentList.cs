using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("full_segment_list")]
    public class VFullSegmentList
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("cable_tag_id")]
        public int? IdCableRoute { get; set; }

        [Column("revit_segment_tag")]
        public int? RevitSegmentTag { get; set; }

        [Column("segment_level")]
        public string? SegmentLevel { get; set; }

        [Column("segment_reserve_k")]
        public decimal? SegmentReserveK { get; set; }

        [Column("segment_length")]
        public decimal? Length { get; set; }

        [Column("conduit_name")]
        [MaxLength(256)]
        public string? ConduitName { get; set; }

        [Column("route_quantity")]
        public double? RouteQuantity { get; set; }

        [Column("fastener_name")]
        [MaxLength(256)]
        public string? FastenerName { get; set; }

        [Column("fastener_quantity")]
        public double? FastenerQuantity { get; set; }

        [Column("id_project")]
        public int? IdProject { get; set; }

        [Column("cable_tag")]
        public string? CableTag { get; set; }

        [Column("start_route")]
        public string? StartRoute { get; set; }

        [Column("end_route")]
        public string? EndRoute { get; set; }

        [Column("cable_type")]
        [MaxLength(64)]
        public string? CableType { get; set; }
        
        [Column("cable_properties_combination")]
        public string? CableProperties { get; set; }

        [Column("cable_reserve_k")]
        public decimal? CableReserveK { get; set; }

        [Column("cable_length")]
        public decimal? CalculatedLength { get; set; }

        [Column("cable_name")]
        [MaxLength(256)]
        public string? CableName { get; set; }

        [Column("cable_quantity")]
        public double? CableQuantity { get; set; }
    }
}

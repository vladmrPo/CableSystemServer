using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("route_segments")]
    public class RouteSegment
    {
        [Key]
        [Column("id")]
        public int? Id { get; set; }

        [Required]
        [Column("project_id")]
        public int? ProjectId { get; set; }

        [Column("revit_guid")]
        [StringLength(64)]
        public string? RevitId { get; set; }

        [Column("segment_index")]
        public int? SegmentIndex { get; set; }

        [Column("segment_length")]
        public decimal Length { get; set; }

        [Column("laying_method")]
        public string? LayingMethod { get; set; }

        [NotMapped]
        public string? CableTagList { get; set; }

        [Column("segment_level")]
        public string? SegmentLevel { get; set; }
        //дописать поле примечание/маркировка кабелей, чтобы записывать маркировки кабелей
    }
}

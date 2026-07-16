using CableSystem.Server.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class CableRouteSegmentDto: ICableTableItemDto
    {
        public string Type => "segment";
        public int Id { get; set; }

        public int? IdCableRoute { get; set; }

        public string CableTag { get; set; }  

        public decimal Length { get; set; }

        public string? LayingMethod { get; set; }

        //public int? IndexNumber { get; set; }
        public int? RevitSegmentTag { get; set; }

        public string? SegmentLevel { get; set; }

        public decimal? SegmentReserveK { get; set; }

        public int? RouteMaterialId { get; set; }

        public int? FastenersRouteId { get; set; }

        public int? ProjectAvailableRouteMaterialId { get; set; }

        public int? ProjectAvailableFastenersRouteId { get; set; }


    }
}

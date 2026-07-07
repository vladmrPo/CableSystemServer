using CableSystem.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class CableRouteDto: ICableTableItemDto
    {
        public string Type => "cable";
        public int? Id { get; set; }
               
        public string? CableTag { get; set; }
            
        public int? IdAvailableMaterial { get; set; }
        public int? IdProjectMaterial { get; set; }
                
        public string? StartRoute { get; set; }
                
        public string? EndRoute { get; set; }
                
        public decimal? CalculatedLength { get; set; }

        public decimal? CableReserveK { get; set; }

        //public List<CableRouteSegmentDto> Segments { get; set; } = new List<CableRouteSegmentDto>();

    }
}

using CableSystem.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class CableMaterialDto
    {
        public int Id { get; set; }
        public int ManufacturerId { get; set; }
        public int CableTypeId { get; set; }
        public int CablePropertiesId { get; set; }
        public double OuterDiameterMm { get; set; }
        public string? Sku { get; set; }
        public int UnitId { get; set; }
        public int IdRegistry { get; set; }
        public string MaterialType { get; set; }
        public string NameMaterial { get; set; }
       
    }
}

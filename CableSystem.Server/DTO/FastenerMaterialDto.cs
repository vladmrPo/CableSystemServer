using CableSystem.Server.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class FastenerMaterialDto
    {
        public int Id { get; set; }
        public int ManufacturerId { get; set; }
        public double MinDiameter { get; set; }
        public double MaxDiameter { get; set; }
        public string? Sku { get; set; }
        public int UnitId { get; set; }
        public int IdRegistry { get; set; }
        public string MaterialType { get; set; }
        public string NameMaterial { get; set; }
        public int PackageQuantity { get; set; }
    }
}

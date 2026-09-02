using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class UnitsOfMeasureDto
    {
        public int Id { get; set; }
        public string Abbreviatation { get; set; }
        public string FullName { get; set; }
    }
}

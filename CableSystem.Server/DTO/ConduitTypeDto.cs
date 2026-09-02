using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class ConduitTypeDto
    {
        public int Id { get; set; }
        public string TypeValue { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("material_types")]
    public class MaterialType
    {
        [Key]
        [Column("code")]
        [MaxLength(64)]
        public string Code { get; set; }

        [Column("type_name")]
        [MaxLength(128)]
        public string TypeName { get; set; }
    }
}

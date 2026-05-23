using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("project_settings")]
    public class ProjectSettings
    {
        [Column("id_project")]
        public int IdProject { get; set; }

        [Column("key_parameter")]
        public string KeyParameter { get; set; }

        [Column("value_parameter")]
        public string ValueParameter { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("settings_metadata")]
    public class SettingsMetadata
    {
        [Column("key_parameter")]
        [MaxLength(64)]
        public string KeyParameter { get; set; }

        [Column("name_parameter")]
        [MaxLength(128)]
        public string NameParameter { get; set; }

        [Column("description")]
        public string Description {  get; set; }

        [Column("default_value")]
        [MaxLength(64)]
        public string DefaultValue { get; set; }
    }
}

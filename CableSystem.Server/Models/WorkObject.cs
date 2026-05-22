using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("work_objects")]
    public class WorkObject
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("year_object")]
        public int YearObject { get; set; }

        [Column("name_object")]
        public string? NameObject { get; set; }

        [Column("code_object")]
        public string? CodeObject { get; set; }

        List<WorkProject> WorkProjects { get; set; }
    }
}

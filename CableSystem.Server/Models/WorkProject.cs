using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.Models
{
    [Table("projects")]
    public class WorkProject
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("id_work_object")]
        public int IdWorkObject { get; set; }

        [Column("project_discipline")]
        public string? Discipline { get; set; }

        [Column("name_project")]
        public string? NameProject { get; set; }
    }
}

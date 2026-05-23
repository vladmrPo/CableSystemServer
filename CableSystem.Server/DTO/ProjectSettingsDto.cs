using System.ComponentModel.DataAnnotations.Schema;

namespace CableSystem.Server.DTO
{
    public class ProjectSettingsDto
    {      
        public int IdProject { get; set; }
               
        public string KeyParameter { get; set; }
                
        public string ValueParameter { get; set; }
    }
}

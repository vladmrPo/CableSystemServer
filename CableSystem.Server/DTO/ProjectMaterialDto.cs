namespace CableSystem.Server.DTO
{
    public class ProjectMaterialDto
    {        
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int CableId { get; set; }
        public int CableSegmentId { get; set; }
        public int MaterialRegistryId { get; set; }
        public double Quantity { get; set; }

    }
}

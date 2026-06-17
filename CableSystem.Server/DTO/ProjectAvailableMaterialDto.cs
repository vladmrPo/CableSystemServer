namespace CableSystem.Server.DTO
{
    public class ProjectAvailableMaterialDto
    {
        public int Id { get; set; }
        public int? IdProject { get; set; }
        public int? CableId { get; set; }
        public int? CableSegmentId { get; set; }
        public int IdProjectMaterial {  get; set; }
        public int IdMaterialsRegistry { get; set; }
        public string? MaterialType { get; set; }
        public string? NameMaterial { get; set; }
        public string? NameManufacturer { get; set; }
        public string? ParameterMaterial { get; set; }
        public double Quantity { get; set; }
    }
}

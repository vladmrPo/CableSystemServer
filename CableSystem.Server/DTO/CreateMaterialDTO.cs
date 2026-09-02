namespace CableSystem.Server.DTO
{
    public class CreateMaterialDTO
    {
        // cable | conduit | fastener_kit | fastener_single
        public string MaterialType { get; set; }
        public int ManufacturerId { get; set; }
        public string NameMaterial { get; set; }
        public string? Sku { get; set; }

        // Заполнен ровно один из трёх блоков — по MaterialType
        public CreateCableDto? Cable { get; set; }
        public CreateConduitDto? Conduit { get; set; }
        public CreateFastenerDto? Fastener { get; set; }
        

        public class CreateCableDto
        {
            public int CableTypeId { get; set; }
            public int? PairCount { get; set; }   // null, если пар нет
            public int CoreCount { get; set; }
            public double CrossSection { get; set; }
            public double OuterDiameterMm { get; set; }
        }

        public class CreateConduitDto
        {
            public int ConduitTypeId { get; set; }
            public int ConduitSizeId { get; set; }
            public double InnerDiameterMm { get; set; }
            public double OuterDiameterMm { get; set; }
        }

        public class CreateFastenerDto
        {
            public double MinDiameter { get; set; }
            public double MaxDiameter { get; set; }
            public int PackageQuantity { get; set; }
        }
    }
}

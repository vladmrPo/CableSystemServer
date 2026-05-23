using System.Text.Json.Serialization;

namespace CableSystem.Server.DTO
{
    [JsonDerivedType(typeof(CableRouteDto), "cable")]
    [JsonDerivedType(typeof(CableRouteSegmentDto), "segment")]
    public interface ICableTableItemDto
    {
        string Type { get; }
    }
}

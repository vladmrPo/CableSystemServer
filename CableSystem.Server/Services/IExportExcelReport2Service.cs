using CableSystem.Server.DTO;
using CableSystem.Server.Models;
using ClosedXML.Excel;

namespace CableSystem.Server.Services
{
    public interface IExportExcelReport2Service
    {
        Task<byte[]> BuildFullReport2Async(List<VFullSegmentList> segments, List<VProjectMaterialsSummary> materials, string projTitle, double globalCableK);
    }
}

using Capital_Item_Justification.Repository.Interfaces;
using Capital_Item_Justification.Services.Interfaces;
using Capital_Item_Justification.ViewModels;
using NuGet.Protocol.Core.Types;

namespace Capital_Item_Justification.Services
{
    public class CIJReportService: ICIJReportService
    {
        private readonly ICIJReportRepository _reportRepository;

        public CIJReportService(ICIJReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }
        public async Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter, int completedStatusId)
        {
            return await _reportRepository.GetDetailedReportAsync(filter,completedStatusId);
        }
    }
}

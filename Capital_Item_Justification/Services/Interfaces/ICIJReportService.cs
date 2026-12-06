using Capital_Item_Justification.ViewModels;

namespace Capital_Item_Justification.Services.Interfaces
{
    public interface ICIJReportService
    {
        Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter,int completedStatusId);
    }
}

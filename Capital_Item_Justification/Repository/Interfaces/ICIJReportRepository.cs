using Capital_Item_Justification.ViewModels;

namespace Capital_Item_Justification.Repository.Interfaces
{
    public interface ICIJReportRepository
    {
        Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter, int completedStatusId);
    }
}

using Capital_Item_Justification.ViewModels;
using System.Data;

namespace Capital_Item_Justification.Repository.Interfaces
{
    public interface ICIJReportRepository
    {
        Task<List<CIJDetailedReportViewModel>> GetDetailedReportAsync(CIJReportFilterViewModel filter);
        Task<DataTable> GetDetailedReportForExcelAsync(CIJReportFilterViewModel filter);
    }
}
